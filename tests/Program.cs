using StardewHelper.Core;

static void Equal(int expected, int actual, string test)
{
    if (expected != actual)
        throw new Exception($"{test}: expected {expected}, got {actual}");
    Console.WriteLine($"PASS {test}");
}

var clock = new GameClock();
foreach (int percent in new[] { 50, 75, 100 })
{
    clock.Reset();
    int elapsed = clock.Scale(100, percent);
    for (int i = 0; i < 100; i++)
        elapsed = clock.Scale(elapsed + 17, percent);
    Equal(100 + 17 * percent, elapsed, $"clock {percent}% with fractional ticks");
}
Equal(5, clock.Scale(5, 50), "game interval rollover");
Equal(5, clock.Scale(6, 50), "hold fractional millisecond");
clock.Reset();
Equal(700, clock.Scale(700, 50), "resume after pause");
Equal(700, clock.Scale(701, 50), "discard pre-pause fraction");
Equal(100, GameClock.Normalize(0), "invalid config");
Equal(100, GameClock.Next(GameClock.Next(GameClock.Next(100))), "speed cycle");

static void Check(bool condition, string test)
{
    if (!condition)
        throw new Exception(test);
    Console.WriteLine($"PASS {test}");
}

Check(!InventoryRules.CanStash(11, 0, false, 999), "protect last toolbar slot");
Check(InventoryRules.CanStash(12, 0, false, 999), "allow first backpack slot");
Check(!InventoryRules.CanStash(12, 12, false, 999), "protect selected slot");
Check(!InventoryRules.CanStash(12, 0, true, 999), "protect quest item");
Check(!InventoryRules.CanStash(12, 0, false, 1), "protect nonstackable");
Check(InventoryRules.CanProcess("(BC)12") && InventoryRules.CanProcess("(BC)15"), "allow keg and jar");
Check(!InventoryRules.CanProcess("(BC)13"), "skip other machines");
Check(InventoryRules.CanLoad(false, 0, true), "accept normal produce");
Check(!InventoryRules.CanLoad(true, 0, true), "skip quest produce");
Check(!InventoryRules.CanLoad(false, 1, true), "skip silver produce");
Check(!InventoryRules.CanLoad(false, 0, false), "skip non-produce");

Equal(0, StorageRules.Rank(true, true, true, true), "prefer exact stack");
Equal(1, StorageRules.Rank(false, true, true, true), "prefer same id over category");
Equal(2, StorageRules.Rank(false, false, true, true), "homogeneous category fallback");
Equal(StorageRules.NoMatch, StorageRules.Rank(false, false, false, true), "skip mixed and empty boxes");
Equal(StorageRules.NoMatch, StorageRules.Rank(false, true, true, false), "nearby needs stack");
Equal(1, StorageRules.Moved(10, 9), "partial transfer");
Equal(0, StorageRules.Moved(10, 10), "full inventory");
Equal(10, StorageRules.Moved(10, 0), "full transfer");
Check(StorageRules.Matches(" 铁锭 ", "铁锭", "资源", "农场", "(O)335"), "search display name");
Check(StorageRules.Matches("农场", "铁锭", "资源", "农场", "(O)335"), "search location");
Check(StorageRules.Matches("资源", "铁锭", "资源", "农场", "(O)335"), "search category");
Check(StorageRules.Matches("(o)335", "铁锭", "资源", "农场", "(O)335"), "search id");
Check(!StorageRules.Matches("木", "铁锭", "资源", "农场", "(O)335"), "unrelated query");
var settings = new StorageSettings();
settings.Reserves.Add("(O)388|0", new ReserveRule { Label = "木材", Keep = 100 });
Check(!StorageRules.ShouldShip(settings, false, 1750, 1800), "default no sales");
settings.ShippingEnabled = true;
Check(!StorageRules.ShouldShip(settings, true, 1750, 1800), "pause blocks sales");
Check(StorageRules.ShouldShip(settings, false, 1750, 1800), "scheduled sales");
Check(!StorageRules.ShouldShip(settings, false, 1800, 1810), "no repeated sales");
Equal(6, StorageRules.Excess(106, 100), "preserve reserve");
Equal(0, StorageRules.Excess(98, 100), "insufficient inventory");
Equal(0, StorageRules.Excess(108, -1), "invalid reserve");
Equal(108, StorageRules.Excess(108, 0), "explicit zero");
settings.LockedSlots.Add(15);
var json = System.Text.Json.JsonSerializer.Serialize(settings);
var saved = System.Text.Json.JsonSerializer.Deserialize<StorageSettings>(json);
Check(saved.LockedSlots.Contains(15) && saved.Reserves["(O)388|0"].Keep == 100, "settings round trip");
Check(new StorageSettings().LockedSlots.Count == 0, "no cross-save state");
Equal(1, PanelRules.Radius(-1, 5), "minimum radius");
Equal(5, PanelRules.Radius(200, 5), "maximum radius");
Check(PanelRules.Matches(" FISH ", "钓鱼", "钓鱼辅助", "fish"), "settings search alias");
Check(PanelRules.Matches("仓储", "仓储", "附近归仓", "stash"), "settings search group");
Check(!PanelRules.CanBind('K', 'V', "KVJP"), "duplicate key rejected");
Check(PanelRules.CanBind('K', 'K', "KVJP"), "retaining key allowed");
Check(PanelRules.CanBind('K', 'N', "KVJP"), "new key allowed");
var slots = new StorageSettings();
Check(slots.IsLocked(2) && !slots.IsLocked(12), "protect toolbar by default");
slots.ToggleLock(2);
slots.ToggleLock(12);
Check(!slots.IsLocked(2) && slots.IsLocked(12), "unlock toolbar and lock bag");
Check(InventoryRules.CanStash(2, 0, false, 999, true), "smart stash allows unlocked toolbar");
Check(!InventoryRules.CanStash(2, 2, false, 999, true), "always protect selected slot");

Check(FarmRules.CanMature(0,24,4,new[]{0}), "plant for day 28");
Check(!FarmRules.CanMature(0,25,4,new[]{0}), "no time before season change");
Check(!FarmRules.CanMature(0,28,1,new[]{0}), "last day no extra harvest");
Check(FarmRules.CanMature(1,27,14,new[]{1,2}), "summer to fall crop");
Check(FarmRules.CanMature(3,28,8,new[]{3,0}), "winter to spring crop");
Check(!FarmRules.CanMature(0,25,10,new[]{0,2}), "gap between seasons");
Check(!FarmRules.CanMature(1,5,4,new[]{0}), "wrong season");
Check(!FarmRules.CanMature(1,29,4,new[]{1}), "invalid day");
Check(FarmRules.WaterCost(true,false,0)==2f, "basic cost");
Check(FarmRules.WaterCost(true,false,10)==1f, "farming level affects cost");
Check(FarmRules.WaterCost(true,true,10)==0f, "efficient enchantment");
Check(FarmRules.WaterCost(false,false,0)==0f, "free water option");
Check(!FarmRules.HasEnergy(11f,2f) && FarmRules.HasEnergy(12f,2f), "protect last ten energy");
Check(FarmRules.HasEnergy(1f,0f), "zero cost does not require reserve");
Equal(-1,FarmRules.FertilizerIndex("unknown"),"invalid fertilizer");
Equal(9,FarmRules.Fertilizers.Select(x=>x.Id).Distinct().Count(),"distinct fertilizer options");
