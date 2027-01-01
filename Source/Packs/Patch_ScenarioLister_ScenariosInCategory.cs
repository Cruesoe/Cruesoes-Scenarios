using System.Collections.Generic;
using HarmonyLib;
using RimWorld;

namespace CruesoesScenarios.Packs;

// The page selects the first scenario listed here when it opens, so the suggested start is also preselected.
[HarmonyPatch(typeof(ScenarioLister), nameof(ScenarioLister.ScenariosInCategory))]
public static class Patch_ScenarioLister_ScenariosInCategory
{
    public static void Postfix(ScenarioCategory cat, ref IEnumerable<Scenario> __result)
    {
        if (cat == ScenarioCategory.FromDef)
        {
            __result = SuggestedStart.First(__result);
        }
    }
}
