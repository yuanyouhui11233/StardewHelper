using Microsoft.Xna.Framework;

namespace StardewHelper.Features;

internal static class Nearby
{
    public static IEnumerable<Vector2> Tiles(Vector2 origin)
    {
        for (int y = -1; y <= 1; y++)
            for (int x = -1; x <= 1; x++)
                yield return origin + new Vector2(x, y);
    }
}
