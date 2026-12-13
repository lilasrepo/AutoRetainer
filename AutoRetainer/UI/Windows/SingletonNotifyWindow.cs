namespace AutoRetainer.UI.Windows;
public class SingletonNotifyWindow : NotifyWindow
{
    private bool IAmIdiot = false;
    private WindowSystem ws;
    public SingletonNotifyWindow() : base("AutoRetainer - warning!")
    {
        IsOpen = true;
        ws = new();
        Svc.PluginInterface.UiBuilder.Draw += ws.Draw;
        ws.AddWindow(this);
    }

    public override void OnClose()
    {
        Svc.PluginInterface.UiBuilder.Draw -= ws.Draw;
    }

    public override void DrawContent()
    {
        ImGuiEx.Text(TcLoc.T($"AutoRetainer has detected that another instance of the plugin is running \nwith the same data path configuration."));
        ImGuiEx.Text(TcLoc.T($"Plugin load has been halted in order to prevent data loss."));
        if(ImGui.Button(TcLoc.L("Close this window without loading AutoRetainer")))
        {
            IsOpen = false;
        }
        if(ImGui.Button(TcLoc.L("Learn how to properly run 2 or more game instances")))
        {
            ShellStart("https://github.com/PunishXIV/AutoRetainer/issues/62");
        }
        ImGui.Separator();
        ImGui.Checkbox(TcLoc.L($"I agree that I may lose all AutoRetainer data"), ref IAmIdiot);
        if(!IAmIdiot) ImGui.BeginDisabled();
        if(ImGui.Button(TcLoc.L("Load AutoRetainer")))
        {
            IsOpen = false;
            new TickScheduler(P.Load);
        }
        if(!IAmIdiot) ImGui.EndDisabled();
    }
}
