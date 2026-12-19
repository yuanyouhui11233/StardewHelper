namespace StardewHelper.Core;

/// <summary>Scale only new elapsed milliseconds. A lower input means the game reset its interval.</summary>
internal sealed class GameClock
{
    private int? previous;
    private int remainder;

    public static int Normalize(int percent) => percent is 50 or 75 ? percent : 100;
    public static int Next(int percent) => percent switch { 100 => 75, 75 => 50, _ => 100 };

    public void Reset()
    {
        previous = null;
        remainder = 0;
    }

    public int Scale(int current, int percent)
    {
        if (previous is not int last || current < last || Normalize(percent) == 100)
        {
            Reset();
            previous = current;
            return current;
        }

        int scaled = (current - last) * percent + remainder;
        remainder = scaled % 100;
        int result = last + scaled / 100;
        previous = result;
        return result;
    }
}
