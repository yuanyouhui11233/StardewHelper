using StardewValley;
using StardewValley.GameData.Crops;
using StardewValley.TerrainFeatures;

namespace StardewHelper.Features;

internal static class HarvestAssist
{
    public static void TryOne(Farmer player, int radius)
    {
        var location = player.currentLocation;
        if ((!location.IsFarm && !location.IsGreenhouse) || player.freeSpotsInInventory() == 0)
            return;

        foreach (var tile in Nearby.Tiles(player.Tile, radius))
        {
            if (location.terrainFeatures.TryGetValue(tile, out var feature)
                && feature is HoeDirt soil && soil.readyForHarvest()
                && soil.crop is { } crop && !crop.dead.Value && crop.GetHarvestMethod() == HarvestMethod.Grab)
            {
                soil.performUseAction(tile);
                return;
            }
        }
    }
}
