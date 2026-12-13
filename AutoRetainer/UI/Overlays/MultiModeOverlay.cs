using AutoRetainer.Modules.Voyage;
using Dalamud.Game.ClientState.Conditions;
using System.IO;

namespace AutoRetainer.UI.Overlays;

internal class MultiModeOverlay : Window
{
    public MultiModeOverlay() : base("AutoRetainer Alert", ImGuiWindowFlags.NoTitleBar | ImGuiWindowFlags.NoCollapse | ImGuiWindowFlags.NoFocusOnAppearing | ImGuiWindowFlags.NoSavedSettings | ImGuiWindowFlags.AlwaysAutoResize | ImGuiWindowFlags.NoBackground, true)
    {
        P.WindowSystem.AddWindow(this);
        IsOpen = true;
        ShowCloseButton = false;
        RespectCloseHotkey = false;
    }

    private bool DisplayNotify => C.NotifyEnableOverlay && NotificationHandler.CurrentState && !NotificationHandler.IsHidden && (!C.NotifyCombatDutyNoDisplay || !(Svc.Condition[ConditionFlag.BoundByDuty56] || Svc.Condition[ConditionFlag.InCombat]));

    public override bool DrawConditions()
    {
        return !C.HideOverlayIcons && (P.TaskManager.IsBusy || P.IsNextToBell || MultiMode.Enabled || SchedulerMain.PluginEnabled || DisplayNotify || VoyageScheduler.Enabled || Shutdown.Active || SchedulerMain.CharacterPostProcessLocked != null);
    }

    private Vector2 StatusPanelSize => new(C.StatusBarIconWidth);

    public override void Draw()
    {
        var displayed = false;
        bool ShouldDisplay() => !displayed || !C.StatusBarMSI;
        CImGui.igBringWindowToDisplayBack(CImGui.igGetCurrentWindow());
        if(BailoutManager.IsLogOnTitleEnabled && ShouldDisplay())
        {
            displayed = true;
            if(ThreadLoadImageHandler.TryGetTextureWrap(Path.Combine(Svc.PluginInterface.AssemblyLocation.DirectoryName, "res", "bailoutTitleRestart.png"), out var t))
            {
                ImGui.Image(t.Handle, StatusPanelSize);
                if(ImGui.IsItemHovered())
                {
                    ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
                    if(ImGui.IsItemClicked(ImGuiMouseButton.Left))
                    {
                        Svc.Commands.ProcessCommand("/ays");
                    }
                    if(ImGui.IsItemClicked(ImGuiMouseButton.Right))
                    {
                        BailoutManager.IsLogOnTitleEnabled = false;
                    }
                    ImGui.SetTooltip(TcLoc.T($"AutoRetainer was requested to temporarily wait for valid character on login screen. \nLeft click - open AutoRetainer. \nRight click - abort."));
                }
            }
            else
            {
                ImGuiEx.Text(TcLoc.T($"loading bailoutTitleRestart.png"));
            }
            ImGui.SameLine();
        }
        if(Shutdown.Active && ShouldDisplay())
        {
            displayed = true;
            if(ThreadLoadImageHandler.TryGetTextureWrap(Path.Combine(Svc.PluginInterface.AssemblyLocation.DirectoryName, "res", "timer.png"), out var t))
            {
                ImGui.Image(t.Handle, StatusPanelSize);
                if(ImGui.IsItemHovered())
                {
                    ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
                    if(ImGui.IsItemClicked(ImGuiMouseButton.Left))
                    {
                        Svc.Commands.ProcessCommand("/ays");
                    }
                    if(ImGui.IsItemClicked(ImGuiMouseButton.Right))
                    {
                        Shutdown.ForceShutdownAt = 0;
                        Shutdown.ShutdownAt = 0;
                    }
                    ImGui.SetTooltip(TcLoc.T($"A shutdown timer is set.\nShutting down in {TimeSpan.FromMilliseconds(Shutdown.ShutdownAt - Environment.TickCount64)}\nForce shutdown in {TimeSpan.FromMilliseconds(Shutdown.ForceShutdownAt - Environment.TickCount64)} \nLeft click - open AutoRetainer. \nRight click - clear timer."));
                }
            }
            else
            {
                ImGuiEx.Text(TcLoc.T($"loading timer.png"));
            }
            ImGui.SameLine();
        }
        if(SchedulerMain.CharacterPostProcessLocked != null && ShouldDisplay())
        {
            displayed = true;
            if(ThreadLoadImageHandler.TryGetTextureWrap(Path.Combine(Svc.PluginInterface.AssemblyLocation.DirectoryName, "res", "processing.png"), out var t))
            {
                ImGui.Image(t.Handle, StatusPanelSize);
                if(ImGui.IsItemHovered())
                {
                    ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
                    if(ImGui.IsItemClicked(ImGuiMouseButton.Left))
                    {
                        Svc.Commands.ProcessCommand("/ays");
                    }
                    if(ImGui.IsItemClicked(ImGuiMouseButton.Right))
                    {
                        SchedulerMain.CharacterPostProcessLocked = null;
                    }
                    ImGui.SetTooltip(TcLoc.T("AutoRetainer is in postprocessing. \nLeft click - open AutoRetainer. \nRight click - abort."));
                }
            }
            else
            {
                ImGuiEx.Text(TcLoc.T($"loading multi.png"));
            }
            ImGui.SameLine();
        }
        if(P.TaskManager.IsBusy && ShouldDisplay())
        {
            displayed = true;
            if(ThreadLoadImageHandler.TryGetTextureWrap(Path.Combine(Svc.PluginInterface.AssemblyLocation.DirectoryName, "res", "processing.png"), out var t))
            {
                ImGui.Image(t.Handle, StatusPanelSize);
                if(ImGui.IsItemHovered())
                {
                    ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
                    if(ImGui.IsItemClicked(ImGuiMouseButton.Left))
                    {
                        Svc.Commands.ProcessCommand("/ays");
                    }
                    if(ImGui.IsItemClicked(ImGuiMouseButton.Right))
                    {
                        P.TaskManager.Abort();
                    }
                    ImGui.SetTooltip(TcLoc.T("AutoRetainer is processing tasks. \nLeft click - open AutoRetainer. \nRight click - abort."));
                }
            }
            else
            {
                ImGuiEx.Text(TcLoc.T($"loading multi.png"));
            }
            ImGui.SameLine();
        }
        if(P.IsNextToBell && ShouldDisplay())
        {
            displayed = true;
            if(ThreadLoadImageHandler.TryGetTextureWrap(Path.Combine(Svc.PluginInterface.AssemblyLocation.DirectoryName, "res", "bellalert.png"), out var t))
            {
                ImGui.Image(t.Handle, StatusPanelSize);
                if(ImGui.IsItemHovered())
                {
                    ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
                    if(ImGui.IsItemClicked(ImGuiMouseButton.Left))
                    {
                        Svc.Commands.ProcessCommand("/ays");
                    }
                    ImGui.SetTooltip(TcLoc.T("RetainerSense is active. \nLeft click - open AutoRetainer."));
                }
                var f = (float)(Environment.TickCount64 - P.LastMovementAt) / (float)C.RetainerSenseThreshold;
                ImGui.ProgressBar(f, new(128, 10), "");
            }
            else
            {
                ImGuiEx.Text(TcLoc.T($"loading bellalert.png"));
            }
            ImGui.SameLine();
        }
        if(MultiMode.Enabled && ShouldDisplay())
        {
            displayed = true;
            if(ThreadLoadImageHandler.TryGetTextureWrap(Path.Combine(Svc.PluginInterface.AssemblyLocation.DirectoryName, "res", "multi.png"), out var t))
            {
                ImGui.Image(t.Handle, StatusPanelSize);
                if(ImGui.IsItemHovered())
                {
                    ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
                    if(ImGui.IsItemClicked(ImGuiMouseButton.Left))
                    {
                        Svc.Commands.ProcessCommand("/ays");
                    }
                    if(ImGui.IsItemClicked(ImGuiMouseButton.Right))
                    {
                        MultiMode.Enabled = false;
                        MultiMode.SingleMultiMode = null;
                    }
                    ImGui.SetTooltip(TcLoc.T("MultiMode enabled. \nLeft click - open AutoRetainer. \nRight click - disable Multi Mode."));
                }
            }
            else
            {
                ImGuiEx.Text(TcLoc.T($"loading multi.png"));
            }
            ImGui.SameLine();
        }
        if(MultiMode.Enabled && MultiMode.SingleMultiMode != null && ShouldDisplay())
        {
            displayed = true;
            if(ThreadLoadImageHandler.TryGetTextureWrap(Path.Combine(Svc.PluginInterface.AssemblyLocation.DirectoryName, "res", "single.png"), out var t))
            {
                ImGui.Image(t.Handle, StatusPanelSize);
                if(ImGui.IsItemHovered())
                {
                    ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
                    if(ImGui.IsItemClicked(ImGuiMouseButton.Left))
                    {
                        Svc.Commands.ProcessCommand("/ays");
                    }
                    if(ImGui.IsItemClicked(ImGuiMouseButton.Right))
                    {
                        MultiMode.SingleMultiMode = null;
                    }
                    ImGui.SetTooltip(TcLoc.T($"Single pass MultiMode enabled.\nCharacters processed:\n{MultiMode.SingleMultiMode?.Select(x => $"- {Censor.Character(x)}").Print("\n")} \n\nLeft click - open AutoRetainer. \nRight click - convert to regular Multi Mode."));
                }
            }
            else
            {
                ImGuiEx.Text(TcLoc.T($"loading multi.png"));
            }
            ImGui.SameLine();
        }
        if(Utils.IsNightModeActive() && MultiMode.Enabled && ShouldDisplay())
        {
            displayed = true;
            if(ThreadLoadImageHandler.TryGetTextureWrap(Path.Combine(Svc.PluginInterface.AssemblyLocation.DirectoryName, "res", "Night.png"), out var t))
            {
                ImGui.Image(t.Handle, StatusPanelSize);
                if(ImGui.IsItemHovered())
                {
                    ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
                    if(ImGui.IsItemClicked(ImGuiMouseButton.Left))
                    {
                        Svc.Commands.ProcessCommand("/ays");
                    }
                    if(ImGui.IsItemClicked(ImGuiMouseButton.Right))
                    {
                        C.NightMode = false;
                        MultiMode.BailoutNightMode();
                    }
                    ImGui.SetTooltip(TcLoc.T($"Night mode enabled. \nLeft click - open AutoRetainer. \nRight click - disable."));
                }
            }
            else
            {
                ImGuiEx.Text(TcLoc.T($"loading Night.png"));
            }
            ImGui.SameLine();
        }
        if(VoyageScheduler.Enabled && ShouldDisplay())
        {
            displayed = true;
            if(ThreadLoadImageHandler.TryGetTextureWrap(Path.Combine(Svc.PluginInterface.AssemblyLocation.DirectoryName, "res", "submarine.png"), out var t))
            {
                ImGui.Image(t.Handle, StatusPanelSize);
                if(ImGui.IsItemHovered())
                {
                    ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
                    if(ImGui.IsItemClicked(ImGuiMouseButton.Left))
                    {
                        Svc.Commands.ProcessCommand("/ays");
                    }
                    if(ImGui.IsItemClicked(ImGuiMouseButton.Right))
                    {
                        VoyageScheduler.Enabled = false;
                    }
                    ImGui.SetTooltip(TcLoc.T("Submarine module enabled. \nLeft click - open AutoRetainer. \nRight click - disable submarine module."));
                }
            }
            else
            {
                ImGuiEx.Text(TcLoc.T($"loading submarine.png"));
            }
            ImGui.SameLine();
        }
        if(SchedulerMain.PluginEnabled && ShouldDisplay())
        {
            displayed = true;
            if(ThreadLoadImageHandler.TryGetTextureWrap(Path.Combine(Svc.PluginInterface.AssemblyLocation.DirectoryName, "res", Utils.GetReachableRetainerBell(false) == null ? "bellcrossed.png" : "bell.png"), out var t))
            {
                ImGui.Image(t.Handle, StatusPanelSize);
                if(ImGui.IsItemHovered())
                {
                    ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
                    if(ImGui.IsItemClicked(ImGuiMouseButton.Left))
                    {
                        Svc.Commands.ProcessCommand("/ays");
                    }
                    if(ImGui.IsItemClicked(ImGuiMouseButton.Right))
                    {
                        SchedulerMain.DisablePlugin();
                    }
                    ImGui.SetTooltip(TcLoc.T("AutoRetainer enabled. \nLeft click - open AutoRetainer. \nRight click - disable AutoRetainer."));
                }
            }
            else
            {
                ImGuiEx.Text(TcLoc.T($"loading bell.png"));
            }
            ImGui.SameLine();
        }
        if(DisplayNotify && ShouldDisplay())
        {
            displayed = true;
            if(ThreadLoadImageHandler.TryGetTextureWrap(Path.Combine(Svc.PluginInterface.AssemblyLocation.DirectoryName, "res", "notify.png"), out var t))
            {
                ImGui.Image(t.Handle, StatusPanelSize);
                if(ImGui.IsItemHovered())
                {
                    ImGui.SetMouseCursor(ImGuiMouseCursor.Hand);
                    if(ImGui.IsItemClicked(ImGuiMouseButton.Left))
                    {
                        NotificationHandler.IsHidden = true;
                        Svc.Commands.ProcessCommand("/ays");
                    }
                    if(ImGui.IsItemClicked(ImGuiMouseButton.Right))
                    {
                        NotificationHandler.IsHidden = true;
                    }
                    ImGui.SetTooltip(TcLoc.T("Some retainers completed their ventures. \nLeft click - open AutoRetainer;\nRight click - dismiss."));
                }
            }
            else
            {
                ImGuiEx.Text(TcLoc.T($"loading notify.png"));
            }
            ImGui.SameLine();
        }
        ImGui.Dummy(Vector2.One);
        if(Data != null && !C.OldStatusIcons)
        {
            ImGuiEx.LineCentered("Status", delegate
            {
                if(C.MultiModeWorkshopConfiguration.MultiWaitForAll)
                {
                    if(ThreadLoadImageHandler.TryGetTextureWrap(Path.Combine(Svc.PluginInterface.AssemblyLocation.DirectoryName, "res", "wait.png"), out var t))
                    {
                        ImGui.Image(t.Handle, StatusPanelSize / 2);
                        ImGuiEx.Tooltip(TcLoc.T("Wait for all deployables is globally enabled."));
                    }
                    else
                    {
                        ImGuiEx.Text(TcLoc.T($"loading wait.png"));
                    }
                    ImGui.SameLine();
                }
                else if(Data.MultiWaitForAllDeployables)
                {
                    if(ThreadLoadImageHandler.TryGetTextureWrap(Path.Combine(Svc.PluginInterface.AssemblyLocation.DirectoryName, "res", "wait.png"), out var t))
                    {
                        ImGui.Image(t.Handle, StatusPanelSize / 2);
                        ImGuiEx.Tooltip(TcLoc.T("Wait for all deployables is enabled for this character."));
                    }
                    else
                    {
                        ImGuiEx.Text(TcLoc.T($"loading wait.png"));
                    }
                    ImGui.SameLine();
                }
            });
        }

        Position = new(ImGuiHelpers.MainViewport.Size.X / 2 - ImGui.GetWindowSize().X / 2, 20);
    }
}
