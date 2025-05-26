using HarmonyLib;
using KBEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using top.Isteyft.MCS.IsTools;

namespace top.Isteyft.MCS.IsTools.Patch
{
    [HarmonyPatch(typeof(YSJSONHelper), "InitJSONClassData")]
    internal class JsonDataPatch
    {
        [HarmonyPrefix]
        private static void PrefixMethod()
        {
            //给东石谷拍卖变成12格
            jsonData.instance.PaiMaiBiao["1"].SetField("ItemNum", 12);
            //Main.Instance.Log(jsonData.instance.PaiMaiBiao.ToString());
        }

    }
}
