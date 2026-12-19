using Microsoft.Xna.Framework.Graphics;
using StardewHelper.Core;

namespace StardewHelper.UI;

internal sealed partial class StorageMenu
{
    private void Edit(string key, string name)
    {
        editing = key;
        editingName = name;
        input.numbersOnly = true;
        input.textLimit = 8;
        input.Text = settings.Reserves.TryGetValue(key, out var rule)
            ? rule.Keep.ToString() : totals.GetValueOrDefault(key).ToString();
        input.Selected = true;
    }

    private void DrawEditor(SpriteBatch b, string key)
    {
        int total = totals.GetValueOrDefault(key);
        Text(b, $"设置保留数量  /  {editingName}", 88, 82, 680, Green);
        Text(b, $"所有可用箱子内，同编号、同品质的可出货库存共 {total} 件。", 88, 145, 680);
        Text(b, "最低保留", 88, 218, 140);
        Input(b, "输入整数", 242, 216, 300);
        Button(b, "清空", 556, 216, 118, () => { input.Text = ""; input.Selected = true; });
        bool valid = int.TryParse(input.Text, out int keep) && keep >= 0 && keep <= StorageRules.MaxKeep;
        Text(b, valid ? $"按当前库存，预计放入出货箱 {StorageRules.Excess(total, keep)} 件。" : "输入 0 到 99999999 的整数。",
            88, 288, 690, valid && keep > 0 ? Green : Red);
        Text(b, settings.ShippingEnabled ? "自动出货已开启，保存后规则将在下一次 18:00 执行。" : "自动出货未开启。保存后可在「出货规则」页开启。",
            88, 340, 690);
        Button(b, "取消", 88, 445, 186, () => Switch(tab));
        Button(b, keep == 0 ? "确认全部出货规则" : "保存保留数量", 448, 445, 308, () =>
        {
            settings.Reserves[key] = new ReserveRule { Label = editingName, Keep = keep };
            save();
            Switch(Tab.Shipping);
        }, active: valid, enabled: valid);
    }

    private void DrawShipping(SpriteBatch b)
    {
        Text(b, "每天 18:00 将超出留存量的物品放入出货箱，夜间结算。", 38, 82, 536);
        Button(b, settings.ShippingEnabled ? "已开启 · 点击关闭" : "已关闭 · 点击开启", 590, 82, 238, () =>
        {
            if (!settings.ShippingEnabled) confirmShipping = true;
            else { settings.ShippingEnabled = false; save(); }
        }, settings.ShippingEnabled, settings.ShippingEnabled || settings.Reserves.Count > 0);
        Text(b, "物品 / 品质", 40, 124, 226);
        Text(b, "总库存", 274, 124, 98);
        Text(b, "保留", 392, 124, 98);
        Text(b, "超额", 508, 124, 90);
        int y = 160;
        foreach (var (key, rule) in settings.Reserves.OrderBy(pair => pair.Value.Label).Skip(page * PageSize).Take(PageSize))
        {
            int total = totals.GetValueOrDefault(key);
            Fill(b, Rect(34, y, 796, 46), Paper * 0.55f);
            Text(b, rule.Label, 42, y + 7, 222);
            Text(b, total.ToString(), 274, y + 7, 104);
            Text(b, rule.Keep.ToString(), 392, y + 7, 104, Green);
            Text(b, StorageRules.Excess(total, rule.Keep).ToString(), 508, y + 7, 100, Red);
            Button(b, "修改", 616, y + 5, 94, () => Edit(key, rule.Label));
            Button(b, "删除", 720, y + 5, 104, () =>
            {
                settings.Reserves.Remove(key);
                if (settings.Reserves.Count == 0) settings.ShippingEnabled = false;
                save();
                page = Math.Min(page, LastPage);
            });
            y += 50;
        }
        if (settings.Reserves.Count == 0) Text(b, "先在库存列表点击留存，再开启自动出货。", 60, 286, 744, Ink, true);
        Text(b, "只统计可出货的箱内物品，背包不参与。", 36, 524, 490);
    }

    private void DrawConfirmation(SpriteBatch b)
    {
        long count = settings.Reserves.Sum(pair =>
            (long)StorageRules.Excess(totals.GetValueOrDefault(pair.Key), pair.Value.Keep));
        Text(b, $"为本存档开启 {settings.Reserves.Count} 条自动出货规则？", 88, 100, 688, Green);
        Text(b, $"按当前库存，预计出货 {count} 件。每天 18:00 将重新计算。", 88, 185, 688);
        Text(b, "规则覆盖所有可用普通箱与大箱。保留量为 0 时会出货全部匹配库存。", 88, 246, 688, Red);
        Text(b, "关闭功能或删除规则不会取回已放入出货箱的物品。", 88, 307, 688);
        Button(b, "取消", 88, 432, 184, () => confirmShipping = false);
        Button(b, "确认开启自动出货", 456, 432, 298, () =>
        {
            confirmShipping = false;
            settings.ShippingEnabled = true;
            save();
        }, true);
    }
}
