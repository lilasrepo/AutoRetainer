using System;
using System.Collections.Generic;
using System.Text;

namespace AutoRetainer.UI.NeoUI.MultiModeEntries;

public class MultiModeDisableRender : NeoUIEntry
{
    public override string Path => TcLoc.T("Multi Mode/Disable Render");

    public override NuiBuilder Builder => new NuiBuilder()
        .Section(TcLoc.T("Disable Render"))
        .Checkbox(TcLoc.T("Disable Render when in Multi Mode"), () => ref C.MultiDisableRender, TcLoc.T("Disables world rendering while in Multi Mode."))
        .Checkbox(TcLoc.T("Only when in Night Mode"), () => ref C.MultiDisableRenderNightModeOnly)
        .Checkbox(TcLoc.T("Only when window is not active"), () => ref C.MultiDisableRenderOnlyInactive);
}
