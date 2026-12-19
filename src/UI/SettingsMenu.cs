using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Menus;
using StardewHelper.Core;

namespace StardewHelper.UI;

internal sealed class SettingsMenu : IClickableMenu
{
    private readonly ModConfig config;
    private readonly bool paused;
    private readonly Action save;
    private readonly (string Label, Func<string> Value, Action Change)[] rows;

    public SettingsMenu(ModConfig config, bool paused, Action save)
    {
        this.config = config;
        this.paused = paused;
        this.save = save;
        rows = new (string, Func<string>, Action)[]
        {
            ("钓鱼 · 提竿和跟条", () => State(config.Fishing), () => config.Fishing ^= true),
            ("收获 · 附近手摘作物", () => State(config.Harvest), () => config.Harvest ^= true),
            ("抚摸 · 附近牲畜", () => State(config.PetAnimals), () => config.PetAnimals ^= true),
            ("加工 · 收成品，投手持普通果蔬", () => State(config.Machines), () => config.Machines ^= true),
            ("时间流速", () => $"{config.ClockPercent}%", () => config.ClockPercent = GameClock.Next(config.ClockPercent))
        };
        width = 592;
        height = 180 + rows.Length * 48;
        Center();
    }

    private static string State(bool enabled) => enabled ? "开" : "关";

    private void Center()
    {
        xPositionOnScreen = (Game1.uiViewport.Width - width) / 2;
        yPositionOnScreen = (Game1.uiViewport.Height - height) / 2;
    }

    public override void gameWindowSizeChanged(Rectangle oldBounds, Rectangle newBounds) => Center();

    private Rectangle Row(int i) => new(xPositionOnScreen + 32, yPositionOnScreen + 76 + 48 * i, width - 64, 44);

    public override void receiveLeftClick(int x, int y, bool playSound = true)
    {
        for (int i = 0; i < rows.Length; i++)
        {
            if (!Row(i).Contains(x, y))
                continue;
            rows[i].Change();
            save();
            Game1.playSound("smallSelect");
            return;
        }
        if (Row(rows.Length + 1).Contains(x, y))
            exitThisMenu();
    }

    public override void draw(SpriteBatch b)
    {
        b.Draw(Game1.fadeToBlackRect, new Rectangle(0, 0, Game1.uiViewport.Width, Game1.uiViewport.Height), Color.Black * 0.5f);
        drawTextureBox(b, xPositionOnScreen, yPositionOnScreen, width, height, Color.White);
        void Label(string text, int x, int y, Color color, float maxWidth)
        {
            var font = Game1.smallFont;
            float scale = Math.Min(1f, maxWidth / Math.Max(1f, font.MeasureString(text).X));
            b.DrawString(font, text, new Vector2(x, y), color, 0, Vector2.Zero, scale, SpriteEffects.None, 1);
        }
        Label(paused ? "星露谷养老助手 · 已暂停" : "星露谷养老助手", xPositionOnScreen + 42,
            yPositionOnScreen + 30, Game1.textColor, width - 84);
        for (int i = 0; i < rows.Length; i++)
        {
            var r = Row(i);
            bool hover = r.Contains(Game1.getMouseX(), Game1.getMouseY());
            b.Draw(Game1.staminaRect, r, Color.SaddleBrown * (hover ? 0.22f : 0.08f));
            Label(rows[i].Label, r.X + 10, r.Y + 8, Game1.textColor, r.Width - 115);
            string value = rows[i].Value();
            Label(value, r.Right - 80, r.Y + 8, value == "关" ? Game1.textColor : Color.DarkGreen, 74);
        }

        var footer = Row(rows.Length);
        Label($"{config.StashKey} 归仓（保留首行）    {config.PauseKey} 暂停 / 恢复", footer.X + 10,
            footer.Y + 5, Game1.textColor, footer.Width - 20);
        Label("关闭  [Esc]", footer.X + 10, footer.Y + 48, Color.DarkGreen, footer.Width - 20);
        drawMouse(b);
    }
}
