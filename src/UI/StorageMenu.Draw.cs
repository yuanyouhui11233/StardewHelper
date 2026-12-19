using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewHelper.Core;
using StardewHelper.Storage;

namespace StardewHelper.UI;

internal sealed partial class StorageMenu
{
    public override void draw(SpriteBatch b)
    {
        buttons.Clear();
        Fill(b, new Rectangle(0, 0, Game1.uiViewport.Width, Game1.uiViewport.Height), Color.Black * 0.55f);
        drawTextureBox(b, xPositionOnScreen, yPositionOnScreen, width, height, Color.White);
        if (editing != null) DrawEditor(b, editing);
        else if (confirmShipping) DrawConfirmation(b);
        else
        {
            Button(b, $"库存 · {boxes.Count} 箱", 34, 30, 164, () => Switch(Tab.Inventory), tab == Tab.Inventory);
            Button(b, "背包锁定", 208, 30, 140, () => Switch(Tab.Backpack), tab == Tab.Backpack);
            Button(b, "出货规则", 358, 30, 140, () => Switch(Tab.Shipping), tab == Tab.Shipping);
            Button(b, "跨箱制作", 546, 30, 144, Craft);
            Button(b, "关闭  Esc", 700, 30, 130, () => exitThisMenu());
            if (tab == Tab.Inventory) DrawInventory(b);
            else if (tab == Tab.Backpack) DrawBackpack(b);
            else DrawShipping(b);

            if (tab != Tab.Backpack)
            {
                Button(b, "上一页", 546, 522, 92, () => page--, enabled: page > 0);
                Text(b, $"{page + 1} / {LastPage + 1}", 640, 524, 96, Ink, true);
                Button(b, "下一页", 738, 522, 92, () => page++, enabled: page < LastPage);
            }
        }
        drawMouse(b);
    }

    private void Take(Stock stock, int count)
    {
        int moved = Depot.Withdraw(stock, Game1.player, count);
        message = moved == 0 ? "没有取出物品，请检查背包空间" : $"已取出 {stock.Label} × {moved}";
        Reload();
    }

    private void DrawInventory(SpriteBatch b)
    {
        Input(b, "点击搜索物品、类别、地点或编号", 34, 82, 390);
        Button(b, "清空", 430, 82, 80, () => input.Text = "");
        Button(b, "刷新", 518, 82, 80, Reload);
        Button(b, "全局智能归仓", 610, 82, 220, () =>
        {
            int moved = Depot.Stash(Game1.player, Depot.Scan(), settings, smart: true);
            message = $"已归仓 {moved} 件，保留选中格和锁定格";
            Reload();
        }, true);
        Text(b, "物品 / 品质", 40, 124, 194);
        Text(b, "所在位置 · 箱子坐标", 238, 124, 209);
        Text(b, "数量", 453, 124, 68);
        Text(b, "从本堆取出", 542, 124, 174);
        Text(b, "出货", 748, 124, 82);
        int y = 160;
        foreach (var stock in filtered.Skip(page * PageSize).Take(PageSize))
        {
            Fill(b, Rect(34, y, 796, 46), Paper * 0.55f);
            stock.Item.drawInMenu(b, Rect(54, y + 19, 0, 0).Location.ToVector2() - new Vector2(32),
                0.55f * scale, 1f, 0.9f, StackDrawType.Hide);
            Text(b, stock.Label, 82, y + 7, 148);
            Text(b, stock.Box.Address, 238, y + 7, 206);
            Text(b, stock.Item.Stack.ToString(), 453, y + 7, 62, Green);
            Button(b, "1", 522, y + 5, 48, () => Take(stock, 1));
            Button(b, "10", 575, y + 5, 52, () => Take(stock, 10));
            Button(b, "整堆", 632, y + 5, 84, () => Take(stock, stock.Item.Stack));
            bool eligible = totals.ContainsKey(stock.Key) && stock.CanShip;
            Button(b, eligible ? settings.Reserves.ContainsKey(stock.Key) ? "已设" : "留存" : "-", 728, y + 5, 96,
                () => Edit(stock.Key, stock.Label), enabled: eligible);
            y += 50;
        }
        if (filtered.Count == 0) Text(b, "没有匹配的物品。请检查搜索词或在普通箱中存入物品。", 72, 286, 720, Ink, true);
        Text(b, message == "" ? $"匹配 {filtered.Count} 堆，共 {filteredCount} 件" : message,
            36, 524, 500, Green);
    }

    private void DrawBackpack(SpriteBatch b)
    {
        Text(b, "点击背包格切换锁定。锁定只影响附近归仓和全局智能归仓。", 42, 88, 776);
        Text(b, "首行默认锁定，解锁后只参与全局归仓。当前选中格始终保留。", 42, 128, 776);
        var player = Game1.player;
        for (int i = 0; i < Math.Min(player.MaxItems, 36); i++)
        {
            int slot = i, x = 40 + 65 * (i % 12), y = 186 + 96 * (i / 12);
            bool locked = settings.IsLocked(i);
            var rect = Rect(x, y, 60, 86);
            Fill(b, rect, locked ? Green * 0.25f : Paper);
            if (i < player.Items.Count && player.Items[i] is { } item)
                item.drawInMenu(b, Rect(x + 30, y + 28, 0, 0).Location.ToVector2() - new Vector2(32),
                    scale * 0.75f, 1, 0.9f, StackDrawType.Hide);
            string state = locked ? "锁" : i == player.CurrentToolIndex ? "选中" : "";
            Text(b, $"{i + 1} {state}", x + 3, y + 52, 54, locked ? Green : Ink, true);
            buttons.Add((rect, () =>
            {
                settings.ToggleLock(slot);
                save();
            }));
        }
        Text(b, "全局归仓优先堆叠，其次找同编号物品，最后找只装该类别的箱子。", 42, 486, 776);
        Text(b, "空箱不会自动接收物品。先放一件样品即可。", 42, 524, 776, Green);
    }
}
