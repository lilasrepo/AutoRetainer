namespace AutoRetainer.UI.NeoUI.Experiments;
public class Notifications : ExperimentUIEntry
{
    public override void Draw()
    {
        ImGui.Checkbox(TcLoc.L($"Display overlay notification if one of retainers has completed a venture"), ref C.NotifyEnableOverlay);
        ImGui.Checkbox(TcLoc.L($"Do not display overlay in duty or combat"), ref C.NotifyCombatDutyNoDisplay);
        ImGui.Checkbox(TcLoc.L($"Include other characters"), ref C.NotifyIncludeAllChara);
        ImGui.Checkbox(TcLoc.L($"Ignore other characters that have not been enabled in MultiMode"), ref C.NotifyIgnoreNoMultiMode);
        ImGui.Checkbox(TcLoc.L($"Display notification in game chat"), ref C.NotifyDisplayInChatX);
        ImGuiEx.Text(TcLoc.T($"If game is inactive: (requires NotificationMaster to be installed and enabled)"));
        ImGui.Checkbox(TcLoc.L($"Send desktop notification on retainers available"), ref C.NotifyDeskopToast);
        ImGui.Checkbox(TcLoc.L($"Flash taskbar"), ref C.NotifyFlashTaskbar);
        ImGui.Checkbox(TcLoc.L($"Do not notify if AutoRetainer is enabled or MultiMode is running"), ref C.NotifyNoToastWhenRunning);
    }
}
