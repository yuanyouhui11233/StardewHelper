using StardewModdingAPI;

namespace StardewHelper;

public sealed class ModConfig
{
    public SButton MenuKey { get; set; } = SButton.K;
    public SButton StorageKey { get; set; } = SButton.V;
    public SButton StashKey { get; set; } = SButton.J;
    public SButton PauseKey { get; set; } = SButton.P;
    public bool Fishing { get; set; }
    public bool Harvest { get; set; }
    public bool PetAnimals { get; set; }
    public bool Machines { get; set; }
    public bool AutoLoad { get; set; } = true;
    public bool AutoHook { get; set; } = true;
    public bool FollowFish { get; set; } = true;
    public int HarvestRadius { get; set; } = 1;
    public int PetRadius { get; set; } = 2;
    public int MachineRadius { get; set; } = 1;
    public int StashRadius { get; set; } = 1;
    public int ClockPercent { get; set; } = 100;
}
