namespace StardewHelper.Core;

/// <summary>Inventory decisions that don't need a running game.</summary>
internal static class InventoryRules
{
    private const int ToolbarSize = 12;

    public static bool CanStash(int index, int selected, bool questItem, int stackLimit, bool allowToolbar = false)
        => (index >= ToolbarSize || allowToolbar) && index != selected && !questItem && stackLimit > 1;

    public static bool CanProcess(string machineId)
        => machineId is "(BC)12" or "(BC)15"; // keg, preserves jar

    public static bool CanLoad(bool questItem, int quality, bool fruitOrVegetable)
        => !questItem && quality == 0 && fruitOrVegetable;
}
