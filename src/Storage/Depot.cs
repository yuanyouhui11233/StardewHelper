using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.Inventories;
using StardewValley.Objects;
using StardewHelper.Core;
using SObject = StardewValley.Object;

namespace StardewHelper.Storage;

internal sealed record Box(GameLocation Location, Vector2 Tile, Chest Chest)
{
    public IInventory Items => Chest.GetItemsForPlayer();

    public string Address
    {
        get
        {
            var building = Location.ParentBuilding;
            string room = building == null ? "" : $"[{building.tileX.Value},{building.tileY.Value}]";
            return $"{Location.DisplayName}{room} ({Tile.X},{Tile.Y})";
        }
    }

    public bool Available => Location.Objects.TryGetValue(Tile, out var found)
        && ReferenceEquals(found, Chest) && Chest.playerChest.Value && !Chest.fridge.Value
        && Chest.SpecialChestType is Chest.SpecialChestTypes.None or Chest.SpecialChestTypes.BigChest
        && !Chest.GetMutex().IsLocked();
}

internal sealed record Stock(Box Box, Item Item)
{
    public string Quality => Item.Quality switch { 0 => "", 1 => "银", 2 => "金", 4 => "铱", _ => $"★{Item.Quality}" };
    public string Label => Quality == "" ? Item.DisplayName : $"{Item.DisplayName} · {Quality}";
    public string Key => $"{Item.QualifiedItemId}|{Item.Quality}";
    public bool Matches(string query) => StorageRules.Matches(query, Item.DisplayName, Item.getCategoryName() ?? "",
        Box.Address, Item.QualifiedItemId);

    public bool CanShip => Item is SObject obj && obj.GetType() == typeof(SObject)
        && !obj.bigCraftable.Value && !obj.questItem.Value && !obj.specialItem && !obj.IsRecipe
        && !obj.modData.Pairs.Any() && obj.preserve.Value is null && string.IsNullOrEmpty(obj.preservedParentSheetIndex.Value)
        && int.TryParse(obj.ItemId, out _) && obj.maximumStackSize() > 1
        && obj.canBeShipped() && obj.sellToStorePrice() > 0;
}

internal static class Depot
{
    public static List<Box> Scan()
    {
        var boxes = new List<Box>();
        var seen = new HashSet<Chest>(ReferenceEqualityComparer.Instance);
        Utility.ForEachLocation(location =>
        {
            if (!location.IsTemporary)
            {
                foreach (var pair in location.Objects.Pairs)
                {
                    if (pair.Value is not Chest chest || !seen.Add(chest)) continue;
                    var box = new Box(location, pair.Key, chest);
                    if (box.Available) boxes.Add(box);
                }
            }
            return true;
        }, includeInteriors: true, includeGenerated: false);

        return boxes.OrderBy(b => b.Location.NameOrUniqueName, StringComparer.Ordinal)
                    .ThenBy(b => b.Tile.Y).ThenBy(b => b.Tile.X).ToList();
    }

    public static IEnumerable<Stock> Contents(IEnumerable<Box> boxes)
        => boxes.Where(b => b.Available).SelectMany(b => b.Items.Where(i => i != null).Select(i => new Stock(b, i)));

    public static int Withdraw(Stock stock, Farmer player, int requested)
    {
        if (!stock.Box.Available || requested <= 0) return 0;
        var items = stock.Box.Items;
        int index = items.IndexOf(stock.Item);
        if (index < 0 || !ReferenceEquals(items[index], stock.Item)) return 0;
        var item = stock.Item;
        int original = item.Stack;
        int count = Math.Min(requested, original);
        // Preserve instance-specific data on tools and equipment.
        var offer = count == original ? item : item.getOne();
        if (count != original) offer.Stack = count;
        var rest = player.addItemToInventory(offer);
        int moved = StorageRules.Moved(count, rest?.Stack ?? 0);
        if (moved == original) items.RemoveAt(index);
        else if (moved > 0) item.Stack = original - moved;
        return moved;
    }

    public static int Stash(Farmer player, IEnumerable<Box> boxes, StorageSettings settings, bool smart)
    {
        var available = boxes.Where(b => b.Available).ToList();
        int moved = 0;
        for (int slot = 0; slot < player.Items.Count; slot++)
        {
            if (player.Items[slot] is not SObject item || item.specialItem || settings.IsLocked(slot)
                || !InventoryRules.CanStash(slot, player.CurrentToolIndex, item.questItem.Value, item.maximumStackSize(), smart))
                continue;

            var destinations = available.Select(box => (box, rank: Rank(box.Items, item, smart)))
                .Where(pair => pair.rank < StorageRules.NoMatch).OrderBy(pair => pair.rank).ToList();
            foreach (var (box, _) in destinations)
            {
                if (!box.Available) continue;
                int before = item.Stack;
                var remainder = box.Chest.addItem(item);
                player.Items[slot] = remainder;
                moved += StorageRules.Moved(before, remainder?.Stack ?? 0);
                if (remainder == null) break;
                item = (SObject)remainder;
            }
        }
        return moved;
    }

    // Only transfer the increase caused by this harvest. Never sweep existing backpack stacks.
    public static void StoreAdded(Farmer player, StorageSettings settings, string harvestId, int[] before)
    {
        List<Box>? boxes = null;
        for (int i = 0; i < Math.Min(before.Length, player.Items.Count); i++)
        {
            if (settings.IsLocked(i) || i == player.CurrentToolIndex || player.Items[i] is not SObject item
                || item.specialItem || item.questItem.Value || item.ItemId != harvestId
                || item.maximumStackSize() <= 1 || item.Stack <= before[i]) continue;
            int added = item.Stack - before[i];
            boxes ??= Scan();
            var destinations = boxes.Select(b => (box: b, rank: Rank(b.Items, item, true)))
                .Where(pair => pair.rank < StorageRules.NoMatch).OrderBy(pair => pair.rank).ToList();
            foreach (var (box, _) in destinations)
            {
                if (!box.Available) continue;
                var offer = item.getOne();
                offer.Stack = added;
                int moved = StorageRules.Moved(added, box.Chest.addItem(offer)?.Stack ?? 0);
                if (moved == item.Stack) player.Items[i] = null;
                else item.Stack -= moved;
                added -= moved;
                if (added == 0) break;
            }
        }
    }

    private static int Rank(IInventory contents, Item item, bool smart)
    {
        bool sameId = false, any = false, single = item.Category != 0;
        foreach (var existing in contents)
        {
            if (existing == null) continue;
            if (existing.canStackWith(item)) return StorageRules.Rank(true, true, false, smart);
            any = true;
            sameId |= existing.QualifiedItemId == item.QualifiedItemId;
            single &= existing.Category == item.Category;
        }
        return StorageRules.Rank(false, sameId, single && any, smart);
    }
}
