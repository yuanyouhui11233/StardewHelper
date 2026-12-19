using Microsoft.Xna.Framework;
using StardewValley;
using StardewHelper.Features;

namespace StardewHelper.Farming;

internal sealed class GateAssist
{
    private readonly Dictionary<Fence, (GameLocation Map, Vector2 Tile)> opened = new();

    public void Reset() => opened.Clear();

    public void Update(Farmer player, bool enabled)
    {
        var map = player.currentLocation;
        foreach (var (gate, at) in opened.ToArray())
        {
            if (at.Map == map && Vector2.DistanceSquared(at.Tile, player.Tile) <= 5) continue;
            if (at.Map.Objects.TryGetValue(at.Tile, out var current) && ReferenceEquals(current, gate)
                && gate.isGate.Value && gate.gatePosition.Value != Fence.gateClosedPosition)
            {
                var bounds = new Rectangle((int)at.Tile.X * 64, (int)at.Tile.Y * 64, 64, 64);
                if (at.Map.Animals.Values.Any(a => a.GetBoundingBox().Intersects(bounds))
                    || at.Map.characters.Any(n => n.GetBoundingBox().Intersects(bounds))) continue;
                gate.toggleGate(player, false, false);
            }
            opened.Remove(gate);
        }
        if (!enabled) return;
        foreach (var tile in Nearby.Tiles(player.Tile, 1))
        {
            if (map.Objects.TryGetValue(tile, out var obj) && obj is Fence gate && gate.isGate.Value
                && gate.gatePosition.Value == Fence.gateClosedPosition && gate.gateMotion == 0 && !opened.ContainsKey(gate))
            {
                gate.toggleGate(player, true, false);
                opened[gate] = (map, tile);
            }
        }
    }
}
