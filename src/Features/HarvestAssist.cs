using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.GameData.Crops;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;
using StardewHelper.Core;
using StardewHelper.Farming;
using StardewHelper.Storage;

namespace StardewHelper.Features;

internal sealed class HarvestAssist
{
    // Only watch a mature crop targeted by an actual harvest input, never arbitrary vacant soil.
    private readonly List<(HoeDirt Soil, Crop Crop, uint At)> watched = new();

    public void Reset() => watched.Clear();

    public void Watch(Farmer player, Vector2 tile, bool hand, uint tick)
    {
        var map = player.currentLocation;
        if (!IsField(map) || (!hand && player.CurrentTool?.isScythe() != true)) return;
        var method = hand ? HarvestMethod.Grab : HarvestMethod.Scythe;
        foreach (var pos in hand ? new[] { tile } : Nearby.Tiles(player.Tile, 2))
        {
            if (map.terrainFeatures.TryGetValue(pos, out var feature) && feature is HoeDirt soil
                && soil.readyForHarvest() && soil.crop is { } crop && !crop.dead.Value
                && !crop.RegrowsAfterHarvest() && crop.GetHarvestMethod() == method
                && !watched.Any(w => w.Soil == soil))
                watched.Add((soil, crop, tick));
        }
    }

    public void AfterInput(Farmer player, ModConfig config, uint tick)
    {
        if (!config.Replant) { Reset(); return; }
        if (watched.Count == 0) return;
        var supplies = new Supplies(player, config.UseStorage);
        for (int i = watched.Count - 1; i >= 0; i--)
        {
            var (soil, crop, at) = watched[i];
            var map = player.currentLocation;
            if (tick - at <= 90 && soil.Location == map && !crop.dead.Value
                && map.terrainFeatures.TryGetValue(soil.Tile, out var found) && ReferenceEquals(found, soil))
            {
                if (soil.crop == crop) continue;
                if (soil.crop == null)
                    Planting.Replant(soil, crop.netSeedIndex.Value, player, config, supplies);
            }
            watched.RemoveAt(i);
        }
    }

    internal static bool IsField(GameLocation map) => map.IsFarm || map.IsGreenhouse || map is StardewValley.Locations.IslandWest;

    public static void TryOne(Farmer player, ModConfig config, StorageSettings storage)
    {
        var map = player.currentLocation;
        if (!IsField(map) || player.freeSpotsInInventory() == 0) return;
        foreach (var tile in Nearby.Tiles(player.Tile, config.HarvestRadius))
        {
            if (!map.terrainFeatures.TryGetValue(tile, out var feature) || feature is not HoeDirt soil
                || !soil.readyForHarvest() || soil.crop is not { } crop || crop.dead.Value
                || crop.GetHarvestMethod() != HarvestMethod.Grab) continue;

            string id = crop.indexOfHarvest.Value;
            string seed = crop.netSeedIndex.Value;
            int[]? before = config.StoreHarvest ? player.Items.Select(i => i?.Stack ?? 0).ToArray() : null;
            soil.performUseAction(tile);
            if (before != null) Depot.StoreAdded(player, storage, id, before);
            if (config.Replant && soil.crop == null && !crop.RegrowsAfterHarvest())
                Planting.Replant(soil, seed, player, config, new Supplies(player, config.UseStorage));
            return;
        }
    }
}
