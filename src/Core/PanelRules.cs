namespace StardewHelper.Core;

internal static class PanelRules
{
    public static int Radius(int value, int max) => Math.Clamp(value, 1, max);

    public static bool Matches(string text, string category, string label, string keywords)
        => string.IsNullOrWhiteSpace(text)
            || $"{category} {label} {keywords}".Contains(text.Trim(), StringComparison.OrdinalIgnoreCase);

    public static bool CanBind<T>(T selected, T candidate, IEnumerable<T> current)
        => EqualityComparer<T>.Default.Equals(selected, candidate) || !current.Contains(candidate);
}
