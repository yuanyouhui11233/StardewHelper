using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.TerrainFeatures;
using StardewValley.Tools;
using StardewHelper.Features;

namespace StardewHelper.Farming;

// Work in small batches on the game thread. Revalidate references before each action.
internal sealed class FarmRoutine
{
    private readonly GateAssist gates = new();
    private readonly Queue<HoeDirt> fields = new();
    private readonly Queue<(GameLocation Map, FarmAnimal Animal)> animals = new();
    private readonly HashSet<AnimalHouse> fed = new();
    private uint? scannedAt;

    public void Refresh()
    {
        fields.Clear();
        animals.Clear();
        scannedAt = null;
    }

    public void Reset()
    {
        Refresh();
        gates.Reset();
        fed.Clear();
    }

    private void Scan(Farmer player, ModConfig cfg, uint tick)
    {
        scannedAt = tick;
        bool crops = cfg.WholeFarm && cfg.AutoWater && fields.Count == 0;
        bool livestock = (cfg.PetAll || cfg.CollectProducts) && animals.Count == 0 && Game1.timeOfDay < 1900;
        if (!crops && !livestock && !cfg.FeedAnimals && !cfg.CollectProducts) return;

        Utility.ForEachLocation(map =>
        {
            if (map.IsTemporary) return true;
            if (crops && HarvestAssist.IsField(map))
            {
                foreach (var feature in map.terrainFeatures.Values)
                    if (feature is HoeDirt { crop: not null } soil && !soil.isWatered() && soil.needsWatering())
                        fields.Enqueue(soil);
            }
            if (map is AnimalHouse house)
            {
                if (cfg.FeedAnimals && fed.Add(house)) Livestock.Feed(house);
                if (cfg.CollectProducts && Game1.timeOfDay < 1900) Livestock.Gather(house, player);
            }
            if (livestock && map is Farm or AnimalHouse)
                foreach (var animal in map.Animals.Values)
                    if ((cfg.PetAll && !animal.wasPet.Value)
                        || (cfg.CollectProducts && !string.IsNullOrEmpty(animal.currentProduce.Value)))
                        animals.Enqueue((map, animal));
            return true;
        }, includeInteriors: true, includeGenerated: false);
    }

    public void Tick(Farmer player, ModConfig cfg, uint tick)
    {
        gates.Update(player, cfg.AutoGate);
        if (player.isRidingHorse()) return;
        if (scannedAt == null || tick - scannedAt.Value >= 600) Scan(player, cfg, tick);

        if (cfg.AutoWater || cfg.Refill)
        {
            var can = player.Items.OfType<WateringCan>().FirstOrDefault();
            if (can != null)
            {
                if (cfg.Refill && tick % 30 == 0) Irrigation.Refill(player, can);
                if (cfg.AutoWater && cfg.WholeFarm)
                {
                    for (int i = 0; i < 3 && fields.TryPeek(out var soil); i++)
                    {
                        if (!can.IsBottomless && can.WaterLeft <= 0) break;
                        fields.Dequeue();
                        if (soil.Location != null && soil.Location.terrainFeatures.TryGetValue(soil.Tile, out var feature)
                            && ReferenceEquals(feature, soil)) Irrigation.Water(soil, player, can, cfg);
                    }
                }
            }
        }
        if (tick % 15 != 0) return;
        if (Game1.timeOfDay < 1900 && animals.TryDequeue(out var job)
            && job.Map.Animals.TryGetValue(job.Animal.myID.Value, out var animal)
            && ReferenceEquals(job.Animal, animal))
        {
            if (cfg.PetAll && !animal.wasPet.Value && Livestock.CanPet(player)) animal.pet(player, false);
            if (cfg.CollectProducts && Game1.activeClickableMenu == null && Livestock.TryCollect(animal, player)) return;
        }
        if (Game1.activeClickableMenu != null) return;
        if (cfg.ClearDebris && tick % 30 == 0) ToolAssist.ClearOne(player);
        if ((cfg.Fertilize || cfg.AutoWater && !cfg.WholeFarm) && HarvestAssist.IsField(player.currentLocation))
            TendNearby(player, cfg);
    }

    private static void TendNearby(Farmer player, ModConfig cfg)
    {
        var supplies = new Supplies(player, cfg.UseStorage);
        var can = cfg.AutoWater && !cfg.WholeFarm ? player.Items.OfType<WateringCan>().FirstOrDefault() : null;
        foreach (var tile in Nearby.Tiles(player.Tile, 1))
        {
            if (!player.currentLocation.terrainFeatures.TryGetValue(tile, out var feature)
                || feature is not HoeDirt { crop: { } crop } soil || crop.dead.Value) continue;
            if (can != null) Irrigation.Water(soil, player, can, cfg);
            if (cfg.Fertilize && crop.currentPhase.Value == 0 && crop.dayOfCurrentPhase.Value == 0)
                Planting.Fertilize(soil, player, cfg, supplies);
        }
    }
}
