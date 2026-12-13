using AutoRetainerAPI.Configuration;
using Dalamud.Interface.Components;
using PunishLib.ImGuiMethods;

namespace AutoRetainer.UI.MainWindow.MultiModeTab;
public class CharaConfig
{
    public static void Draw(OfflineCharacterData data, bool isRetainer)
    {
        ImGui.PushID(data.CID.ToString());
        SharedUI.DrawMultiModeHeader(data);
        var b = new NuiBuilder()

        .Section(TcLoc.T("General Character Specific Settings"))
        .Widget(() =>
        {
            SharedUI.DrawServiceAccSelector(data);
            SharedUI.DrawPreferredCharacterUI(data);
        });
        if(isRetainer)
        {
            b = b.Section(TcLoc.T("Retainers")).Widget(() =>
            {
                ImGuiEx.Text(TcLoc.T($"Automatic Grand Company Expert Delivery:"));
                if(!AutoGCHandin.Operation)
                {
                    ImGuiEx.SetNextItemWidthScaled(200f);
                    ImGuiEx.EnumCombo("##gcHandin", ref data.GCDeliveryType);
                }
                else
                {
                    ImGuiEx.Text(TcLoc.T($"Can't change this now"));
                }
            });
        }
        else
        {
            b = b.Section(TcLoc.T("Deployables")).Widget(() =>
            {
                ImGui.Checkbox(TcLoc.L($"Wait For Voyage Completion"), ref data.MultiWaitForAllDeployables);
                ImGuiComponents.HelpMarker("""This setting works like the global option but applies to individual characters. When enabled, AutoRetainer will wait for all deployables to return before logging into the character. If you're already logged in for another reason, it will still resend completed submarines—unless the global setting "Wait even when already logged in" is also turned on.""");
            });
        }
        b = b.Section(TcLoc.T("Teleport overrides"), data.GetAreTeleportSettingsOverriden() ? ImGui.GetStyle().Colors[(int)ImGuiCol.FrameBg] with { X = 1f } : null, true)
        .Widget(() =>
        {
            ImGuiEx.Text(TcLoc.T($"You can override teleport settings per character."));
            bool? demo = null;
            ImGuiEx.Checkbox(TcLoc.L("Options marked with this marker will use values from global configuration"), ref demo);
            ImGuiEx.Checkbox(TcLoc.L("Enabled"), ref data.TeleportOptionsOverride.Enabled);
            ImGui.Indent();
            ImGuiEx.Checkbox(TcLoc.L("Teleport for retainers..."), ref data.TeleportOptionsOverride.Retainers);
            ImGui.Indent();
            ImGuiEx.Checkbox(TcLoc.L("...to private house"), ref data.TeleportOptionsOverride.RetainersPrivate);
            ImGuiEx.Checkbox(TcLoc.L("...to shared house"), ref data.TeleportOptionsOverride.RetainersShared);
            ImGuiEx.Checkbox(TcLoc.L("...to free company house"), ref data.TeleportOptionsOverride.RetainersFC);
            ImGuiEx.Checkbox(TcLoc.L("...to apartment"), ref data.TeleportOptionsOverride.RetainersApartment);
            ImGui.Text(TcLoc.T("If all above are disabled or fail, will be teleported to inn."));
            ImGui.Unindent();
            ImGuiEx.Checkbox(TcLoc.L("Teleport to free company house for deployables"), ref data.TeleportOptionsOverride.Deployables);
            ImGui.Unindent(); 
        }).Draw();
        SharedUI.DrawExcludeReset(data);
        if(C.Verbose)
        {
            if(ImGui.CollapsingHeader(TcLoc.L("Debug")))
            {
                if(ImGuiEx.Button("Transfer currently logged in character to this character info", enabled:data.CID != Player.CID && Player.CID != 0))
                {
                    C.OfflineData.RemoveAll(x => x.CID == Player.CID);
                    data.CID = Player.CID;
                }
            }
        }
        ImGui.PopID();
    }
}
