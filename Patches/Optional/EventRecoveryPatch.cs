using System;
using System.Collections.Generic;
using System.Text;
using GnosiaArchipelagoRandomizer.Archipelago;
using HarmonyLib;
using System.Reflection;

namespace GnosiaArchipelagoRandomizer.Patches.Optional
{
    [HarmonyPatch]
    class EventRecoveryPatch
    {
        static MethodBase TargetMethod()
        {
            Type type = AccessTools.TypeByName("application.ResultScreen");
            return AccessTools.Method(type, "InitializeGlm");
        }

        [HarmonyPriority(Priority.Last)]
        static void Postfix(object __instance)
        {
            // Read Slot Data
            var options = ArchipelagoClient.ServerData.SlotData.Options;
            gnosia.GameData gd = Traverse.Create(__instance).Field("mydata").GetValue<gnosia.GameData>();
            switch(options?.EventRecovery)
            {
                // Skip vanilla cause the patch wouldn't be applied
                case ArchipelagoData.EventRecovery.ExperienceBonus:
                    // Calculate the bonus and apply to all characters
                    float bonus = gd.baseData.gainExp * (options?.ExpMultiplier ?? 1) / 500_000f;
                    for (int i = 1; i < gd.chara.Count; i++)
                    {
                        var character = gd.chara[i];
                        if (character.scenarioRes + bonus > 1f)
                        {
                            character.scenarioRes = 1f;
                        }
                        else
                        {
                            character.scenarioRes += bonus;
                        }
                        gd.chara[i] = character;
                    }
                    break;
                case ArchipelagoData.EventRecovery.AlwaysFull:
                    // Set all scenarioRes to 1 (maximum)
                    for (int i = 1; i < gd.chara.Count; i++)
                    {
                        var character = gd.chara[i];
                        character.scenarioRes = 1f;
                        gd.chara[i] = character;
                    }
                    break;
                case null:
                    Plugin.BepinLogger.LogError("Missing 'Event Recovery' yaml option value. Treating as ExperienceBonus");
                    goto case ArchipelagoData.EventRecovery.ExperienceBonus;
                default:
                    Plugin.BepinLogger.LogError("Unknown value for 'Event Recovery' yaml option. Treating as ExperienceBonus");
                    goto case ArchipelagoData.EventRecovery.ExperienceBonus;
            }
        }
    }
}
