using GUIPackage;
using HarmonyLib;
using KBEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GUIPackage;

namespace top.Isteyft.MCS.IsTools.Patch.SeidPatch
{
    [HarmonyPatch(typeof(WuDaoMag))]
    public class WudaoSeidPatch
    {

        [HarmonyPatch("addWuDaoSkill")]
        [HarmonyPrefix]
        public static bool Prefix_WuDaoMag_addWuDaoSkill(WuDaoMag __instance, int WuDaoType, int type)
        {
            switch (type)
            {
                case 2601:
                    {
                        Tools.instance.getPlayer()._xinjin += 30;
                        UIPopTip.Inst.Pop("心境增加30");
                        return true;
                    }
                case 2622:
                    {
                        Tools.instance.getPlayer()._xinjin += 500;
                        UIPopTip.Inst.Pop("心境增加500");
                        return true;
                    }
                default:
                    {
                        return true;
                    }
            }
        }

    }
}
