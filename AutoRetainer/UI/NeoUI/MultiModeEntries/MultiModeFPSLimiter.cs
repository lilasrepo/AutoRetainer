namespace AutoRetainer.UI.NeoUI.MultiModeEntries;
public class MultiModeFPSLimiter : NeoUIEntry
{
    public override string Path => TcLoc.T("Multi Mode/FPS Limiter");

    public override NuiBuilder Builder { get; init; } = new NuiBuilder()
        .Section(TcLoc.T("FPS Limiter"))
        .TextWrapped(TcLoc.T("FPS Limiter is only active when Multi Mode is enabled"))
        .Widget(TcLoc.T("Target frame rate when idling"), (x) =>
        {
            ImGui.SetNextItemWidth(100f);
            UIUtils.SliderIntFrameTimeAsFPS(x, ref C.TargetMSPTIdle, C.ExtraFPSLockRange ? 1 : 10);
        })
        .Widget(TcLoc.T("Target frame rate when idling"), (x) =>
        {
            ImGui.SetNextItemWidth(100f);
            UIUtils.SliderIntFrameTimeAsFPS(TcLoc.T("Target frame rate when operating"), ref C.TargetMSPTRunning, C.ExtraFPSLockRange ? 1 : 20);
        })
        .Checkbox(TcLoc.T("Release FPS lock when game is active"), () => ref C.NoFPSLockWhenActive)
        .Checkbox(TcLoc.T($"Allow extra low FPS limiter values"), () => ref C.ExtraFPSLockRange, TcLoc.T("No support is provided if you enable this and run into ANY errors in Multi Mode"))
        .Checkbox(TcLoc.T($"Limiter active only when shutdown timer is set"), () => ref C.FpsLockOnlyShutdownTimer);
}
