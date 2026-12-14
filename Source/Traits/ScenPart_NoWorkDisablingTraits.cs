using System.Collections.Generic;
using RimWorld;
using Verse;

namespace CruesoesScenarios.Traits;

public class ScenPart_NoWorkDisablingTraits : ScenPart
{
    public override bool AllowPlayerStartingPawn(Pawn pawn, bool tryingToRedress, PawnGenerationRequest req)
    {
        List<Trait>? traits = pawn.story?.traits?.allTraits;
        if (traits == null)
        {
            return true;
        }

        foreach (Trait trait in traits)
        {
            if (!trait.Suppressed && trait.GetDisabledWorkTypes().Count > 0)
            {
                return false;
            }
        }

        return true;
    }
}
