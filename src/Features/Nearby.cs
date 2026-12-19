using Microsoft.Xna.Framework;

namespace StardewHelper.Features;

internal static class Nearby
{
    public static IEnumerable<Vector2> Tiles(Vector2 origin, int radius)
    {
        for (int y = -radius; y <= radius; y++)
            for (int x = -radius; x <= radius; x++)
                yield return origin + new Vector2(x, y);
    }
}
