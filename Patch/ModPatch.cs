using HarmonyLib;
using SkySwordKill.NextModEditor.Mod;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using top.Isteyft.MCS.IsTools.Data;

namespace top.Isteyft.MCS.IsTools.Patch
{
    [HarmonyPatch(typeof(ModEditorManager))]
    public class ModPatch
    {
        [HarmonyPatch(nameof(ModEditorManager.Init)), HarmonyPostfix]
        private static void Init_Postfix()
        {
            AttackTypeMetaData.Inst.Load();
            BuffSeidMetaData.Inst.Load();
            SkillSeidMetaData.Inst.Load();
            StaticSkillTypeMetaData.Inst.Load();
        }
    }
}
