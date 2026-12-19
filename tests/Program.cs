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
