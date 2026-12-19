using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using StardewModdingAPI;
using StardewValley;
using StardewHelper.Core;

namespace StardewHelper.UI;

internal sealed class SettingsMenu : PanelMenu
{
    private record Row(string Category, string Name, string Hint, string Keywords, Func<string> Value,
        Action<int> Change, bool Numeric = false, Func<bool>? Active = null);

    private record Binding(string Label, Func<SButton> Read, Action<SButton> Write);

    private readonly string[] categories = { "全部", "农场", "种植", "动物", "工具", "钓鱼", "仓储", "时间", "快捷键" };
    private readonly List<Row> rows = new();
    private readonly List<Binding> bindings = new();
    private readonly ModConfig config;
    private readonly bool paused;
    private readonly Action save;
    private readonly Action openStorage;
    private Binding? capture;
    private string category = "全部", query = "", status = "";
    private int page;
    private const int PerPage = 6;
    private List<Row> visible = new();
    private int LastPage => Math.Max(0, (visible.Count - 1) / PerPage);

    public SettingsMenu(ModConfig config, bool paused, Action openStorage, Action<Exception> onError, Action save)
        : base(onError)
    {
        this.config = config;
        this.paused = paused;
        this.save = save;
        this.openStorage = openStorage;
        RegisterFarm();
        RegisterAutomation();
        RegisterOther();
        Filter();
    }

    private void Toggle(string group, string label, string hint, string keywords, Func<bool> read, Action<bool> write)
        => rows.Add(new(group, label, hint, keywords, () => read() ? "已开启" : "已关闭",
            _ => { write(!read()); Save(); }, Active: read));

    private void Radius(string group, string label, string keywords, int max, Func<int> read, Action<int> write)
        => rows.Add(new(group, label, $"作用距离 1 至 {max} 格", keywords, () => $"{read()} 格",
            step => { write(PanelRules.Radius(read() + step, max)); Save(); }, true));

    private void RegisterFarm()
    {
        var c = config;
        Toggle("农场", "自动收获", "农场与温室的手摘作物", "harvest shouhuo", () => c.Harvest, v => c.Harvest = v);
        Radius("农场", "收获半径", "harvest shouhuo", 3, () => c.HarvestRadius, v => c.HarvestRadius = v);
        Toggle("动物", "附近抚摸", "19:00 前抚摸附近牲畜", "pet fumo 动物", () => c.PetAnimals, v => c.PetAnimals = v);
        Radius("动物", "抚摸半径", "pet fumo 动物", 6, () => c.PetRadius, v => c.PetRadius = v);
        Toggle("农场", "自动加工", "收取酒桶、罐头瓶成品", "machine jiagong", () => c.Machines, v => c.Machines = v);
        Toggle("农场", "加工时自动投料", "随加工生效，消耗手持普通果蔬", "machine load touliao", () => c.AutoLoad, v => c.AutoLoad = v);
        Radius("农场", "加工半径", "machine jiagong", 3, () => c.MachineRadius, v => c.MachineRadius = v);
    }

    private void RegisterAutomation()
    {
        var c = config;
        Toggle("农场", "自动浇水", "用背包水壶，每格用水 1 份", "water jiaoshui", () => c.AutoWater, v => c.AutoWater = v);
        Toggle("农场", "全农场浇水", "关闭后只浇身边 3x3 范围", "water jiaoshui", () => c.WholeFarm, v => c.WholeFarm = v);
        Toggle("农场", "浇水消耗体力", "按耕种等级扣除，保留 10 点", "energy stamina", () => c.WaterStamina, v => c.WaterStamina = v);
        Toggle("农场", "雨天跳过室外", "温室仍正常浇水", "rain", () => c.SkipRain, v => c.SkipRain = v);
        Toggle("种植", "原作物补种", "收获后仅补同种，保留再生作物", "plant buzhong", () => c.Replant, v => c.Replant = v);
        Toggle("种植", "换季检查", "按基础生长天数，来不及成熟就跳过", "season", () => c.CheckSeason, v => c.CheckSeason = v);
        Toggle("种植", "自动施肥", "补种或靠近新苗时施肥，不覆盖旧肥", "fertilizer shifei", () => c.Fertilize, v => c.Fertilize = v);
        rows.Add(new("种植", "使用肥料", "点击切换，缺货时不使用替代品", "fertilizer shifei",
            () =>
            {
                int index = FarmRules.FertilizerIndex(c.FertilizerId);
                return index >= 0 ? FarmRules.Fertilizers[index].Label : "未选择";
            },
            _ =>
            {
                int next = (FarmRules.FertilizerIndex(c.FertilizerId) + 1) % FarmRules.Fertilizers.Length;
                c.FertilizerId = FarmRules.Fertilizers[next].Id;
                Save();
            }));
        Toggle("种植", "允许从仓库取料", "优先背包，不足时从箱子取种子和肥料", "storage cangku", () => c.UseStorage, v => c.UseStorage = v);
        Toggle("种植", "收获物自动归仓", "只存自动收获新增量，遵守背包锁定", "stash guicang", () => c.StoreHarvest, v => c.StoreHarvest = v);
        Toggle("动物", "全场抚摸", "优先于附近抚摸，19:00 前每天一次", "pet fumo", () => c.PetAll, v => c.PetAll = v);
        Toggle("动物", "自动收集畜产品", "捡蛋，带桶挤奶，带剪刀剪毛，消耗体力", "milk egg wool", () => c.CollectProducts, v => c.CollectProducts = v);
        Toggle("动物", "自动补充干草", "每天用筒仓干草填充有牲畜的食槽", "hay feed", () => c.FeedAnimals, v => c.FeedAnimals = v);
        Toggle("工具", "自动切换工具", "手持工具或空手，对目标按使用工具键", "tool gongju", () => c.SwitchTools, v => c.SwitchTools = v);
        Toggle("工具", "自动开关栅栏门", "靠近开门，走远后关闭助手打开的门", "gate men", () => c.AutoGate, v => c.AutoGate = v);
        Toggle("工具", "靠近水源灌满水壶", "只在游戏允许取水的位置补水", "water refill", () => c.Refill, v => c.Refill = v);
        Toggle("工具", "清理附近杂物", "主农场 3x3 内的杂草、树枝和普通石块", "clean debris", () => c.ClearDebris, v => c.ClearDebris = v);
    }

    private void RegisterOther()
    {
        var c = config;
        Toggle("钓鱼", "钓鱼辅助总开关", "需要手动抛竿", "fish diaoyu", () => c.Fishing, v => c.Fishing = v);
        Toggle("钓鱼", "咬钩自动提竿", "随钓鱼辅助生效", "fish hook diaoyu", () => c.AutoHook, v => c.AutoHook = v);
        Toggle("钓鱼", "绿条跟随鱼", "随钓鱼辅助生效", "fish bar diaoyu", () => c.FollowFish, v => c.FollowFish = v);
        rows.Add(new("仓储", "全局仓库", "搜索、取物、锁定背包和出货规则", "stock storage cangku 归仓 跨箱 制作 留存",
            () => paused ? "已暂停" : "打开", _ => { if (!paused) openStorage(); }));
        Radius("仓储", "附近归仓半径", "stash guicang", 5, () => c.StashRadius, v => c.StashRadius = v);
        rows.Add(new("时间", "时钟流速", "点击切换 100%、75%、50%", "clock time shijian",
            () => $"{c.ClockPercent}%", _ => { c.ClockPercent = GameClock.Next(c.ClockPercent); Save(); }));
        Bind("控制面板", () => c.MenuKey, v => c.MenuKey = v);
        Bind("全局仓库", () => c.StorageKey, v => c.StorageKey = v);
        Bind("附近归仓", () => c.StashKey, v => c.StashKey = v);
        Bind("暂停 / 恢复", () => c.PauseKey, v => c.PauseKey = v);
        rows.Add(new("快捷键", "恢复默认按键", "面板 K、仓库 V、归仓 J、暂停 P", "reset key", () => "重置",
            _ => { (c.MenuKey, c.StorageKey, c.StashKey, c.PauseKey) = (SButton.K, SButton.V, SButton.J, SButton.P); Save(); }));
    }

    private void Bind(string name, Func<SButton> read, Action<SButton> write)
    {
        var binding = new Binding(name, read, write);
        bindings.Add(binding);
        rows.Add(new("快捷键", name, "点击按键后录入新键", "key bind kuaijiejian",
            () => read().ToString(), _ => { capture = binding; status = ""; }));
    }

    private void Save()
    {
        save();
        status = "设置已保存";
    }

    private void Filter()
    {
        visible = rows.Where(r => query.Length == 0
            ? category == "全部" || category == r.Category
            : PanelRules.Matches(query, r.Category, r.Name + " " + r.Hint, r.Keywords)).ToList();
        page = 0;
        status = "";
        buttons.Clear();
    }

    private void Select(string group)
    {
        category = group;
        input.Text = query = "";
        Filter();
    }

    public override void update(GameTime time)
    {
        base.update(time);
        if (query != input.Text.Trim())
        {
            query = input.Text.Trim();
            Filter();
        }
    }

    public override void receiveKeyPress(Keys key)
    {
        if (capture is { } binding)
        {
            if (key == Keys.Escape) { capture = null; status = ""; return; }
            if (key is not (>= Keys.A and <= Keys.Z or >= Keys.F1 and <= Keys.F12))
            {
                status = "请选择字母或 F1 至 F12";
                return;
            }
            var candidate = key.ToSButton();
            if (!PanelRules.CanBind(binding.Read(), candidate, bindings.Select(k => k.Read())))
            {
                status = $"{candidate} 已分配给其他功能，请换一个键";
                return;
            }
            binding.Write(candidate);
            capture = null;
            Save();
            buttons.Clear();
            return;
        }
        if (input.Selected)
        {
            if (key is Keys.Enter or Keys.Escape) input.Selected = false;
            return;
        }
        if (key == Keys.Escape) exitThisMenu();
        else base.receiveKeyPress(key);
    }

    public override void receiveScrollWheelAction(int direction)
    {
        if (capture != null) return;
        page = Math.Clamp(page - Math.Sign(direction), 0, LastPage);
        buttons.Clear();
    }

    public override void draw(SpriteBatch b)
    {
        buttons.Clear();
        Fill(b, new Rectangle(0, 0, Game1.uiViewport.Width, Game1.uiViewport.Height), Color.Black * 0.55f);
        drawTextureBox(b, xPositionOnScreen, yPositionOnScreen, width, height, Color.White);
        if (capture != null)
        {
            Text(b, $"为 {capture.Label} 设置快捷键", 86, 118, 692, Green, true);
            Text(b, "按 A 至 Z 或 F1 至 F12。请避开游戏和其他 Mod 已用的键。", 68, 201, 728, Ink, true);
            Text(b, status, 70, 286, 724, Red, true);
            Button(b, "取消  Esc", 332, 380, 200, () => { capture = null; status = ""; });
            drawMouse(b);
            return;
        }
        Text(b, paused ? "养老助手 · 已暂停" : "星露谷养老助手", 34, 34, 164, paused ? Red : Green, true);
        Input(b, "搜索功能或关键词，如归仓或 fish", 216, 30, 414);
        Button(b, "清空", 640, 30, 78, () => Select(category));
        Button(b, "关闭  Esc", 728, 30, 102, () => exitThisMenu());
        int top = 81;
        foreach (string group in categories)
        {
            Button(b, group, 34, top, 164, () => Select(group), group == category && query.Length == 0);
            top += 41;
        }
        Button(b, $"仓库  {config.StorageKey}", 34, 456, 164, openStorage, enabled: !paused);
        int y = 90;
        foreach (var row in visible.Skip(page * PerPage).Take(PerPage))
        {
            Fill(b, Rect(216, y, 614, 64), Paper * 0.55f);
            Text(b, row.Name, 228, y + 2, 285);
            Text(b, row.Hint, 228, y + 31, 369, Ink * 0.8f);
            Text(b, row.Category, 516, y + 2, 84, Green);
            if (row.Numeric)
            {
                Button(b, "-", 618, y + 14, 50, () => row.Change(-1));
                Text(b, row.Value(), 671, y + 16, 90, Green, true);
                Button(b, "+", 766, y + 14, 50, () => row.Change(1));
            }
            else Button(b, row.Value(), 658, y + 14, 158, () => row.Change(1), row.Active?.Invoke() == true);
            y += 70;
        }
        if (visible.Count == 0) Text(b, "没有匹配项，试试其他关键词", 220, 250, 598, Ink, true);
        Text(b, status.Length > 0 ? status : $"{config.StashKey} 附近归仓    {config.PauseKey} 暂停 / 恢复", 36, 524, 474, Green);
        Button(b, "上一页", 546, 522, 92, () => page--, enabled: page > 0);
        Text(b, $"{page + 1} / {LastPage + 1}", 640, 524, 96, Ink, true);
        Button(b, "下一页", 738, 522, 92, () => page++, enabled: page < LastPage);
        drawMouse(b);
    }
}
