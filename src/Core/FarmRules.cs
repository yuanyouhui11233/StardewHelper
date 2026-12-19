namespace StardewHelper.Core;

internal static class FarmRules
{
    // Planting today gives the first growth tick tonight. Day 28 isn't an extra harvest day.
    public static bool CanMature(int season, int day, int growthDays, IEnumerable<int> allowed)
    {
        if (season is < 0 or > 3 || day is < 1 or > 28 || growthDays <= 0) return false;
        var seasons = allowed.ToHashSet();
        if (!seasons.Contains(season)) return false;
        int nights = 28 - day;
        for (int next = 1; next <= 4 && nights < growthDays; next++)
        {
            if (!seasons.Contains((season + next) % 4)) return false;
            nights += 28;
        }
        return true;
    }

    public static float WaterCost(bool charge, bool efficient, int farmingLevel) =>
        !charge || efficient ? 0f : Math.Max(0f, 2f - farmingLevel * 0.1f);

    public static bool HasEnergy(float stamina, float cost) => cost == 0 || stamina >= cost + 10f;

    public static readonly (string Id, string Label)[] Fertilizers =
    {
        ("368", "初级肥料"), ("369", "高级肥料"), ("919", "顶级肥料"),
        ("465", "生长激素"), ("466", "高级生长激素"), ("918", "顶级生长激素"),
        ("370", "初级保湿土"), ("371", "高级保湿土"), ("920", "顶级保湿土")
    };

    public static int FertilizerIndex(string id) => Array.FindIndex(Fertilizers, f => f.Id == id);
}
