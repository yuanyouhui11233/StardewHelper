using StardewValley;
using StardewValley.Menus;
using StardewValley.Tools;

namespace StardewHelper.Features;

internal static class FishingAssist
{
    public static void Update(Farmer player, FishingRod rod, bool hook, bool follow)
    {
        if (Game1.activeClickableMenu is BobberBar bar)
        {
            if (!follow || bar.fadeIn || bar.fadeOut)
                return;

            // Follow the fish without forcing the catch result or changing treasure flags.
            float center = bar.bobberPosition - bar.bobberBarHeight / 2f;
            bar.bobberBarPos = Math.Clamp(center, 0, Math.Max(0, BobberBar.bobberBarTrackHeight - bar.bobberBarHeight));
            bar.bobberBarSpeed = 0;
        }
        else if (hook && Game1.activeClickableMenu is null && rod.isFishing && rod.isNibbling
                 && !rod.hit && !rod.isReeling && !rod.pullingOutOfWater && !rod.fishCaught)
        {
            rod.DoFunction(player.currentLocation, (int)rod.bobber.X, (int)rod.bobber.Y, 1, player);
        }
    }
}
