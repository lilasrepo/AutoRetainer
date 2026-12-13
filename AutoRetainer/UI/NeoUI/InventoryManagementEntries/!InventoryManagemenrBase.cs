namespace AutoRetainer.UI.NeoUI.InventoryManagementEntries;
public abstract class InventoryManagementBase : NeoUIEntry
{
    public abstract string Name { get; }
    public sealed override string Path => TcLoc.T($"Inventory Management/{Name}");
}
