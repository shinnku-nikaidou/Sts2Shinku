using System.Collections.Generic;
using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace Sts2Shinku.Sts2ShinkuCode.Patches;

[HarmonyPatch(typeof(CardModel), "PortraitPath", MethodType.Getter)]
public static class CardPortraitReplacePatch
{
    private static readonly Dictionary<System.Type, string> Replacements = new()
    {
        [typeof(BeaconOfHope)] = "res://Sts2Shinku/resources/images/beacon_of_hope.png",
        [typeof(StrikeIronclad)] = "res://Sts2Shinku/resources/images/strike.png",
        [typeof(StrikeSilent)] = "res://Sts2Shinku/resources/images/strike.png",
        [typeof(StrikeDefect)] = "res://Sts2Shinku/resources/images/strike.png",
        [typeof(StrikeRegent)] = "res://Sts2Shinku/resources/images/strike.png",
        [typeof(StrikeNecrobinder)] = "res://Sts2Shinku/resources/images/strike.png",
    };

    public static void Postfix(CardModel __instance, ref string __result)
    {
        if (Replacements.TryGetValue(__instance.GetType(), out var path))
        {
            __result = path;
        }
    }
}
