using StardewHelper.Core;
using StardewValley;

namespace StardewHelper.Storage;

internal static class Shipping
{
    public static int SendSurplus(StorageSettings settings)
    {
        if (!settings.ShippingEnabled) return 0;
        return Send(settings, Depot.Scan(), Game1.getFarm(), Game1.player);
    }

    internal static int Send(StorageSettings settings, List<Box> boxes, Farm farm, Farmer player)
    {
        var bin = farm.getShippingBin(player);
        int moved = 0;
        // Snapshot before removing entries. Recompute totals from live chests, never from the UI.
        var groups = Depot.Contents(boxes)
            .Where(s => settings.Reserves.ContainsKey(s.Key) && s.CanShip)
            .GroupBy(s => s.Key).ToList();
        foreach (var group in groups)
        {
            var rule = settings.Reserves[group.Key];
            int excess = StorageRules.Excess(group.Sum(s => s.Item.Stack), rule.Keep);
            foreach (var stock in group.Reverse())
            {
                if (excess == 0) break;
                if (!stock.Box.Available) continue;
                var contents = stock.Box.Items;
                int index = contents.IndexOf(stock.Item);
                if (index < 0 || !ReferenceEquals(contents[index], stock.Item)) continue;
                int count = Math.Min(excess, stock.Item.Stack);
                var shipment = stock.Item.getOne();
                shipment.Stack = count;
                if (count == stock.Item.Stack) contents.RemoveAt(index);
                else stock.Item.Stack -= count;
                try { bin.Add(shipment); }
                catch
                {
                    if (contents.Contains(stock.Item)) stock.Item.Stack += count;
                    else contents.Insert(index, stock.Item);
                    throw;
                }
                farm.lastItemShipped = shipment;
                moved += count;
                excess -= count;
            }
        }
        return moved;
    }
}
