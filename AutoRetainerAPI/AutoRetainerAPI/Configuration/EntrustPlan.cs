using System;
using System.Collections.Generic;

namespace AutoRetainerAPI.Configuration;
[Serializable]
public class EntrustPlan
{
    public Guid Guid = Guid.NewGuid();
    public string Name = "";
    public bool Duplicates = false;
    public bool DuplicatesMultiStack = false;
    public List<EntrustCategoryConfiguration> EntrustCategories = [];
    public List<uint> EntrustItems = [];
    public Dictionary<uint, int> EntrustItemsAmountToKeep = [];
    public bool AllowEntrustFromArmory = false;
    public bool ManualPlan = false;
    public bool ExcludeProtected = false;
    // porting-note(api13): gap-fill -- AutoRetainer HEAD uses these but its AutoRetainerAPI gitlink (7935af4) lacks them.
    public bool Forced = false;
    public List<uint> ExcludeItems = [];
}
