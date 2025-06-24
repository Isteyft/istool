using DebuggingEssentials;
using Google.Protobuf.WellKnownTypes;
using GUIPackage;
using HarmonyLib;
using KBEngine;
using PaiMai;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace top.Isteyft.MCS.IsTools.Patch.SeidPatch
{
    [HarmonyPatch(typeof(StaticSkill))]
    internal class StaticSkillSeidPatch
    {
        [HarmonyPrefix]
        [HarmonyPatch("realizeSeid")]
        public static bool Prefix(StaticSkill __instance, int seid, List<int> flag, Entity _attaker, Entity _receiver, int type) 
        { 
            Avatar avatar = (Avatar)_attaker;
            Avatar receiver = (Avatar)_receiver;
            switch (seid)
            {
                case 40:
                    RealizeSeid360(__instance, seid, avatar);
                    return false;
                case 41:
                    RealizeSeid361(__instance, seid, avatar);
                    return false;
                case 360:
                    RealizeSeid360(__instance, seid, avatar);
                    return false;
                case 361:
                    RealizeSeid361(__instance, seid, avatar);
                    return false;
                default:
                    return true;
            }
        }
        private static void RealizeSeid360(StaticSkill __instance, int seid, Avatar avatar)
        {
            JSONObject seidJson = __instance.getSeidJson(seid);
            JSONObject jsonobject = seidJson["value1"];
            JSONObject jsonobject2 = seidJson["value2"];
            JSONObject jsonobject3 = seidJson["value3"];
            JSONObject jsonobject4 = seidJson["value4"];
            for (int i = 0; i < jsonobject.Count; i++)
            {
                avatar.spell.addDBuff(jsonobject[i].I, jsonobject2[i].I);
            }
            for (int j = 0; j < jsonobject3.Count; j++)
            {
                avatar.OtherAvatar.spell.addDBuff(jsonobject3[j].I, jsonobject4[j].I);
            }
        }

        private static void RealizeSeid361(StaticSkill __instance, int seid, Avatar avatar)
        {
            JSONObject seidJson = __instance.getSeidJson(seid);
            __instance.resetSeidFlag(seid, avatar);
            int i = seidJson["value1"].I;
            bool flag = !avatar.isPlayer();
            if (flag)
            {
                avatar.setHP(avatar.HP + avatar.HP * (i / 100));
            }
        }
    }
}
