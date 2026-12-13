using ECommons.Throttlers;

namespace AutoRetainer.UI.NeoUI.MultiModeEntries;
public class MultiModeDeployables : NeoUIEntry
{
    public override string Path => TcLoc.T("Multi Mode/Deployables");

    public override NuiBuilder Builder { get; init; } = new NuiBuilder()
        .Section(TcLoc.T("Multi Mode - Deployables"))
        .Checkbox(TcLoc.T("Wait For Voyage Completion"), () => ref C.MultiModeWorkshopConfiguration.MultiWaitForAll, """When enabled, AutoRetainer will wait for all deployables to return before logging into the character. If you're already logged in for another reason, it will still resend completed submarines—unless the global setting "Wait even when already logged in" is also turned on.""")
        .Indent()
        .Checkbox(TcLoc.T("Wait even when already logged in"), () => ref C.MultiModeWorkshopConfiguration.WaitForAllLoggedIn, """Changes the behavior of "Wait for Voyage Completion" (both global and per-character) so that AutoRetainer no longer resends individual submarines while already logged in. Instead, it will wait until all submarines have returned before taking action.""")
        .InputInt(120f, TcLoc.T("Maximum Wait, minutes"), () => ref C.MultiModeWorkshopConfiguration.MaxMinutesOfWaiting.ValidateRange(0, 9999), 10, 60, """If waiting for other deployables to return would exceed this number of minutes, AutoRetainer will ignore both the "Wait for Voyage Completion" and "Wait even when already logged in" settings.""")
        .Unindent()
        .DragInt(60f, TcLoc.T("Advance Relog Threshold, seconds"), () => ref C.MultiModeWorkshopConfiguration.AdvanceTimer.ValidateRange(0, 300), 0.1f, 0, 300, TcLoc.T("The number of seconds AutoRetainer should log in early before submarines on this character are ready to be resent."))
        .DragInt(120f, TcLoc.T("Retainer venture processing cutoff, minutes"), () => ref C.DisableRetainerVesselReturn.ValidateRange(0, 60), TcLoc.T("If set to a value greater than 0, AutoRetainer will stop processing any retainers this number of minutes before any character is scheduled to redeploy submarines, taking all previous settings into account."))
        .Checkbox(TcLoc.T("Sell items from Unconditional sell list right after deployment (requires retainers)"), () => ref C.VendorItemAfterVoyage)
        .Checkbox(TcLoc.T("Periodically check FC chest for gil upon entering workshop"), () => ref C.FCChestGilCheck, TcLoc.T("Periodically checks the Free Company chest when entering the Workshop to keep the gil counter up to date."))
        .Indent()
        .Checkbox(TcLoc.T("Also scan items in FC chests"), () => ref C.FCChestItemCheck)
        .SliderInt(150f, TcLoc.T("Check frequency, hours"), () => ref C.FCChestGilCheckCd, 0, 24 * 5)
        .Widget(TcLoc.T("Reset cooldowns"), (x) =>
        {
            if(ImGuiEx.Button(x, C.FCChestGilCheckTimes.Count > 0)) C.FCChestGilCheckTimes.Clear();
        })
        .Unindent()
        .Checkbox(TcLoc.T("Shutdown the game after all deployables have been processed"), () => ref C.ShutdownOnSubExhaustion)
        .Indent()
        .SliderFloat(150f, TcLoc.T("Don't shutdown if there are deployables that return within this amount of hours"), () => ref C.HoursForShutdown, 0f, 10f)
        .Widget(() =>
        {
            ImGuiEx.HelpMarker($"""
                Currently: {(Utils.CanShutdownForSubs() ? "Can shutdown" : "Can NOT shutdown")}
                Remaining for force shutdown: {EzThrottler.GetRemainingTime("ForceShutdownForSubs")}
                """);
        })
        .Unindent()
        .TextWrapped(TcLoc.T("Auto-buy Ceruleum Tanks after entering Workshop:"))
        .Indent()
        .Widget(() =>
        {
            if(Data != null)
            {
                ImGui.Checkbox(TcLoc.L($"Enable on {Data.NameWithWorldCensored}"), ref Data.AutoFuelPurchase);
            }
            ImGuiEx.TextWrapped(TcLoc.T($"In order to enable/disable fuel purchase for other characters, navigate to Functions, Exclusions, Order section."));
        })
        .InputInt(150f, TcLoc.T("Tanks remaining to trigger purchase"), () => ref C.AutoFuelPurchaseLow.ValidateRange(100, 99999))
        .InputInt(150f, TcLoc.T("Buy until this amount in inventory"), () => ref C.AutoFuelPurchaseMax)
        .Checkbox(TcLoc.T("Only buy when workstation is unlocked"), () => ref C.AutoFuelPurchaseOnlyWsUnlocked)
        .Unindent()
        .Checkbox(TcLoc.T("Exit the game upon deployable completion"), () => ref C.ExitOnSubCompletion, TcLoc.T("Important: when activated, your multi mode will be set to do deployables only, no retainers."))
        .Indent()
        .InputInt(150f, TcLoc.T("Maximum time to wait for sub return, minutes"), () => ref C.ExitOnSubCompletionTime)
        .Unindent()
        ;
}
