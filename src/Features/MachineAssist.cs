using StardewHelper.Core;
using StardewValley;
using SObject = StardewValley.Object;

namespace StardewHelper.Features;

internal static class MachineAssist
{
    public static void TryOne(Farmer player, int radius, bool load)
    {
        var location = player.currentLocation;
        foreach (var tile in Nearby.Tiles(player.Tile, radius))
        {
            if (!location.Objects.TryGetValue(tile, out var machine)
                || !InventoryRules.CanProcess(machine.QualifiedItemId))
                continue;

            if (machine.readyForHarvest.Value && machine.heldObject.Value is { } output
                && player.couldInventoryAcceptThisItem(output))
            {
                machine.checkForAction(player, false);
                return;
            }

            // PlaceInMachine deducts the input. Never decrement the stack a second time.
            if (load && machine.heldObject.Value is null && player.ActiveObject is { } input
                && InventoryRules.CanLoad(input.questItem.Value, input.Quality,
                    input.Category is SObject.FruitsCategory or SObject.VegetableCategory)
                && machine.GetMachineData() is { } data
                && machine.PlaceInMachine(data, input, false, player, false, true))
                return;
        }
    }
}
