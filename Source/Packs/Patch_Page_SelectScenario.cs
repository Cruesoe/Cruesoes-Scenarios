using HarmonyLib;
using RimWorld;
using UnityEngine;

namespace CruesoesScenarios.Packs;

[HarmonyPatch(typeof(Page_SelectScenario))]
public static class Patch_Page_SelectScenario
{
    [HarmonyPrefix]
    [HarmonyPatch(nameof(Page_SelectScenario.PreOpen))]
    public static void PreOpen()
    {
        SuggestedStart.Refresh();
    }

    [HarmonyPostfix]
    [HarmonyPatch("DoScenarioListEntry")]
    public static void DoScenarioListEntry(Rect rect, Scenario scen)
    {
        SuggestedStart.DrawHighlight(rect, scen);
    }
}
