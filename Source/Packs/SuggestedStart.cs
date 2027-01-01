using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace CruesoesScenarios.Packs;

// Found again each time the scenario page opens, since changing language reloads every def.
public static class SuggestedStart
{
    private static readonly Color Gold = new(1f, 0.851f, 0.471f);

    private static Scenario? scenario;
    private static string label = "";

    public static void Refresh()
    {
        scenario = DefDatabase<ScenarioDef>.AllDefs.FirstOrDefault(IsSuggested)?.scenario;
        label = "CruesoesScenarios_SuggestedStart".Translate();
    }

    public static IEnumerable<Scenario> First(IEnumerable<Scenario> scenarios)
    {
        return scenario == null ? scenarios : MoveToTop(scenarios, scenario);
    }

    public static void DrawHighlight(Rect rect, Scenario entry)
    {
        if (scenario == null || entry != scenario)
        {
            return;
        }
        GUI.color = Gold;
        Widgets.DrawBox(rect, 2);
        Text.Font = GameFont.Small;
        Text.Anchor = TextAnchor.UpperRight;
        Widgets.Label(rect.ContractedBy(8f, 4f), label);
        Text.Anchor = TextAnchor.UpperLeft;
        GUI.color = Color.white;
    }

    private static bool IsSuggested(ScenarioDef def)
    {
        return def.GetModExtension<SuggestedForPacks>() is { } packs
            && packs.packageIds.Any(id => ModLister.GetActiveModWithIdentifier(id, ignorePostfix: true) != null);
    }

    private static IEnumerable<Scenario> MoveToTop(IEnumerable<Scenario> scenarios, Scenario first)
    {
        yield return first;
        foreach (Scenario other in scenarios)
        {
            if (other != first)
            {
                yield return other;
            }
        }
    }
}
