using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;

[assembly: AssemblyVersion(BUG_TerraGrid.Plugin.Version + ".0")]
[assembly: AssemblyFileVersion(BUG_TerraGrid.Plugin.Version + ".0")]
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Check")]

namespace BUG_TerraGrid;

/// <summary>Paint foundation over a whole rectangle with the game's foundation tool</summary>
[BepInPlugin(Guid, Name, Version)]
[BepInIncompatibility("ExcelDsp.Painter")]   // changes the same foundation tool hook; both at once would fight over it
public class Plugin : BaseUnityPlugin
{
    public const string Guid = "bug.dsp.terragrid", Name = "BUG_TerraGrid", Version = "1.0.5";
    internal static ManualLogSource? Log;
    private Harmony? _harmony;
    private ConfigEntry<bool>? _levels;
    private ConfigEntry<KeyboardShortcut>? _areaKey, _wayKey, _cancelKey, _pauseKey, _levelsKey;

    public void Awake()
    {
        Log = Logger;
        var language = Config.Bind("General", "Language", Language.English, "Language of the mod's messages: English, Chinese or Turkish");
        Lang.Current = language.Value;
        language.SettingChanged += (_, _) => Lang.Current = language.Value;
        _areaKey = Config.Bind("Keys", "AreaMode", KeyboardShortcut.Deserialize("D + LeftControl"), "Turn area mode of the foundation tool on or off (off also closes the tool)");
        _wayKey = Config.Bind("Keys", "LongWayAround", KeyboardShortcut.Deserialize("P + LeftControl"), "Between the two corners, go the short way or the long way around the planet");
        _cancelKey = Config.Bind("Keys", "Cancel", KeyboardShortcut.Deserialize("D + LeftControl + LeftShift"), "Cancel the painting in progress");
        _pauseKey = Config.Bind("Keys", "PauseResume", KeyboardShortcut.Deserialize("P + LeftControl + LeftShift"), "Pause or resume the painting in progress");
        _levelsKey = Config.Bind("Keys", "FixLockedLevels", KeyboardShortcut.Deserialize("L + LeftControl"), "Turn FixLockedLevels (section Painting) on or off");
        var blockSize = Config.Bind("Painting", "BlockSize", 12, new ConfigDescription("Areas are painted in BlockSize x BlockSize blocks, one block per frame. Larger is faster but each frame does more work (restore: at most 10)", new AcceptableValueRange<int>(1, 20)));
        var pending = Config.Bind("Painting", "ShowPendingTiles", true, "Mark tiles still to be painted (for example out of mecha range) with blue squares");
        PaintJob.BlockSize = blockSize.Value;
        blockSize.SettingChanged += (_, _) => PaintJob.BlockSize = blockSize.Value;
        PendingTiles.Enabled = pending.Value;
        pending.SettingChanged += (_, _) => { PendingTiles.Enabled = pending.Value; if (!pending.Value) PendingTiles.Clear(); };
        _levels = Config.Bind("Painting", "FixLockedLevels", false, "On planets that build by height, foundation that was once laid a level higher (for example on a hilltop) stays a step above the rest, and painting over it does not bring it down. When on, painting lowers such spots to the new foundation. Off keeps terraces built on purpose");
        LockedLevels.Enabled = _levels.Value;
        _levels.SettingChanged += (_, _) => LockedLevels.Enabled = _levels.Value;

        _harmony = new Harmony(Guid);
        _harmony.PatchAll(typeof(Plugin).Assembly);
        Logger.LogInfo($"{Name} {Version} loaded");
    }

    public void OnDestroy()
    {
        AreaTool.On = false;
        PaintJob.AbortUnload();
        PendingTiles.Dispose();
        _harmony?.UnpatchSelf();
        _harmony = null;
    }

    public void Update()
    {
        bool canUseKeys = GameMain.isRunning && !GameMain.isLoading && !GameMain.isPaused && !DSPGame.IsMenuDemo
            && !VFInput.inputing && GameMain.mainPlayer != null;
        if (canUseKeys)
        {
            // Shift combinations first, so Ctrl+Shift+D does not also count as Ctrl+D.
            if (_cancelKey!.Value.IsDown()) PaintJob.Cancel();
            else if (_areaKey!.Value.IsDown())
            {
                AreaTool.On = !AreaTool.On;
                if (!AreaTool.On) CloseTool();
                UIRealtimeTip.Popup(Text.Mode(AreaTool.On), false);
            }
            if (_pauseKey!.Value.IsDown())
            {
                if (PaintJob.Current != null) { PaintJob.Paused = !PaintJob.Paused; UIRealtimeTip.Popup(Text.Paused(PaintJob.Paused), false); }
            }
            else if (_levelsKey!.Value.IsDown())
            {
                _levels!.Value = !_levels.Value;   // saved to the config; SettingChanged updates LockedLevels
                UIRealtimeTip.Popup(Text.FixLevels(_levels.Value), false);
            }
            else if (_wayKey!.Value.IsDown() && AreaTool.On)
            {
                AreaTool.ShortWay = !AreaTool.ShortWay;
                UIRealtimeTip.Popup(Text.Way(AreaTool.ShortWay), false);
            }
        }
        PaintJob.Tick();
    }

    /// <summary>Leave the foundation tool the way Esc or a right click does</summary>
    private static void CloseTool()
    {
        Player player = GameMain.mainPlayer;
        BuildTool_Reform? tool = player?.controller?.actionBuild?.reformTool;
        if (tool is null || !tool.active) return;
        player!.SetHandItems(0, 0);
        tool._Close();
    }
}
