using AutoRetainer.Internal.InventoryManagement;
using ECommons.GameHelpers;
using TerraFX.Interop.Windows;

namespace AutoRetainer.UI.NeoUI.InventoryManagementEntries.InventoryCleanupEntries;
public class GeneralSettings : InventoryManagementBase
{
    public override string Name { get; } = TcLoc.T("Inventory Cleanup/General Settings");

    private GeneralSettings()
    {
        Builder = InventoryCleanupCommon.CreateCleanupHeaderBuilder()
            .Section(Name)
            .Checkbox(TcLoc.T($"Auto-open venture coffers"), () => ref InventoryCleanupCommon.SelectedPlan.IMEnableCofferAutoOpen, TcLoc.T("Multi Mode only. Before logging out, all coffers will be opened unless your inventory space is too low."))
            .Indent()
            .InputInt(100f, TcLoc.T("Maximum to open at once"), () => ref InventoryCleanupCommon.SelectedPlan.MaxCoffersAtOnce)
            .Unindent()
            .Checkbox(TcLoc.T($"Enable selling items to retainer"), () => ref InventoryCleanupCommon.SelectedPlan.IMEnableAutoVendor, TcLoc.T("When AutoRetainer checks resents retainers to ventures, items will be sold according to Inventory Cleanup plan."))
            .Checkbox(TcLoc.T($"Enable selling items to housing NPC"), () => ref InventoryCleanupCommon.SelectedPlan.IMEnableNpcSell, TcLoc.T("When AutoRetainer enters a house, items will be sold according to the Inventory Cleanup plan. A housing vendor that supports item selling must be placed near the house entrance (not the workshop entrance)—you should be able to interact with the NPC immediately after entering."))
            .Indent()
            .Checkbox(TcLoc.T($"Ignore NPC if retainer is available"), () => ref InventoryCleanupCommon.SelectedPlan.IMSkipVendorIfRetainer)
            .Widget(TcLoc.T("Sell now"), (x) =>
            {
                if(ImGuiEx.Button(x, Player.Interactable && InventoryCleanupCommon.SelectedPlan.IMEnableNpcSell && NpcSaleManager.GetValidNPC() != null && !IsOccupied() && !P.TaskManager.IsBusy))
                {
                    NpcSaleManager.EnqueueIfItemsPresent(true);
                }
            })
            .Unindent()
            .Checkbox(TcLoc.T($"Auto-desynth items"), () => ref InventoryCleanupCommon.SelectedPlan.IMEnableItemDesynthesis)
            .Indent()
            .Widget(TcLoc.T("Armory chest: "), t =>
            {
                ImGuiEx.TextV(t);
                ImGui.SameLine();
                ImGuiEx.RadioButtonBool(TcLoc.L("Desynthese"), TcLoc.L("Skip"), ref InventoryCleanupCommon.SelectedPlan.IMEnableItemDesynthesisFromArmory, true);
            })
            .Unindent()
            .Checkbox(TcLoc.T($"Enable context menu integration"), () => ref InventoryCleanupCommon.SelectedPlan.IMEnableContextMenu)
            .Checkbox(TcLoc.T($"Allow selling/discarding items from Armory Chest"), () => ref InventoryCleanupCommon.SelectedPlan.AllowSellFromArmory)
            .Checkbox(TcLoc.T("Deliver eligible items into Armoire when in Multi Mode"), () => ref InventoryCleanupCommon.SelectedPlan.EnableCabinetAutoDelivery, TcLoc.T("Items that are not in Armoire will be delivered there. Eligible items also will be excluded from being discarded, desynthesed, entrusted to retainers or delivered into grand company (only while you are running multi mode). This will trigger before Multi Mode Expert Delivery."))
            .Indent()
            .Checkbox(TcLoc.T("Only deliver non-gear items"), () => ref InventoryCleanupCommon.SelectedPlan.CabinetOnlyNonGear, help:TcLoc.T("Items that actually have stats won't be deposited into armoire"))
            .Unindent()
            .Checkbox(TcLoc.T("Deliver eligible items into glamour dresser while in Multi Mode (requires Glamour log plugin)"), () => ref InventoryCleanupCommon.SelectedPlan.EnableMirageAutoDelivery)
            .Checkbox(TcLoc.T($"Demo mode"), () => ref InventoryCleanupCommon.SelectedPlan.IMDry, TcLoc.T("Do not sell/discard items, instead print in chat what would be sold"))
            ;
    }
}
