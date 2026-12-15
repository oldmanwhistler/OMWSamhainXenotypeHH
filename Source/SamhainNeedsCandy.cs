using HarmonyLib;
using RimWorld;
using Verse;

namespace SamhainXenotypeHH;

public enum SamhainCandyCategory { Deprived, Craving, Wanting, Satisfied, VerySatisfied, Humming }

public class Need_SamhainCandy : Need
{
    public Need_SamhainCandy(Pawn pawn) : base(pawn) { }

    public SamhainCandyCategory Category => 
            CurLevel < 0.1f ? SamhainCandyCategory.Deprived : 
            CurLevel < 0.2f ? SamhainCandyCategory.Craving : 
            CurLevel < 0.35f ? SamhainCandyCategory.Wanting : 
            CurLevel < 0.7f ? SamhainCandyCategory.Satisfied : 
            CurLevel < 0.85f ? SamhainCandyCategory.VerySatisfied : SamhainCandyCategory.Humming;

    public override bool ShowOnNeedList => pawn?.genes?.EnablesNeed(def) == true && SamhainXenotypeHHMod.ActiveSettings?.CandyNeedEnabled != false;

    public override void NeedInterval()
    {
        SamhainXenotypeHHSettings? settings = SamhainXenotypeHHMod.ActiveSettings;
        if (!IsFrozen && settings?.CandyNeedEnabled != false)
            CurLevel -= (settings?.CandyFallPerDay ?? def.fallPerDay) / 60000f * 150f;
    }

    public void SatisfyByTreat(float amount)
    {
        CurLevel += amount;
    }
}

public class SamhainCandyIngestibleDef : Def
{
    public const float NeedGainPerDayFactor = 0.033f;

    public ThingDef? ingestible;
    public float needGainDay = 1f;

    public float NeedGain => needGainDay * NeedGainPerDayFactor;
}

public class ThoughtWorker_SamhainCandy : ThoughtWorker
{
    protected override ThoughtState CurrentStateInternal(Pawn pawn)
    {
        if (SamhainXenotypeHHMod.ActiveSettings?.CandyNeedEnabled == false)
            return ThoughtState.Inactive;
        Need_SamhainCandy need = pawn?.needs?.TryGetNeed<Need_SamhainCandy>();
        if (need == null || pawn?.genes?.EnablesNeed(need.def) != true)
            return ThoughtState.Inactive;

        return need.Category switch
        {
            SamhainCandyCategory.Deprived => ThoughtState.ActiveAtStage(0),
            SamhainCandyCategory.Craving => ThoughtState.ActiveAtStage(1),
            SamhainCandyCategory.Wanting => ThoughtState.ActiveAtStage(2),
            SamhainCandyCategory.Satisfied => ThoughtState.ActiveAtStage(3),
            SamhainCandyCategory.VerySatisfied => ThoughtState.ActiveAtStage(4),
            SamhainCandyCategory.Humming => ThoughtState.ActiveAtStage(5),
            _ => ThoughtState.Inactive
        };
    }
}

[StaticConstructorOnStartup]
public static class SamhainCandyIngestionPatch
{
    static SamhainCandyIngestionPatch()
    {
        var target = AccessTools.Method(typeof(Thing), nameof(Thing.Ingested));
        var postfix = AccessTools.Method(typeof(SamhainCandyIngestionPatch), nameof(IngestedPostfix));
        if (target != null && postfix != null)
            new Harmony("oldmanwhistler.SamhainXenotypeHH.CandyNeed").Patch(target, postfix: new HarmonyMethod(postfix));
    }

    private static void IngestedPostfix(Thing __instance, Pawn ingester)
    {
        if (__instance == null || ingester?.needs == null)
            return;

        if (SamhainXenotypeHHMod.ActiveSettings?.CandyNeedEnabled == false)
            return;

        Need_SamhainCandy need = ingester.needs.TryGetNeed<Need_SamhainCandy>();
        if (need == null)
            return;

        foreach (SamhainCandyIngestibleDef ingestibleDef in DefDatabase<SamhainCandyIngestibleDef>.AllDefsListForReading)
        {
            if (ingestibleDef.ingestible == __instance.def)
            {
                need.SatisfyByTreat(ingestibleDef.NeedGain);
                return;
            }
        }
    }
}
