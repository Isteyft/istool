using HarmonyLib;
using KBEngine;
using SkySwordKill.Next.DialogSystem;
using System.Collections.Generic;


namespace top.Isteyft.MCS.IsTools.Patch.SeidPatch
{
    [HarmonyPatch(typeof(GUIPackage.Skill))]
    internal class SkillSeidPatch
    {
        [HarmonyPrefix]
        [HarmonyPatch("realizeSeid")]
        public static bool Prefix_realizeSeid_AddSeid(GUIPackage.Skill __instance, int seid, Entity _attaker, List<int> damage, Entity _receiver, int type)
        {
            Avatar attaker = (Avatar)_attaker;
            Avatar receiver = (Avatar)_receiver;
            switch (seid)
            {
                case 360:
                    realizeSeid360(__instance, seid, attaker, damage, receiver);
                    return false;
                case 361:
                    realizeSeid361(__instance, seid, attaker, damage, receiver);
                    return false;
                case 362:
                    realizeSeid362(__instance, seid, attaker, damage, receiver);
                    return false;
                case 363:
                    realizeSeid363(__instance, seid, attaker, damage, receiver);
                    return false;
                default:
                    return true;
            }
        }
        private static void realizeSeid360(GUIPackage.Skill __instance, int seid, Avatar attaker, List<int> damage, Avatar receiver)
        {
            // 获取seid对应的JSON配置
            JSONObject seidJson = __instance.getSeidJson(seid);

            // 获取三个配置数组
            JSONObject buffIds = seidJson["value1"];         // buff ID数组
            JSONObject requiredLayers = seidJson["value2"]; // 每多少层触发一次 (Y)
            JSONObject damageAdds = seidJson["value3"];     // 每次触发增加的伤害 (Z)

            // 初始总伤害
            int totalDamage = damage[0];

            // 确保三个数组长度一致
            if (buffIds.Count != requiredLayers.Count || buffIds.Count != damageAdds.Count)
            {
                IsToolsMain.Error($"配置数组长度不一致！buffIds:{buffIds.Count}, requiredLayers:{requiredLayers.Count}, damageAdds:{damageAdds.Count}");
                return;
            }

            // 遍历每个buff配置
            for (int i = 0; i < buffIds.Count; i++)
            {
                // 获取当前配置项
                int buffId = buffIds[i].I;
                int triggerLayer = requiredLayers[i].I;  // 每Y层触发一次
                int damageAdd = damageAdds[i].I;        // 每次增加Z伤害

                // 获取攻击者当前buff总层数
                int currentLayer = attaker.buffmag.GetBuffSum(buffId);

                // 计算可以触发多少次 (currentLayer / Y)
                int triggerTimes = currentLayer / triggerLayer;

                if (triggerTimes > 0)
                {
                    // 增加总伤害 = 触发次数 × 每次增加的伤害
                    totalDamage += triggerTimes * damageAdd;

                    IsToolsMain.Log($"buff效果触发: ID={buffId}, 当前层数={currentLayer}, " +
                                       $"每{triggerLayer}层增加{damageAdd}伤害, 触发{triggerTimes}次, " +
                                       $"总增加{triggerTimes * damageAdd}伤害");
                }
            }

            // 更新最终伤害值
            damage[0] = totalDamage;
        }
        private static void realizeSeid361(GUIPackage.Skill __instance, int seid, Avatar attaker, List<int> damage, Avatar receiver)
        {
            // 获取seid对应的JSON配置
            JSONObject seidJson = __instance.getSeidJson(seid);

            // 获取三个配置数组
            JSONObject buffIds = seidJson["value1"];         // buff ID数组
            JSONObject requiredLayers = seidJson["value2"]; // 每多少层触发一次 (Y)
            JSONObject damageAdds = seidJson["value3"];    // 每次触发增加的伤害 (Z)

            // 初始总伤害
            int totalDamage = damage[0];

            // 确保三个数组长度一致
            if (buffIds.Count != requiredLayers.Count || buffIds.Count != damageAdds.Count)
            {
                IsToolsMain.Error($"配置数组长度不一致！buffIds:{buffIds.Count}, requiredLayers:{requiredLayers.Count}, damageAdds:{damageAdds.Count}");
                return;
            }

            // 遍历每个buff配置
            for (int i = 0; i < buffIds.Count; i++)
            {
                // 获取当前配置项
                int buffId = buffIds[i].I;
                int triggerLayer = requiredLayers[i].I;  // 每Y层触发一次
                int damageAdd = damageAdds[i].I;        // 每次增加Z伤害

                // 获取攻击者当前buff总层数
                int currentLayer = attaker.buffmag.GetBuffSum(buffId);

                // 计算可以触发多少次 (currentLayer / Y)
                int triggerTimes = currentLayer / triggerLayer;

                if (triggerTimes > 0)
                {
                    // 增加总伤害
                    totalDamage += triggerTimes * damageAdd;

                    // 消耗总层数 (triggerTimes * Y)
                    int totalConsume = triggerTimes * triggerLayer;

                    // 获取所有该buff的实例
                    List<List<int>> buffInstances = attaker.buffmag.getBuffByID(buffId);

                    // 从最新的buff开始消耗
                    int remainingToConsume = totalConsume;
                    for (int j = buffInstances.Count - 1; j >= 0 && remainingToConsume > 0; j--)
                    {
                        List<int> buffInstance = buffInstances[j];
                        int buffRounds = buffInstance[1]; // 剩余回合数

                        if (buffRounds >= remainingToConsume)
                        {
                            // 消耗部分层数
                            buffInstance[1] -= remainingToConsume;
                            remainingToConsume = 0;

                            // 如果回合数减到0，移除buff
                            if (buffInstance[1] <= 0)
                            {
                                attaker.spell.removeBuff(buffInstance);
                            }
                        }
                        else
                        {
                            // 消耗整个buff实例
                            remainingToConsume -= buffRounds;
                            attaker.spell.removeBuff(buffInstance);
                        }
                    }

                    IsToolsMain.Log($"buff效果触发: ID={buffId}, 当前层数={currentLayer}, 每{triggerLayer}层增加{damageAdd}伤害, 触发{triggerTimes}次, 总消耗{totalConsume}层");
                }
            }

            // 更新最终伤害值
            damage[0] = totalDamage;
        }
        private static void realizeSeid362(GUIPackage.Skill __instance, int seid, Avatar attaker, List<int> damage, Avatar receiver)
        {
            // 获取技能配置中的value1值
            int value1 = __instance.getSeidJson(seid)["value1"].I;

            // 计算原始伤害
            int originalDamage = damage[0];

            // 计算加成伤害：value1/100 * 原始伤害（使用浮点运算避免整数除法问题）
            float damageMultiplier = value1 / 100f;
            int bonusDamage = (int)(originalDamage * damageMultiplier);

            // 计算最终伤害
            int totalDamage = originalDamage + bonusDamage;

            // 更新伤害值
            damage[0] = totalDamage;
        }

        private static void realizeSeid363(GUIPackage.Skill __instance, int seid, Avatar attaker, List<int> damage, Avatar receiver)
        {
            // 获取技能配置中的value1值
            string str = __instance.getSeidJson(seid)["value1"].Str;
            DialogAnalysis.StartTestDialogEvent(str, null);

        }
    }
}
