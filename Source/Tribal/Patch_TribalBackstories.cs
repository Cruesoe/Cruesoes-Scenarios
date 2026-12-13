using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace CruesoesScenarios.Tribal;

// The game gives tribal backstories to children growing up only when the faction is PlayerTribe; marked factions count as it.
[HarmonyPatch]
public static class Patch_TribalBackstories
{
    private static readonly FieldInfo PlayerTribe = AccessTools.Field(typeof(FactionDefOf), nameof(FactionDefOf.PlayerTribe));
    private static readonly MethodInfo AsTribeMethod = AccessTools.Method(typeof(Patch_TribalBackstories), nameof(AsTribe));

    private static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(LifeStageWorker_HumanlikeChild), nameof(LifeStageWorker_HumanlikeChild.Notify_LifeStageStarted));
        yield return AccessTools.Method(typeof(LifeStageWorker_HumanlikeAdult), nameof(LifeStageWorker_HumanlikeAdult.Notify_LifeStageStarted));
        yield return AccessTools.Method(typeof(PawnBioAndNameGenerator), "GetBackstoryCategoryFiltersFor");
    }

    private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, MethodBase original)
    {
        int found = 0;
        foreach (CodeInstruction instruction in instructions)
        {
            if (instruction.LoadsField(PlayerTribe))
            {
                yield return new CodeInstruction(OpCodes.Call, AsTribeMethod).MoveLabelsFrom(instruction);
                found++;
            }
            yield return instruction;
        }
        if (found == 0)
        {
            Log.Warning($"[Cruesoe's Scenarios] No tribe check found in {original.DeclaringType?.Name}.{original.Name}; children in tribal scenarios may get colonist backstories.");
        }
    }

    // Runs on the faction compared with PlayerTribe, just before that comparison.
    public static FactionDef? AsTribe(FactionDef? faction)
    {
        return faction != null && faction.HasModExtension<TribalPlayerFaction>() ? FactionDefOf.PlayerTribe : faction;
    }
}
