using StardewValley;
using StardewValley.Inventories;
using StardewValley.TerrainFeatures;
using StardewHelper.Core;
using StardewHelper.Storage;
using SObject = StardewValley.Object;

namespace StardewHelper.Farming;

// Resolve supplies only on demand. Seed and fertilizer can come from the same chest.
internal sealed class Supplies
{
    private readonly Farmer farmer;
    private readonly bool useBoxes;
    private List<Box>? boxes;

    public Supplies(Farmer farmer, bool useBoxes, List<Box>? source = null)
    {
        this.farmer = farmer;
        this.useBoxes = useBoxes;
        boxes = source;
    }

    private IEnumerable<IInventory> Sources()
    {
        yield return farmer.Items;
        if (!useBoxes) yield break;
        foreach (var box in boxes ??= Depot.Scan())
            if (box.Available) yield return box.Items;
    }

    public bool Use(string id, Func<bool> apply)
    {
        foreach (var items in Sources())
        {
            var item = items.OfType<SObject>().FirstOrDefault(o => o.QualifiedItemId == "(O)" + id
                && o.Stack > 0 && !o.questItem.Value && !o.specialItem && !o.IsRecipe);
            if (item == null) continue;
            if (!apply()) return false;
            if (item.Stack > 1) item.Stack--;
            else if (ReferenceEquals(items, farmer.Items)) items.RemoveButKeepEmptySlot(item);
            else items.Remove(item);
            return true;
        }
        return false;
    }
}

internal static class Planting
{
    public static bool Fertilize(HoeDirt soil, Farmer player, ModConfig config, Supplies supplies)
    {
        string id = config.FertilizerId;
        if (!config.Fertilize || FarmRules.FertilizerIndex(id) < 0 || soil.HasFertilizer()
            || !soil.CanApplyFertilizer(id)) return false;
        return supplies.Use(id, () => soil.plant(id, player, true));
    }

    public static bool Replant(HoeDirt soil, string seed, Farmer player, ModConfig config, Supplies supplies)
    {
        var location = soil.Location;
        if (!config.Replant || location == null || location != player.currentLocation || soil.crop != null
            || string.IsNullOrEmpty(seed) || !Crop.TryGetData(seed, out var crop)
            || !soil.canPlantThisSeedHere(seed, false)) return false;

        if (!location.SeedsIgnoreSeasonsHere() && config.CheckSeason &&
            !FarmRules.CanMature((int)location.GetSeason(), Game1.dayOfMonth,
                crop.DaysInPhase.Sum(), crop.Seasons.Select(s => (int)s))) return false;

        // The preflight above is conservative. Apply fertilizer after successful planting
        // on the same tick, so a rejected seed never wastes fertilizer.
        if (!supplies.Use(seed, () => soil.plant(seed, player, false))) return false;
        Fertilize(soil, player, config, supplies);
        return true;
    }
}
