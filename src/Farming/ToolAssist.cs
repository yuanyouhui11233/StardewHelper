using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;
using StardewHelper.Core;
using StardewHelper.Features;

namespace StardewHelper.Farming;

internal static class ToolAssist
{
    public static void Select(Farmer player, Vector2 tile)
    {
        if (player.CurrentItem is not (null or Tool) || player.isRidingHorse()
            || Vector2.DistanceSquared(player.Tile, tile) > 2) return;

        var map = player.currentLocation;
        Func<Tool, bool>? match = null;
        if (map.Objects.TryGetValue(tile, out var obj))
        {
            if (obj.IsBreakableStone()) match = t => t is Pickaxe;
            else if (obj.IsTwig()) match = t => t is Axe;
            else if (obj.IsWeeds()) match = t => t.isScythe();
        }
        else if (map.terrainFeatures.TryGetValue(tile, out var feature))
        {
            if (feature is Tree) match = t => t is Axe;
            else if (feature is HoeDirt { crop: { } crop } dirt && !crop.dead.Value)
            {
                if (dirt.readyForHarvest() && crop.GetHarvestMethod() == StardewValley.GameData.Crops.HarvestMethod.Scythe)
                    match = t => t.isScythe();
                else if (!dirt.isWatered() && dirt.needsWatering()) match = t => t is WateringCan;
            }
        }
        if (match == null || player.CurrentTool is { } held && match(held)) return;
        for (int i = 0; i < player.Items.Count; i++)
        {
            if (player.Items[i] is not Tool tool || !match(tool)) continue;
            player.CurrentToolIndex = i;
            return;
        }
    }

    public static void ClearOne(Farmer player)
    {
        var map = player.currentLocation;
        if (map is not Farm || player.toolPower.Value != 0) return;
        foreach (var tile in Nearby.Tiles(player.Tile, 1))
        {
            if (!map.Objects.TryGetValue(tile, out var obj) || obj.bigCraftable.Value || obj.questItem.Value
                || obj.specialItem || obj.isTemporarilyInvisible || obj.Type != "Litter"
                || map.terrainFeatures.ContainsKey(tile)) continue;
            if (obj.IsWeeds())
            {
                if (!player.Items.OfType<Tool>().Any(t => t.isScythe())) continue;
                if (!obj.CanBeGrabbed) continue;
                obj.cutWeed(player);
                if (map.Objects.TryGetValue(tile, out var remaining) && ReferenceEquals(obj, remaining))
                    map.removeObject(tile, false);
                return;
            }

            // Limit automatic swings to ordinary farm stones and twigs. Never swing at a tree or crop.
            Tool? tool = obj.IsTwig() ? player.Items.OfType<Axe>().FirstOrDefault()
                : obj.IsBreakableStone() && obj.ItemId is "343" or "450" ? player.Items.OfType<Pickaxe>().FirstOrDefault() : null;
            if (tool == null || !FarmRules.HasEnergy(player.Stamina, 2)) continue;
            tool.DoFunction(map, (int)tile.X * 64 + 32, (int)tile.Y * 64 + 32, 1, player);
            return;
        }
    }
}
