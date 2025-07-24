using HarmonyLib;
using SkySwordKill.NextModEditor.Mod;
using top.Isteyft.MCS.IsTools.Data;

namespace top.Isteyft.MCS.IsTools.Patch
{
    [HarmonyPatch(typeof(ModEditorManager))]
    public class ModPatch
    {
        [HarmonyPatch(nameof(ModEditorManager.Init)), HarmonyPostfix]
        private static void Init_Postfix()
        {
            BuffSeidMetaData.Inst.Load();
            SkillSeidMetaData.Inst.Load();
            StaticSkillSeidMetaData.Inst.Load();
        }
    }
}
