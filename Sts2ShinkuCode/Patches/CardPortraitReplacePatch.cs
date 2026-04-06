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
        [typeof(DemonForm)] = "res://Sts2Shinku/resources/images/demon_form.png",
        [typeof(WraithForm)] = "res://Sts2Shinku/resources/images/wraith_form.png",
        [typeof(StrikeIronclad)] = "res://Sts2Shinku/resources/images/strike.png",
        [typeof(StrikeSilent)] = "res://Sts2Shinku/resources/images/strike.png",
        [typeof(StrikeDefect)] = "res://Sts2Shinku/resources/images/strike.png",
        [typeof(StrikeRegent)] = "res://Sts2Shinku/resources/images/strike.png",
        [typeof(StrikeNecrobinder)] = "res://Sts2Shinku/resources/images/strike.png",
        [typeof(DefendIronclad)] = "res://Sts2Shinku/resources/images/defence.png",
        [typeof(DefendSilent)] = "res://Sts2Shinku/resources/images/defence.png",
        [typeof(DefendDefect)] = "res://Sts2Shinku/resources/images/defence.png",
        [typeof(DefendRegent)] = "res://Sts2Shinku/resources/images/defence.png",
        [typeof(DefendNecrobinder)] = "res://Sts2Shinku/resources/images/defence.png",
        [typeof(Slimed)] = "res://Sts2Shinku/resources/images/slimed.png",
        [typeof(Dazed)] = "res://Sts2Shinku/resources/images/dazed.png",
        [typeof(AscendersBane)] = "res://Sts2Shinku/resources/images/ascenders_bane.png",
        [typeof(Doubt)] = "res://Sts2Shinku/resources/images/doubt.png",
        [typeof(Regret)] = "res://Sts2Shinku/resources/images/regret.png",
        [typeof(Enthralled)] = "res://Sts2Shinku/resources/images/enthralled.png",
        [typeof(Greed)] = "res://Sts2Shinku/resources/images/greed.png",
        [typeof(PoorSleep)] = "res://Sts2Shinku/resources/images/poor_sleep.png",
        [typeof(Writhe)] = "res://Sts2Shinku/resources/images/writhe.png",
        [typeof(CrashLanding)] = "res://Sts2Shinku/resources/images/crash_landing.png",
        [typeof(Burn)] = "res://Sts2Shinku/resources/images/burn.png",
        [typeof(NeowsFury)] = "res://Sts2Shinku/resources/images/neows_fury.png",
        [typeof(Shame)] = "res://Sts2Shinku/resources/images/shame.png",
        [typeof(Turbo)] = "res://Sts2Shinku/resources/images/turbo.png",
        [typeof(Apotheosis)] = "res://Sts2Shinku/resources/images/apotheosis.png",
        [typeof(Apparition)] = "res://Sts2Shinku/resources/images/apparition.png",
        [typeof(Disintegration)] = "res://Sts2Shinku/resources/images/disintegration.png",
        [typeof(MindRot)] = "res://Sts2Shinku/resources/images/mind_rot.png",
        [typeof(Quadcast)] = "res://Sts2Shinku/resources/images/quadcast.png",
    };

    public static void Postfix(CardModel __instance, ref string __result)
    {
        if (Replacements.TryGetValue(__instance.GetType(), out var path))
        {
            __result = path;
        }
    }
}
