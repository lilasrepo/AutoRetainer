namespace AutoRetainer.UI.NeoUI.AdvancedEntries.DebugSection;
public abstract class DebugSectionBase : NeoUIEntry
{
    public override string Path => TcLoc.T($"Advanced/Debug/{GetType().Name.Replace("Debug", "")}");
    public override bool ShouldDisplay()
    {
        return C.Verbose;
    }
}
