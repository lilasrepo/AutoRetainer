using ECommons.Configuration;
using ECommons.Reflection;

namespace AutoRetainer.UI.NeoUI.AdvancedEntries;
public class ExpertTab : NeoUIEntry
{
    public override string Path => TcLoc.T("Advanced/Expert Settings");

    public override NuiBuilder Builder { get; init; } = new NuiBuilder()
        .Section(TcLoc.T("Behavior"))
        .EnumComboFullWidth(null, TcLoc.T("Action on accessing retainer bell if no ventures available:"), () => ref C.OpenBellBehaviorNoVentures)
        .EnumComboFullWidth(null, TcLoc.T("Action on accessing retainer bell if any ventures available:"), () => ref C.OpenBellBehaviorWithVentures)
        .EnumComboFullWidth(null, TcLoc.T("Task completion behavior after accessing bell:"), () => ref C.TaskCompletedBehaviorAccess)
        .EnumComboFullWidth(null, TcLoc.T("Task completion behavior after manual enabling:"), () => ref C.TaskCompletedBehaviorManual)
        .EnumComboFullWidth(null, TcLoc.T("Task completion behavior during plugin operation:"), () => ref C.TaskCompletedBehaviorAuto)
        .TextWrapped(ImGuiColors.DalamudGrey, TcLoc.T("\"Close retainer list and disable plugin\" option for 3 previous settings is enforced during MultiMode operation."))
        .Checkbox(TcLoc.T("Stay in retainer menu if there are retainers to finish ventures within 5 minutes or less"), () => ref C.Stay5, TcLoc.T("This option is enforced during MultiMode operation."))
        .Checkbox(TcLoc.T($"Auto-disable plugin when closing retainer list"), () => ref C.AutoDisable, TcLoc.T("Only applies when you exit menu by yourself. Otherwise, settings above apply."))
        .Checkbox(TcLoc.T($"Do not show plugin status icons"), () => ref C.HideOverlayIcons)
        .Checkbox(TcLoc.T($"Display multi mode type selector"), () => ref C.DisplayMMType)
        .Checkbox(TcLoc.T($"Display deployables checkbox in workshop"), () => ref C.ShowDeployables)
        .Checkbox(TcLoc.T("Enable bailout module"), () => ref C.EnableBailout)
        .InputInt(150f, TcLoc.T("Timeout before AutoRetainer will attempt to unstuck, seconds"), () => ref C.BailoutTimeout)

        .Section(TcLoc.T("Settings"))
        .Checkbox(TcLoc.T("Allow operating on retainers without a job"), () => ref C.AllowUnemployed)
        .Widget(TcLoc.T("Skip Inn Login Cutscene"), text =>
        {
            ImGui.SetNextItemWidth(200);
            if(ImGuiEx.EnumCombo(text, ref C.CutsceneSkipMode))
            {
                S.InnCutsceneSkip.RefreshAccordingToConfig();
            }
            ImGuiEx.HelpMarker(TcLoc.T("Cutscene skip is detectable server-side and increases chance of ban"), EColor.RedBright, FontAwesomeIcon.ExclamationTriangle.ToIconString());
        })
        .Checkbox(TcLoc.T($"Disable sorting and collapsing/expanding"), () => ref C.NoCurrentCharaOnTop)
        .Checkbox(TcLoc.T($"Show MultiMode checkbox on plugin UI bar"), () => ref C.MultiModeUIBar)
        .SliderIntAsFloat(100f, TcLoc.T("Retainer menu delay, seconds"), () => ref C.RetainerMenuDelay.ValidateRange(0, 2000), 0, 2000)
        .Checkbox(TcLoc.T($"Allow venture timer to display negative values"), () => ref C.TimerAllowNegative)
        .Checkbox(TcLoc.T($"Do not error check venture planner"), () => ref C.NoErrorCheckPlanner2)
        .Checkbox(TcLoc.T("Enable Manual relogs character postprocess"), () => ref C.AllowManualPostprocess, TcLoc.T("Allow manual command invocation while AutoRetainer locked in postprocess. "))
        .Widget(TcLoc.T("Market Cooldown Overlay"), (x) =>
        {
            if(ImGui.Checkbox(x, ref C.MarketCooldownOverlay))
            {
                if(C.MarketCooldownOverlay)
                {
                    P.Memory.OnReceiveMarketPricePacketHook?.Enable();
                }
                else
                {
                    P.Memory.OnReceiveMarketPricePacketHook?.Disable();
                }
            }
        })

        .Section(TcLoc.T("Integrations"))
        .Checkbox(TcLoc.T($"Artisan integration"), () => ref C.ArtisanIntegration, TcLoc.T("Automatically enables AutoRetainer while Artisan is Pauses Artisan operation when ventures are ready to be collected and a retainer bell is within range. Once ventures have been dealt with Artisan will be enabled and resume whatever it was doing."))

        .Section(TcLoc.T("Server Time"))
        .Checkbox(TcLoc.T("Use server time instead of PC time"), () => ref C.UseServerTime)

        .Section(TcLoc.T("Utility"))
        .Widget(TcLoc.T("Cleanup ghost retainers"), (x) =>
        {
            if(ImGui.Button(x))
            {
                var i = 0;
                foreach(var d in C.OfflineData)
                {
                    i += d.RetainerData.RemoveAll(x => x.Name == "");
                }
                DuoLog.Information($"Cleaned {i} entries");
            }
        })

        .Section(TcLoc.T("Import/Export"))
        .Widget(() =>
        {
            if(ImGui.Button(TcLoc.L("Export without character data")))
            {
                var clone = C.JSONClone();
                clone.OfflineData = null;
                clone.AdditionalData = null;
                clone.FCData = null;
                clone.SelectedRetainers = null;
                clone.Blacklist = null;
                clone.AutoLogin = "";
                Copy(EzConfig.DefaultSerializationFactory.Serialize(clone, false));
            }
            if(ImGui.Button(TcLoc.L("Import and merge with character data")))
            {
                try
                {
                    var c = EzConfig.DefaultSerializationFactory.Deserialize<Config>(Paste());
                    c.OfflineData = C.OfflineData;
                    c.AdditionalData = C.AdditionalData;
                    c.FCData = C.FCData;
                    c.SelectedRetainers = C.SelectedRetainers;
                    c.Blacklist = C.Blacklist;
                    c.AutoLogin = C.AutoLogin;
                    if(c.GetType().GetFieldPropertyUnions().Any(x => x.GetValue(c) == null)) throw new NullReferenceException();
                    EzConfig.SaveConfiguration(C, $"Backup_{DateTimeOffset.Now.ToUnixTimeMilliseconds()}.json");
                    P.SetConfig(c);
                }
                catch(Exception e)
                {
                    e.LogDuo();
                }
            }
        });
}
