using System.Collections.Generic;
using RimWorld;
using Verse;

namespace CruesoesScenarios.Health;

// Removes every harmful health condition from starting colonists; gene-linked chemical dependencies stay.
public class ScenPart_HealthyStart : ScenPart
{
    private static readonly List<Hediff> TmpHediffs = new List<Hediff>();

    public override void Notify_PawnGenerated(Pawn pawn, PawnGenerationContext context, bool redressed)
    {
        if (context != PawnGenerationContext.PlayerStarter || pawn.health == null)
        {
            return;
        }

        List<Hediff> hediffs = pawn.health.hediffSet.hediffs;
        TmpHediffs.Clear();
        TmpHediffs.AddRange(hediffs);
        foreach (Hediff hediff in TmpHediffs)
        {
            if (!hediff.def.isBad || hediff is Hediff_ChemicalDependency || !hediffs.Contains(hediff))
            {
                continue;
            }

            if (hediff is Hediff_MissingPart && hediff.Part != null)
            {
                pawn.health.RestorePart(hediff.Part);
            }
            else
            {
                pawn.health.RemoveHediff(hediff);
            }
        }

        TmpHediffs.Clear();
    }
}
