using System.Collections.Generic;
using RimWorld;
using Verse;

namespace CruesoesScenarios.Relations;

// Candidate slots alternate man and woman; starting people have no family, and at game start the first man and woman chosen are married.
public class ScenPart_StartingCouple : ScenPart
{
    private static readonly PawnRelationDef[] LoveRelations =
    {
        PawnRelationDefOf.Spouse,
        PawnRelationDefOf.Fiance,
        PawnRelationDefOf.Lover,
    };

    public override bool AllowPlayerStartingPawn(Pawn pawn, bool tryingToRedress, PawnGenerationRequest req)
    {
        if (Current.ProgramState != ProgramState.Entry || Find.GameInitData == null)
        {
            return true;
        }

        List<Pawn> pawns = Find.GameInitData.startingAndOptionalPawns;
        int slot = pawns.IndexOf(null!);
        if (slot < 0)
        {
            slot = pawns.Count;
        }

        return pawn.gender == (slot % 2 == 0 ? Gender.Male : Gender.Female);
    }

    public override void Notify_PawnGenerated(Pawn pawn, PawnGenerationContext context, bool redressed)
    {
        if (context != PawnGenerationContext.PlayerStarter || pawn.relations == null
            || Current.ProgramState != ProgramState.Entry || Find.GameInitData == null || Find.World == null)
        {
            return;
        }

        PawnUtility.DestroyStartingColonistFamily(pawn);
        pawn.relations.ClearAllRelations();
    }

    public override void PostGameStart()
    {
        GameInitData? initData = Find.GameInitData;
        if (initData == null)
        {
            return;
        }

        Pawn? man = null;
        Pawn? woman = null;
        int count = initData.startingPawnCount < 0 ? initData.startingAndOptionalPawns.Count : initData.startingPawnCount;
        for (int i = 0; i < count && i < initData.startingAndOptionalPawns.Count; i++)
        {
            Pawn pawn = initData.startingAndOptionalPawns[i];
            if (pawn?.relations == null || pawn.Dead)
            {
                continue;
            }

            if (man == null && pawn.gender == Gender.Male)
            {
                man = pawn;
            }
            else if (woman == null && pawn.gender == Gender.Female)
            {
                woman = pawn;
            }
        }

        if (man == null || woman == null)
        {
            return;
        }

        RemoveLoveRelations(man);
        RemoveLoveRelations(woman);
        man.relations.AddDirectRelation(PawnRelationDefOf.Spouse, woman);
        SpouseRelationUtility.ChangeNameAfterMarriage(man, woman, SpouseRelationUtility.Roll_NameChangeOnMarriage(woman));
    }

    private static void RemoveLoveRelations(Pawn pawn)
    {
        foreach (PawnRelationDef def in LoveRelations)
        {
            Pawn? other;
            while ((other = pawn.relations.GetFirstDirectRelationPawn(def)) != null)
            {
                pawn.relations.RemoveDirectRelation(def, other);
            }
        }
    }
}
