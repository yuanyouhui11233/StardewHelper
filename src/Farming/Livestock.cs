using StardewValley;
using StardewValley.Tools;
using StardewHelper.Core;
using SObject = StardewValley.Object;

namespace StardewHelper.Farming;

internal static class Livestock
{
    public static bool CanPet(Farmer player) =>
        Game1.timeOfDay < 1900 && player.ActiveObject?.QualifiedItemId != "(O)GoldenAnimalCracker";

    public static bool TryCollect(FarmAnimal animal, Farmer player)
    {
        if (string.IsNullOrEmpty(animal.currentProduce.Value) || !animal.isAdult()
            || !FarmRules.HasEnergy(player.Stamina, 4)) return false;
        var tool = player.Items.OfType<Tool>().FirstOrDefault(t =>
            t is MilkPail or Shears && animal.CanGetProduceWithTool(t));
        if (tool == null) return false;
        var preview = ItemRegistry.Create(animal.currentProduce.Value, animal.hasEatenAnimalCracker.Value ? 2 : 1,
            animal.produceQuality.Value);
        if (!player.couldInventoryAcceptThisItem(preview)) return false;
        // Let the native tools handle product quality, animal crackers, friendship, XP and energy.
        if (tool is MilkPail pail) pail.animal = animal;
        else if (tool is Shears shears) shears.animal = animal;
        tool.DoFunction(animal.currentLocation ?? player.currentLocation, 0, 0, 0, player);
        return string.IsNullOrEmpty(animal.currentProduce.Value);
    }

    public static void Gather(AnimalHouse house, Farmer player)
    {
        foreach (var (tile, product) in house.Objects.Pairs.ToArray())
        {
            if (!product.CanBeGrabbed || product.isTemporarilyInvisible || product.bigCraftable.Value || product.questItem.Value || product.specialItem
                || !(product.Category == SObject.EggCategory || product.ItemId is "440" or "444" or "446")
                || !player.couldInventoryAcceptThisItem(product)) continue;
            var copy = product.getOne();
            copy.Stack = product.Stack;
            int moved = StorageRules.Moved(product.Stack, player.addItemToInventory(copy)?.Stack ?? 0);
            if (moved == product.Stack) house.removeObject(tile, false);
            else if (moved > 0) product.Stack -= moved;
        }
    }

    public static void Feed(AnimalHouse house)
    {
        if (house.animalsThatLiveHere.Count > 0 && house.Map != null)
            house.feedAllAnimals();
    }
}
