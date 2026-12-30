namespace BUG_TerraGrid;

/// <summary>Messages; the game's own strings are used where it has them</summary>
internal static class Text
{
    public static string LackOfItem => "物品不足".Translate();
    public static string NotEnoughSoilPile => "沙土不足".Translate();
    public static string OutOfRange => Lang.T("Out of range — painting continues when you get close to the blue squares.");

    public static string SelectStart => Lang.T("Click the first corner");
    public static string PitInSelection => Lang.T("A Dark Fog base pit is in the selection; remove it with the normal foundation brush first.");
    public static string SelectFoundation => Lang.T("Pick a foundation first.");
    public static string Cancelled => Lang.T("Area painting cancelled.");
    public static string LeftPlanet => Lang.T("Area painting stopped: you left the planet.");
    public static string Failed => Lang.T("Area painting stopped; see the BepInEx log.");
    public static string LongPath => Lang.T("long way around");

    public static string Mode(bool on) => Lang.T(on ? "Area painting on" : "Area painting off");
    public static string Way(bool shortest) => Lang.T(shortest ? "Short way between corners" : "Long way around the planet");
    public static string FixLevelsShort => Lang.T("fixing locked levels");
    public static string FixLevels(bool on) => Lang.T(on ? "Locked terrain levels are lowered to the foundation" : "Locked terrain levels are left as they are");
    public static string Paused(bool paused) => Lang.T(paused ? "Area painting paused" : "Area painting resumed");
    public static string Selected(int columns, int rows, int count) => Lang.F("Selected: {0} × {1} ({2} tiles)", columns, rows, count);
    public static string Painting(int done, int total, bool paused) => Lang.F("Painting: {0}/{1} ({2}%)", done, total, total > 0 ? done * 100 / total : 0) + (paused ? " " + Lang.T("(paused)") : "");
    public static string Complete(int tiles) => Lang.F("Area painting done: {0} tiles.", tiles);
    public static string LackOfItems(int need, int have) => Lang.F("Not enough foundation — need {0}, have {1}.", need, have);
    public static string NotEnoughSoil(long need, long have) => Lang.F("Not enough soil pile — need ≈{0}, have {1}.", need, have);
}
