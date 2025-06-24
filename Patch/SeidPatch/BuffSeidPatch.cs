using DebuggingEssentials;
using HarmonyLib;
using KBEngine;
using SkySwordKill.Next.DialogSystem;
using System;
using System.Collections.Generic;
using System.Text;
using top.Isteyft.MCS.IsTools;
using top.Isteyft.MCS.IsTools.Util;

namespace top.Isteyft.MCS.IsTools.Patch.SeidPatch
{
    [HarmonyPatch(typeof(Buff))]
    public class BuffSeidPatch
    {
        [HarmonyPrefix]
        [HarmonyPatch("loopRealizeSeid")]
        public static bool Prefix_loopRealizeSeid_AddSeid(
            int seid,
            Entity _avatar,
            List<int> buffInfo,
            List<int> flag,
            Buff __instance)
        {
            var avatar = (Avatar)_avatar;

            switch (seid)
            {
                case 360:
                    ListRealizeSeid360(seid, avatar, flag, __instance);
                    return false;
                case 361:
                    ListRealizeSeid361(seid, avatar, __instance);
                    return false;
                case 362:
                    ListRealizeSeid362(seid, avatar, __instance);
                    return false;
                case 363:
                    ListRealizeSeid363(seid, avatar, flag, __instance);
                    return false;
                case 364:
                    ListRealizeSeid364(seid, avatar, buffInfo, flag, __instance);
                    return false;
                case 365:
                    ListRealizeSeid365(seid, avatar, buffInfo, flag, __instance);
                    return false;
                case 421:
                    ListRealizeSeid365(seid, avatar, buffInfo, flag, __instance);
                    return false;
                default:
                    return true;
            }
        }

        private static readonly Dictionary<int, int> _accumulatedDamage = new Dictionary<int, int>();

        // <summary>
        /// SEID 360 修改实现：随机从buff数组中获得相应的buff数量
        /// </summary>
        private static void ListRealizeSeid360(int seid, Avatar avatar, IReadOnlyList<int> flag, Buff instance)
        {
            // 从配置获取参数
            List<int> buffIds = instance.getSeidJson(seid).GetFieldList("value1");    // Buff ID列表
            List<int> buffCounts = instance.getSeidJson(seid).GetFieldList("value2"); // Buff层数列表
            // 参数校验
            if (buffIds.Count == 0 || buffCounts.Count == 0 || buffIds.Count != buffCounts.Count)
            {
                return;
            }
            // 创建随机数生成器
            System.Random random = new System.Random();
            // 随机选择一个buff索引
            int randomIndex = random.Next(0, buffIds.Count);
            // 应用随机选择的buff
            avatar.spell.addBuff(buffIds[randomIndex], buffCounts[randomIndex]);
        }
        private static void ListRealizeSeid361(int seid, Avatar avatar, Buff instance)
        {
            int i = instance.getSeidJson(seid)["value1"].I;
            RoundManager.instance.removeCard(avatar, avatar.crystal[i], i);
        }
        private static void ListRealizeSeid362(int seid, Avatar avatar, Buff instance)
        {
            JSONObject seidJson = instance.getSeidJson(seid);
            int i = seidJson["value1"].I;
            int i2 = seidJson["value2"].I;
            RoundManager.instance.removeCard(avatar, i, i2);
        }
        private static void ListRealizeSeid363(int seid, Avatar avatar, IReadOnlyList<int> flag, Buff instance)
        {
            // 从配置获取参数
            int buffId1 = instance.getSeidJson(seid).GetFieldInt("value1");    // Buff ID列表
            List<int> buffList1 = instance.getSeidJson(seid).GetFieldList("value2"); // Buff层数列表
            List<int> buffCounts1 = instance.getSeidJson(seid).GetFieldList("value3"); // Buff层数列表
            int buffId2 = instance.getSeidJson(seid).GetFieldInt("value4");    // Buff ID列表
            List<int> buffList2 = instance.getSeidJson(seid).GetFieldList("value5"); // Buff层数列表
            List<int> buffCounts2 = instance.getSeidJson(seid).GetFieldList("value6"); // Buff层数列表
            BuffMag buffMag = avatar.buffmag;
            // 参数校验
            if (buffMag.HasBuff(buffId1))
            {
                for (int i = 0; i < buffList1.Count; i++)
                {
                    avatar.spell.addBuff(buffList1[i], buffCounts1[i]);
                }
            }
            else if (buffMag.HasBuff(buffId2)) 
            {
                for (int i = 0; i < buffList2.Count; i++)
                {
                    avatar.spell.addBuff(buffList2[i], buffCounts2[i]);
                }
            }
        }
        /// <summary>
        /// SEID 364 拥有全部bufflist1后获得bufflist2
        /// </summary>
        private static void ListRealizeSeid364(int seid, Avatar avatar, List<int> buffInfo, IReadOnlyList<int> flag, Buff instance)
        {
            // 从配置获取参数
            List<int> buffList1 = instance.getSeidJson(seid).GetFieldList("value1"); // 需要检查的Buff列表
            List<int> buffCounts1 = instance.getSeidJson(seid).GetFieldList("value2"); // Buff层数列表
            List<int> buffList2 = instance.getSeidJson(seid).GetFieldList("value3"); // 全部满足后获得的Buff列表
            List<int> buffCounts2 = instance.getSeidJson(seid).GetFieldList("value4"); // Buff层数列表

            BuffMag buffMag = avatar.buffmag;

            // 检查是否拥有全部buffList1中的buff
            bool hasAllBuffs = true;
            List<int> missingBuffs = new List<int>();
            List<int> missingBuffCounts = new List<int>();

            for (int i = 0; i < buffList1.Count; i++)
            {
                if (!buffMag.HasBuff(buffList1[i]))
                {
                    hasAllBuffs = false;
                    missingBuffs.Add(buffList1[i]);
                    missingBuffCounts.Add(buffCounts1[i]);
                }
            }

            if (!hasAllBuffs)
            {
                // 随机获取一个缺失的buff
                if (missingBuffs.Count > 0)
                {
                    int randomIndex = UnityEngine.Random.Range(0, missingBuffs.Count);
                    avatar.spell.addBuff(missingBuffs[randomIndex], missingBuffCounts[randomIndex] * buffInfo[1]);
                }
            }
            else
            {
                // 拥有全部buffList1，添加所有buffList2中的buff
                for (int i = 0; i < buffList2.Count; i++)
                {
                    avatar.spell.addBuff(buffList2[i], buffCounts2[i]);
                }
            }
        }
        private static void ListRealizeSeid365(int seid, Avatar avatar, List<int> buffInfo, IReadOnlyList<int> flag, Buff instance)
        {
            string str = instance.getSeidJson(seid)["value1"].Str;
            DialogAnalysis.StartTestDialogEvent(str, null);
        }
    }
}