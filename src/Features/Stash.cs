using StardewHelper.Core;
using StardewHelper.Storage;
using StardewValley;
using StardewValley.Objects;

namespace StardewHelper.Features;

internal static class Stash
{
    public static int Run(Farmer player, StorageSettings settings, int radius)
    {
        var location = player.currentLocation;
        var nearby = Nearby.Tiles(player.Tile, radius)
            .Where(tile => location.Objects.TryGetValue(tile, out var obj) && obj is Chest)
            .Select(tile => new Box(location, tile, (Chest)location.Objects[tile]));
        return Depot.Stash(player, nearby, settings, smart: false);
    }
}
