using StardewModdingAPI;

namespace StardewHelper;

public sealed class ModConfig
{
    public SButton MenuKey { get; set; } = SButton.K;
    public SButton StorageKey { get; set; } = SButton.V;
    public SButton StashKey { get; set; } = SButton.J;
    public SButton PauseKey { get; set; } = SButton.P;
    public bool AutoWater { get; set; }
    public bool WholeFarm { get; set; } = true;
    public bool WaterStamina { get; set; } = true;
    public bool SkipRain { get; set; } = true;
    public bool Refill { get; set; }
    public bool Replant { get; set; }
    public bool CheckSeason { get; set; } = true;
    public bool UseStorage { get; set; }
    public bool StoreHarvest { get; set; }
    public bool Fertilize { get; set; }
    public string FertilizerId { get; set; } = "368";
    public bool PetAll { get; set; }
    public bool CollectProducts { get; set; }
    public bool FeedAnimals { get; set; }
    public bool SwitchTools { get; set; }
    public bool AutoGate { get; set; }
    public bool ClearDebris { get; set; }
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
