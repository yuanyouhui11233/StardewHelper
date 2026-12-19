using StardewHelper.Core;
using StardewValley;
using StardewValley.Objects;
using SObject = StardewValley.Object;

namespace StardewHelper.Features;

internal static class Stash
{
    public static int Run(Farmer player)
    {
        int moved = 0;
        foreach (var tile in Nearby.Tiles(player.Tile))
        {
            if (!player.currentLocation.Objects.TryGetValue(tile, out var obj) || obj is not Chest chest
                || !chest.playerChest.Value || chest.fridge.Value || chest.GetMutex().IsLocked()
                || chest.SpecialChestType is not (Chest.SpecialChestTypes.None or Chest.SpecialChestTypes.BigChest))
                continue;

            var contents = chest.GetItemsForPlayer();
            // Keep the first row, equipped slot, equipment and quest items in the backpack.
            for (int i = 0; i < player.Items.Count; i++)
            {
                if (player.Items[i] is not SObject item
                    || !InventoryRules.CanStash(i, player.CurrentToolIndex, item.questItem.Value, item.maximumStackSize())
                    || !contents.Any(existing => existing?.canStackWith(item) == true))
                    continue;

                int before = item.Stack;
                var remainder = chest.addItem(item);
                player.Items[i] = remainder;
                moved += before - (remainder?.Stack ?? 0);
            }
        }
        return moved;
    }
}
