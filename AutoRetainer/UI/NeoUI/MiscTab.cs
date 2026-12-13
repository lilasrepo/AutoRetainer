namespace AutoRetainer.UI.NeoUI;
public class MiscTab : NeoUIEntry
{
    public override string Path => TcLoc.T("Miscellaneous");

    public override NuiBuilder Builder { get; init; } = new NuiBuilder()
        .Section(TcLoc.T("Statistics"))
        .Checkbox(TcLoc.T($"Record Venture Statistics"), () => ref C.RecordStats)

        .Section(TcLoc.T("Automatic Grand Company Expert Delivery"))
        .Checkbox(TcLoc.T("Tray notification upon handin completion (requires NotificationMaster)"), () => ref C.GCHandinNotify)

        .Section(TcLoc.T("Performance"))

        .If(() => Utils.IsBusy)
        .Widget("", (x) => ImGui.BeginDisabled())
        .EndIf()

        .Checkbox(TcLoc.T($"Remove minimized FPS restrictions while plugin is operating"), () => ref C.UnlockFPS)
        .Checkbox(TcLoc.T($"- Also remove general FPS restriction"), () => ref C.UnlockFPSUnlimited)
        .Checkbox(TcLoc.T($"- Also pause ChillFrames plugin"), () => ref C.UnlockFPSChillFrames)
        .Checkbox(TcLoc.T($"Raise FFXIV process priority while plugin is operating"), () => ref C.ManipulatePriority, TcLoc.T("May result other programs slowdown"))

        .If(() => Utils.IsBusy)
        .Widget("", (x) => ImGui.EndDisabled())
        .EndIf();
}
