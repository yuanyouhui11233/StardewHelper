namespace StardewHelper.Core;

// Stored per save. Selling requires both a confirmed item rule and a separate master switch.
public sealed class StorageSettings
{
    public HashSet<int> LockedSlots { get; set; } = new();
    public HashSet<int> UnlockedToolbar { get; set; } = new();
    public bool IsLocked(int slot) => slot < 12 ? !UnlockedToolbar.Contains(slot) : LockedSlots.Contains(slot);

    public void ToggleLock(int slot)
    {
        var slots = slot < 12 ? UnlockedToolbar : LockedSlots;
        if (!slots.Add(slot)) slots.Remove(slot);
    }

    public Dictionary<string, ReserveRule> Reserves { get; set; } = new();
    public bool ShippingEnabled { get; set; }
}

public sealed class ReserveRule
{
    public string Label { get; set; } = "";
    public int Keep { get; set; }
}

internal static class StorageRules
{
    public const int MaxKeep = 99999999;
    public const int NoMatch = 3;

    public static int Rank(bool stackable, bool sameId, bool singleCategory, bool smart)
    {
        if (stackable) return 0;
        if (!smart) return NoMatch;
        return sameId ? 1 : singleCategory ? 2 : NoMatch;
    }

    public static int Excess(int total, int keep) =>
        keep is < 0 or > MaxKeep || total <= keep ? 0 : total - keep;

    public static bool ShouldShip(StorageSettings settings, bool paused, int before, int now)
        => settings.ShippingEnabled && !paused && settings.Reserves.Count > 0
            && before < 1800 && now >= 1800;

    public static bool Matches(string query, string name, string category, string location, string id)
        => string.IsNullOrWhiteSpace(query)
            || new[] { name, category, location, id }.Any(s => s.Contains(query.Trim(), StringComparison.OrdinalIgnoreCase));

    // Only release the amount accepted by the destination, including partial stacks.
    public static int Moved(int offered, int remaining)
    {
        if (offered < 0 || remaining < 0 || remaining > offered)
            throw new ArgumentOutOfRangeException(nameof(remaining));
        return offered - remaining;
    }
}
