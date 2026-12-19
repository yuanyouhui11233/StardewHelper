using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Tools;
using StardewHelper.Core;
using StardewHelper.Features;
using StardewHelper.UI;

namespace StardewHelper;

public sealed class ModEntry : Mod
{
    private ModConfig config = new();
    private readonly GameClock clock = new();
    private bool paused;

    public override void Entry(IModHelper helper)
    {
        config = helper.ReadConfig<ModConfig>();
        config.ClockPercent = GameClock.Normalize(config.ClockPercent);
        helper.Events.Input.ButtonPressed += OnButton;
        helper.Events.GameLoop.UpdateTicked += OnTick;
        helper.Events.GameLoop.ReturnedToTitle += (_, _) =>
        {
            paused = false;
            clock.Reset();
        };
        helper.Events.GameLoop.DayStarted += (_, _) => clock.Reset();
    }

    private static bool CanRun => Context.IsWorldReady && !Context.IsMultiplayer
        && !Context.IsSplitScreen && !Game1.eventUp && !Game1.isFestival()
        && !Game1.IsFading() && Game1.game1.IsActive;

    private static bool Idle => Context.IsPlayerFree && !Game1.player.UsingTool
        && !Game1.player.isEating && Game1.player.CanMove;

    private void OnButton(object? sender, ButtonPressedEventArgs e)
    {
        if (!CanRun || Helper.Input.IsSuppressed(e.Button))
            return;

        if (e.Button == config.PauseKey && (Game1.activeClickableMenu is null or StardewValley.Menus.BobberBar))
        {
            Helper.Input.Suppress(e.Button);
            paused = !paused;
            clock.Reset();
            Game1.showGlobalMessage(paused ? "养老助手已暂停" : "养老助手已恢复");
        }
        else if (e.Button == config.MenuKey && Idle)
        {
            Helper.Input.Suppress(e.Button);
            Game1.activeClickableMenu = new SettingsMenu(config, paused, () =>
            {
                clock.Reset();
                Helper.WriteConfig(config);
            });
        }
        else if (e.Button == config.StashKey && !paused && Idle)
        {
            Helper.Input.Suppress(e.Button);
            try { Game1.showGlobalMessage($"已归仓 {Stash.Run(Game1.player)} 件物品"); }
            catch (Exception error) { PauseOnError(error); }
        }
    }

    private void OnTick(object? sender, UpdateTickedEventArgs e)
    {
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
            FishingAssist.Update(player, rod);

        if (!e.IsMultipleOf(15) || !Idle)
            return;

        if (config.PetAnimals)
            PetAssist.TryOne(player);
        if (config.Machines && Idle)
            MachineAssist.TryOne(player);
        if (config.Harvest && Idle)
            HarvestAssist.TryOne(player);
    }

    private void PauseOnError(Exception error)
    {
        paused = true;
        clock.Reset();
        Monitor.Log($"养老助手异常，已暂停。请检查 SMAPI 日志。\n{error}", LogLevel.Error);
        Game1.showGlobalMessage("养老助手异常，已暂停");
    }
}
