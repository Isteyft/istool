using Bag;
using DG.Tweening.Plugins.Core;
using HarmonyLib;
using KBEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace top.Isteyft.MCS.IsTools.Patch
{
    public class WuDaoPatch
    {
        public static bool HasWuDaoSkill(int SeidID)
        {
            List<SkillItem> allWuDaoSkills = PlayerEx.Player.wuDaoMag.GetAllWuDaoSkills();

            foreach (SkillItem skillItem in allWuDaoSkills)
            {
                bool flag = skillItem.itemId == SeidID;
                if (flag)
                {
                    return true;
                }
            }
            return false;
        }

        [HarmonyPatch(typeof(Tools))]
        public class ToolsPatch
        {
            [HarmonyPostfix]
            [HarmonyPatch(nameof(Tools.CalcLingWuOrTuPoTime))]
            static void Postfix_CalcLingWuOrTuPoTime_StudyTime(ref int __result)
            {
                if (HasWuDaoSkill(2601))
                {
                    __result = Mathf.CeilToInt(__result / 2f);
                }
            }
        }

        [HarmonyPatch(typeof(UIBiGuan))]
        public class UIBiGuanPatch
        {
            [HarmonyPostfix]
            [HarmonyPatch("getBiguanSpeed")]
            static void Postfix_getBiguanSpeed_XiulianSpeed(ref float __result)
            {
                if (HasWuDaoSkill(2601))
                    __result = Mathf.CeilToInt(__result * 1.1f);
            }
        }

        [HarmonyPatch(typeof(UIBiGuanXiuLianPanel))]
        public class UIBiGuanXiuLianPanelPatch
        {
            [HarmonyPostfix]
            [HarmonyPatch("GetBiguanSpeed")]
            static void Postfix_getBiguanSpeed_XiulianSpeed2(ref float __result)
            {
                if (HasWuDaoSkill(2601))
                    __result = Mathf.CeilToInt(__result * 1.1f);
            }
        }

    }
}
