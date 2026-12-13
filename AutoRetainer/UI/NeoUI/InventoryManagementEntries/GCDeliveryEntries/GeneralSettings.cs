using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoRetainer.UI.NeoUI.InventoryManagementEntries.GCDeliveryEntries;
public sealed unsafe class GeneralSettings : InventoryManagementBase
{
    public override string Name { get; } = TcLoc.T("Grand Company Delivery/General Settings");

    public override NuiBuilder Builder => new NuiBuilder()
        .Section(TcLoc.T("General Settings"))
        .Checkbox(TcLoc.T("Enable Expert Delivery continuation"), () => ref C.AutoGCContinuation)
        .TextWrapped($"""
            When Expert Delivery Continuation is enabled:
            - The plugin will automatically spend available Grand Company Seals to purchase items from the configured Exchange List.
            - If the Exchange List is empty, only Ventures will be purchased.
            - Make sure that "Delivery Mode" is not set to "Disabled" in "Character Configuration" section

            After seals have been spent:
            - Expert Delivery will resume automatically.
            - The process will repeat until there are no eligible items left to deliver or no seals remaining.
            """)

        .Section(TcLoc.T("Multi Mode Expert Delivery"))
        .TextWrapped($"""
        When enabled:
        - Characters with teleportation enabled will automatically deliver items for expert delivery and buy items according to exchange plan, if their rank is sufficient, during multi mode.
        """)
        .Checkbox(TcLoc.T("Enable Multi Mode Expert Delivery"), () => ref C.FullAutoGCDelivery)
        .Checkbox(TcLoc.T("Only when workstation is not locked"), () => ref C.FullAutoGCDeliveryOnlyWsUnlocked)
        .InputInt(150f, TcLoc.T("Inventory slots remaining to trigger delivery, less or equal"), () => ref C.FullAutoGCDeliveryInventory, TcLoc.T("Only primary inventory is accounted for, not armory"))

        .Checkbox(TcLoc.T("Trigger on venture exhaustion"), () => ref C.FullAutoGCDeliveryDeliverOnVentureExhaust, TcLoc.T("This may cause situation where you will just go to GC exchange every login. Make sure you have a purchase plan to buy enough ventures set. "))
        .Indent()
        .InputInt(150f, TcLoc.T("Ventures remaining to trigger delivery, less or equal"), () => ref C.FullAutoGCDeliveryDeliverOnVentureLessThan)
        .Unindent()

        .Checkbox(TcLoc.T("Trigger on ceruleum tanks and FC seals exhaustion"), () => ref C.FullAutoGCDeliveryDeliverOnCeruleumExhaust, TcLoc.T("This may cause situation where you will just go to GC exchange every login."))
        .Indent()
        .InputInt(150f, TcLoc.T("Ceruleum tanks remaining to trigger delivery, less or equal"), () => ref C.FullAutoGCDeliveryDeliverOnCeruleumLessThan)
        .InputInt(150f, TcLoc.T("FC points remaining to trigger delivery, less or equal"), () => ref C.FullAutoGCDeliveryDeliverOnFcPointsLessThan)
        .Unindent()

        .Checkbox(TcLoc.T("Use Priority seal allowance, if possible"), () => ref C.FullAutoGCDeliveryUseBuffItem)
        .Widget(() =>
        {
            if(C.FullAutoGCDeliveryUseBuffItem)
            {
                ImGui.Indent();
                if(Data != null)
                {
                    ImGuiEx.Checkbox(TcLoc.L($"Exclude {Data.NameWithWorldCensored}##item"), ref Data.NoItemBuffUse);
                }
                var cnt = C.OfflineData.Count(x => x.NoItemBuffUse);
                ImGuiEx.Text(TcLoc.T($"{(cnt > 0 ? $"{cnt} character(s) are excluded from buff item usage. " : "")} Navigate to \"Functions, Exclusions, Order\" section to exclude a character."));
                ImGui.Unindent();
            }
        })
        .Checkbox(TcLoc.T("Use Free Company seal buff, if possible"), () => ref C.FullAutoGCDeliveryUseBuffFCAction)
        .Widget(() =>
        {
            if(C.FullAutoGCDeliveryUseBuffFCAction)
            {
                ImGui.Indent();
                {
                    if(Data != null)
                    {
                        ImGuiEx.Checkbox(TcLoc.L($"Exclude {Data.NameWithWorldCensored}"), ref Data.NoFcBuffUse);
                    }
                    var cnt = C.OfflineData.Count(x => x.NoFcBuffUse);
                    ImGuiEx.Text(TcLoc.T($"{(cnt > 0 ? $"{cnt} character(s) are excluded from buff item usage. " : "")} Navigate to \"Functions, Exclusions, Order\" section to exclude a character."));
                }
                ImGui.Checkbox(TcLoc.L("Buy buff if needed"), ref C.FullAutoGCDeliveryBuyBuffFCAction);
                ImGui.Indent();
                {
                    if(Data != null)
                    {
                        ImGuiEx.Checkbox(TcLoc.L($"Exclude {Data.NameWithWorldCensored} from buff purchase"), ref Data.DisallowedFromBuffPurchase);
                    }
                    var cnt = C.OfflineData.Count(x => x.DisallowedFromBuffPurchase);
                    ImGuiEx.Text(TcLoc.T($"{(cnt > 0 ? $"{cnt} character(s) are excluded from buff item purchase. " : "")} Navigate to \"Functions, Exclusions, Order\" section to exclude a character."));
                }
                ImGui.Unindent();
                ImGui.Unindent();
            }
        })
        .Checkbox(TcLoc.T("Teleport back to house/inn after delivery"), () => ref C.TeleportAfterGCExchange)
        .Indent()
        .Checkbox(TcLoc.T("Only when Multi Mode is active"), () => ref C.TeleportAfterGCExchangeMulti)
        .Unindent()
        ;
}