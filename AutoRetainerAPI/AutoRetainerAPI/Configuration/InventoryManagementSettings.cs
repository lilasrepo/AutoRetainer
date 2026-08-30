using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoRetainerAPI.Configuration;
public sealed unsafe class InventoryManagementSettings
{
    // gap-fill 2026-08-30: same gitlink lag as OfflineCharacterData above. Default false keeps
    // the glamour-dresser auto-delivery off, matching every other newly-introduced TC feature.
    public bool EnableMirageAutoDelivery = false;

    public Guid GUID = Guid.NewGuid();
    public string ID => GUID.ToString();
    public bool ShouldSerializeID() => false;

    public string Name = "";

    public bool IMEnableCofferAutoOpen = false;
    public bool IMEnableAutoVendor = false;
    public bool IMEnableContextMenu = false;
    public bool IMSkipVendorIfRetainer = false;
    public List<uint> IMAutoVendorHard = [];
    public List<uint> IMAutoVendorHardIgnoreStack = [];
    public List<uint> IMAutoVendorSoft = [];
    public List<uint> IMDiscardList = [];
    public List<uint> IMDiscardIgnoreStack = [];
    public List<uint> IMDesynth = [];
    public List<uint> IMProtectList = [];
    public int IMAutoVendorHardStackLimit = 20;
    public int IMDiscardStackLimit = 20;
    public bool IMDry = false;
    public bool IMEnableItemDesynthesis = false;
    public bool IMEnableItemDesynthesisFromArmory = false;
    public bool IMEnableNpcSell = false;
    public bool AllowSellFromArmory = false;

    public bool AdditionModeProtectList = true;
    public bool AdditionModeSoftSellList = false;
    public bool AdditionModeHardSellList = false;
    public bool AdditionModeDiscardList = false;
    public bool AdditionModeDesynthList = false;

    public int MaxCoffersAtOnce = 10000;
    // porting-note: gap-fill for upstream's Cabinet auto-delivery feature (Services/CabinetManager.cs).
    // The pinned AutoRetainerAPI submodule (b4f60ff) predates this field; upstream never bumped the gitlink.
    public bool EnableCabinetAutoDelivery = false;
}