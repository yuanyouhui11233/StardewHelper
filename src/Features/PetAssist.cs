using Microsoft.Xna.Framework;
using StardewValley;

namespace StardewHelper.Features;

internal static class PetAssist
{
    public static void TryOne(Farmer player, int radius)
    {
        if (!StardewHelper.Farming.Livestock.CanPet(player))
            return;

        foreach (var animal in player.currentLocation.Animals.Values)
        {
            if (!animal.wasPet.Value && Vector2.DistanceSquared(animal.Tile, player.Tile) <= radius * radius)
            {
                animal.pet(player, false);
                return;
            }
        }
    }
}
