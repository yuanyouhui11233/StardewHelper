using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewValley;
using StardewValley.Menus;

namespace StardewHelper.UI;

internal abstract class PanelMenu : IClickableMenu
{
    protected PanelMenu(Action<Exception> onError)
    {
        this.onError = onError;
        Center();
    }

    private readonly Action<Exception> onError;
    protected readonly TextBox input = new(null, null, Game1.smallFont, Game1.textColor)
        { Width = 480, Height = 44, textLimit = 32, limitWidth = false };
    protected readonly List<(Rectangle Bounds, Action Click)> buttons = new();
    protected float scale;
    protected const int W = 864, H = 592, PageSize = 7;

    protected void Center()
    {
        scale = Math.Min(1f, Math.Min(Game1.uiViewport.Width / (float)W, Game1.uiViewport.Height / (float)H));
        width = (int)(W * scale);
        height = (int)(H * scale);
        xPositionOnScreen = (Game1.uiViewport.Width - width) / 2;
        yPositionOnScreen = (Game1.uiViewport.Height - height) / 2;
        buttons.Clear();
    }

    public override void receiveLeftClick(int x, int y, bool playSound = true)
    {
        input.Selected = false;
        foreach (var (bounds, click) in buttons)
        {
            if (!bounds.Contains(x, y)) continue;
            buttons.Clear();
            try { click(); }
            catch (Exception error)
            {
                exitThisMenu();
                onError(error);
            }
            return;
        }
    }

    protected override void cleanupBeforeExit()
    {
        input.Selected = false;
        base.cleanupBeforeExit();
    }

    public override void gameWindowSizeChanged(Rectangle oldBounds, Rectangle newBounds) => Center();
    protected static readonly Color Ink = new(79, 44, 29);
    protected static readonly Color Green = new(24, 91, 59);
    protected static readonly Color Red = new(149, 49, 27);
    protected static readonly Color Paper = new(255, 237, 193);

    protected Rectangle Rect(int x, int y, int w, int h) => new(xPositionOnScreen + (int)(x * scale),
        yPositionOnScreen + (int)(y * scale), (int)(w * scale), (int)(h * scale));

    protected void Fill(SpriteBatch b, Rectangle rect, Color color) => b.Draw(Game1.staminaRect, rect, color);

    protected void Text(SpriteBatch b, string value, int x, int y, int max, Color? color = null, bool center = false)
    {
        var font = Game1.smallFont;
        var size = font.MeasureString(value);
        float factor = scale * Math.Min(1f, Math.Min(max / Math.Max(1f, size.X), 29f / Math.Max(1f, size.Y)));
        var pos = new Vector2(xPositionOnScreen + x * scale, yPositionOnScreen + (y + 16) * scale - size.Y * factor / 2);
        if (center) pos.X += (max * scale - size.X * factor) / 2;
        b.DrawString(font, value, pos, color ?? Ink, 0, Vector2.Zero, factor, SpriteEffects.None, 1);
    }

    protected void Button(SpriteBatch b, string label, int x, int y, int w, Action click, bool active = false, bool enabled = true)
    {
        var rect = Rect(x, y, w, 36);
        bool hover = enabled && rect.Contains(Game1.getMouseX(), Game1.getMouseY());
        Fill(b, rect, active ? Green : hover ? new Color(255, 249, 215) : enabled ? Paper : Ink * 0.07f);
        Fill(b, Rect(x, y + 34, w, 2), Ink * 0.28f);
        Text(b, label, x + 5, y + 1, w - 10, active ? Color.White : enabled ? Ink : Ink * 0.48f, true);
        if (enabled) buttons.Add((rect, click));
    }

    protected void Input(SpriteBatch b, string hint, int x, int y, int w)
    {
        var rect = Rect(x, y, w, 36);
        Fill(b, rect, new Color(255, 250, 225));
        Fill(b, Rect(x, y + 34, w, 2), input.Selected ? Green : Ink * 0.4f);
        var placeholder = input.Text.Length == 0 && !input.Selected;
        Text(b, placeholder ? hint : input.Text + (input.Selected ? "|" : ""), x + 10, y + 2, w - 20,
            placeholder ? Ink * 0.65f : Green);
        buttons.Add((rect, () => input.Selected = true));
    }

}
