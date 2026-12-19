using StardewValley;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;
using StardewHelper.Core;
using StardewHelper.Features;

namespace StardewHelper.Farming;

internal static class Irrigation
{
    public static bool Refill(Farmer player, WateringCan can)
    {
        if (can.IsBottomless || can.WaterLeft >= can.waterCanMax) return false;
        var map = player.currentLocation;
        foreach (var tile in Nearby.Tiles(player.Tile, 1))
        {
            if (!map.isTileOnMap(tile) || !map.CanRefillWateringCanOnTile((int)tile.X, (int)tile.Y)) continue;
            can.WaterLeft = can.waterCanMax;
            return true;
        }
        return false;
    }

    public static bool Water(HoeDirt soil, Farmer player, WateringCan can, ModConfig config)
    {
        var map = soil.Location;
        if (map == null || soil.crop == null || soil.crop.dead.Value || soil.isWatered()
            || !soil.needsWatering() || (config.SkipRain && map.IsOutdoors && map.IsRainingHere())
            || (!can.IsBottomless && can.WaterLeft <= 0)) return false;

        float cost = FarmRules.WaterCost(config.WaterStamina, can.IsEfficient, player.FarmingLevel);
        if (!FarmRules.HasEnergy(player.Stamina, cost)) return false;
        // Apply one uncharged tile on the target soil, even when the player is indoors.
        soil.performToolAction(can, 0, soil.Tile);
        if (!soil.isWatered()) return false;
        if (!can.IsBottomless) can.WaterLeft--;
        if (cost > 0) player.Stamina -= cost;
        return true;
    }
}
