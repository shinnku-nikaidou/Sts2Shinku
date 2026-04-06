using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;

namespace Sts2Shinku.Sts2ShinkuCode.Patches;

[HarmonyPatch(typeof(CardModel), "PortraitPath", MethodType.Getter)]
public static class BeaconOfHopePortraitPatch
{
    public static void Postfix(CardModel __instance, ref string __result)
    {
        if (__instance is BeaconOfHope)
        {
            __result = "res://Sts2Shinku/resources/images/beacon_of_hope.png";
        }
    }
}
