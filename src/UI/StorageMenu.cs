using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewValley;
using StardewValley.Menus;
using StardewHelper.Core;
using StardewHelper.Storage;

namespace StardewHelper.UI;

internal sealed partial class StorageMenu : PanelMenu
{
    private enum Tab { Inventory, Backpack, Shipping }
    private Tab tab;
    private readonly StorageSettings settings;
    private readonly Action save;
    private List<Box> boxes = new();
    private List<Stock> stocks = new();
    private List<Stock> filtered = new();
    private Dictionary<string, int> totals = new();
    private string query = "";
    private string message = "";
    private int page;
    private long filteredCount;
    private string? editing;
    private string editingName = "";
    private bool confirmShipping;
    public StorageMenu(StorageSettings settings, Action save, Action<Exception> onError) : base(onError)
    {
        this.settings = settings;
        this.save = save;
        Reload();
    }

    private void Reload()
    {
        boxes = Depot.Scan();
        stocks = Depot.Contents(boxes).OrderBy(s => s.Item.DisplayName).ThenBy(s => s.Item.Quality).ToList();
        totals = stocks.Where(s => s.CanShip).GroupBy(s => s.Key).ToDictionary(g => g.Key, g => g.Sum(s => s.Item.Stack));
        Filter();
    }

    private void Filter()
    {
        filtered = string.IsNullOrWhiteSpace(query) ? stocks : stocks.Where(s => s.Matches(query)).ToList();
        filteredCount = filtered.Sum(s => (long)s.Item.Stack);
        page = Math.Min(page, LastPage);
    }

    private int LastPage => Math.Max(0, ((tab == Tab.Shipping ? settings.Reserves.Count : filtered.Count) - 1) / PageSize);

    private void Switch(Tab target)
    {
        tab = target;
        input.Selected = false;
        input.numbersOnly = false;
        input.textLimit = 32;
        input.Text = query;
        confirmShipping = false;
        editing = null;
        message = "";
        page = 0;
    }

    private void Craft()
    {
        // Use vanilla crafting so recipe checks, consumption and XP stay in the game.
        var containers = Depot.Scan().Select(box => box.Items).ToList();
        int w = 800 + borderWidth * 2, h = 600 + borderWidth * 2;
        var menu = new CraftingPage((Game1.uiViewport.Width - w) / 2, (Game1.uiViewport.Height - h) / 2,
            w, h, cooking: false, standaloneMenu: true, materialContainers: containers);
        input.Selected = false;
        Game1.activeClickableMenu = menu;
    }

    public override void update(GameTime time)
    {
        base.update(time);
        if (tab == Tab.Inventory && editing == null && input.Text != query)
        {
            query = input.Text;
            page = 0;
            message = "";
            Filter();
            buttons.Clear();
        }
    }

    public override void receiveKeyPress(Keys key)
    {
        if (key == Keys.Escape)
        {
            if (editing != null || confirmShipping) Switch(tab);
            else if (input.Selected) input.Selected = false;
            else exitThisMenu();
            buttons.Clear();
            return;
        }
        if (input.Selected)
        {
            if (key == Keys.Enter) input.Selected = false;
            return;
        }
        base.receiveKeyPress(key);
    }

    public override void receiveScrollWheelAction(int direction)
    {
        if (tab == Tab.Backpack || editing != null || confirmShipping) return;
        page = Math.Clamp(page - Math.Sign(direction), 0, LastPage);
        buttons.Clear();
    }

}
