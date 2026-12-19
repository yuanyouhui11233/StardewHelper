using StardewModdingAPI;

namespace StardewHelper;

public sealed class ModConfig
{
    public SButton MenuKey { get; set; } = SButton.K;
    public SButton StashKey { get; set; } = SButton.J;
    public SButton PauseKey { get; set; } = SButton.P;
    public bool Fishing { get; set; }
    public bool Harvest { get; set; }
    public bool PetAnimals { get; set; }
    public bool Machines { get; set; }
    public int ClockPercent { get; set; } = 100;
}
