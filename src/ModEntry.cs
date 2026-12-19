using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Tools;
using StardewHelper.Core;
using StardewHelper.Features;
using StardewHelper.UI;
using StardewHelper.Storage;
using StardewHelper.Farming;

namespace StardewHelper;

public sealed class ModEntry : Mod
{
    private ModConfig config = new();
    private readonly GameClock clock = new();
    private readonly FarmRoutine farm = new();
    private readonly HarvestAssist harvest = new();
    private uint tick;
    private bool paused;
    private StorageSettings storage = new();
    private const string StorageKey = "storage-v1";

    public override void Entry(IModHelper helper)
    {
        config = helper.ReadConfig<ModConfig>();
        config.ClockPercent = GameClock.Normalize(config.ClockPercent);
        config.HarvestRadius = PanelRules.Radius(config.HarvestRadius, 3);
        config.MachineRadius = PanelRules.Radius(config.MachineRadius, 3);
        config.PetRadius = PanelRules.Radius(config.PetRadius, 6);
        config.StashRadius = PanelRules.Radius(config.StashRadius, 5);
        helper.Events.GameLoop.SaveLoaded += (_, _) =>
        {
            storage = Context.IsMainPlayer
                ? helper.Data.ReadSaveData<StorageSettings>(StorageKey) ?? new()
                : new();
        };
        helper.Events.GameLoop.TimeChanged += OnTimeChanged;
        helper.Events.Input.ButtonPressed += OnButton;
        helper.Events.GameLoop.UpdateTicked += OnTick;
        helper.Events.GameLoop.ReturnedToTitle += (_, _) =>
        {
            paused = false;
            storage = new();
            ResetDay();
        };
        helper.Events.GameLoop.DayStarted += (_, _) => ResetDay();
    }

    private void ResetDay()
    {
        clock.Reset();
        farm.Reset();
        harvest.Reset();
    }

    private static bool CanRun => Context.IsWorldReady && !Context.IsMultiplayer
        && !Context.IsSplitScreen && !Game1.eventUp && !Game1.isFestival()
        && !Game1.IsFading() && Game1.game1.IsActive;

    private static bool Idle => Context.IsPlayerFree && !Game1.player.UsingTool
        && !Game1.player.isEating && Game1.player.CanMove;

    private void OnTimeChanged(object? sender, TimeChangedEventArgs e)
    {
        if (!StorageRules.ShouldShip(storage, paused, e.OldTime, e.NewTime)
            || !Context.IsMainPlayer || !CanRun) return;
        try
        {
            int count = Shipping.SendSurplus(storage);
            if (count > 0)
            {
                Game1.showGlobalMessage($"仓库已将 {count} 件超额库存放入出货箱");
                Monitor.Log($"已将 {count} 件超额库存放入出货箱。", LogLevel.Info);
            }
        }
        catch (Exception error) { PauseOnError(error); }
    }

    private void OnButton(object? sender, ButtonPressedEventArgs e)
    {
        if (!CanRun || Helper.Input.IsSuppressed(e.Button))
            return;

        if (e.Button == config.PauseKey && (Game1.activeClickableMenu is null or StardewValley.Menus.BobberBar))
        {
            Helper.Input.Suppress(e.Button);
            paused = !paused;
            harvest.Reset();
            clock.Reset();
            Game1.showGlobalMessage(paused ? "养老助手已暂停" : "养老助手已恢复");
        }
        else if (e.Button == config.MenuKey && Idle)
        {
            Helper.Input.Suppress(e.Button);
            Game1.activeClickableMenu = new SettingsMenu(config, paused, OpenStorage, PauseOnError, () =>
            {
                clock.Reset();
                farm.Refresh();
                harvest.Reset();
                Helper.WriteConfig(config);
            });
        }
        else if (e.Button == config.StorageKey && Context.IsMainPlayer && Idle)
        {
            Helper.Input.Suppress(e.Button);
            try { OpenStorage(); }
            catch (Exception error) { PauseOnError(error); }
        }
        else if (e.Button == config.StashKey && !paused && Idle)
        {
            Helper.Input.Suppress(e.Button);
            try { Game1.showGlobalMessage($"已归仓 {Stash.Run(Game1.player, storage, config.StashRadius)} 件物品"); }
            catch (Exception error) { PauseOnError(error); }
        }
        else if (!paused && Idle && (config.SwitchTools || config.Replant))
        {
            try
            {
                bool hand = e.Button.IsActionButton();
                if (!hand && !e.Button.IsUseToolButton()) return;
                if (!hand && config.SwitchTools) ToolAssist.Select(Game1.player, e.Cursor.GrabTile);
                if (config.Replant) harvest.Watch(Game1.player, e.Cursor.GrabTile, hand, tick);
            }
            catch (Exception error) { PauseOnError(error); }
        }
    }

    private void OpenStorage()
    {
        if (paused)
        {
            Game1.showGlobalMessage($"助手已暂停，按 {config.PauseKey} 恢复");
            return;
        }
        Game1.activeClickableMenu = new StorageMenu(storage,
            () => Helper.Data.WriteSaveData(StorageKey, storage), PauseOnError);
    }

    private void OnTick(object? sender, UpdateTickedEventArgs e)
    {
        tick = e.Ticks;
        if (paused || !CanRun)
        {
            clock.Reset();
            return;
        }
        try { Update(e); }
        catch (Exception error) { PauseOnError(error); }
    }

    private void Update(UpdateTickedEventArgs e)
    {
        if (config.ClockPercent != 100 && Game1.shouldTimePass())
            Game1.gameTimeInterval = clock.Scale(Game1.gameTimeInterval, config.ClockPercent);
        else
            clock.Reset();

        var player = Game1.player;
        if (config.Fishing && player.CurrentTool is FishingRod rod)
            FishingAssist.Update(player, rod, config.AutoHook, config.FollowFish);

        if (e.IsMultipleOf(5) && Idle)
        {
            harvest.AfterInput(player, config, tick);
            farm.Tick(player, config, tick);
        }

        if (!e.IsMultipleOf(15) || !Idle || player.isRidingHorse())
            return;

        if (config.PetAnimals && !config.PetAll)
            PetAssist.TryOne(player, config.PetRadius);
        if (config.Machines && Idle)
            MachineAssist.TryOne(player, config.MachineRadius, config.AutoLoad);
        if (config.Harvest && Idle)
            HarvestAssist.TryOne(player, config, storage);
    }

    private void PauseOnError(Exception error)
    {
        paused = true;
        clock.Reset();
        Monitor.Log($"养老助手异常，已暂停。请检查 SMAPI 日志。\n{error}", LogLevel.Error);
        Game1.showGlobalMessage("养老助手异常，已暂停");
    }
}
