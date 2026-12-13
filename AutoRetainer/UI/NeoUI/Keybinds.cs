namespace AutoRetainer.UI.NeoUI;
public class Keybinds : NeoUIEntry
{
    public override string Path => TcLoc.T("Keybinds");

    public override NuiBuilder Builder { get; init; } = new NuiBuilder()
        .Section(TcLoc.T("Access summoning bell/workshop panel keybinds"))
        .Widget(TcLoc.T("Temporarily prevents AutoRetainer from being automatically enabled when using a Summoning Bell/Workshop Panel"), (x) =>
        {
            UIUtils.DrawKeybind(x, ref C.Suppress);
        })
        .Widget(TcLoc.T("Temporarily set the Collect Operation mode, preventing ventures from being assigned for the current cycle/Temporarily set Deployables mode to Finalize only"), (x) =>
        {
            UIUtils.DrawKeybind(x, ref C.TempCollectB);
        })

        .Section(TcLoc.T("Quick Retainer Action"))
        .Widget(TcLoc.T("Sell Item"), (x) => UIUtils.QRA(x, ref C.SellKey))
        .Widget(TcLoc.T("Entrust Item"), (x) => UIUtils.QRA(x, ref C.EntrustKey))
        .Widget(TcLoc.T("Retrieve Item"), (x) => UIUtils.QRA(x, ref C.RetrieveKey))
        .Widget(TcLoc.T("Put up For Sale"), (x) => UIUtils.QRA(x, ref C.SellMarketKey));
}
