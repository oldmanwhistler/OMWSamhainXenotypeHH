using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace SamhainXenotypeHH;

public enum SamhainMaskedCategory { Violated, Compromised, Threatened, Anonymous, CompletelyAnonymous }

public class Need_SamhainMasked : Need
{
    public Need_SamhainMasked(Pawn pawn) : base(pawn) { }

    public SamhainMaskedCategory Category => CurLevel < 0.1f ? SamhainMaskedCategory.Violated : CurLevel < 0.2f ? SamhainMaskedCategory.Compromised : CurLevel < 0.3f ? SamhainMaskedCategory.Threatened : CurLevel < 0.7f ? SamhainMaskedCategory.Anonymous : SamhainMaskedCategory.CompletelyAnonymous;

    public override bool ShowOnNeedList => pawn?.genes?.EnablesNeed(def) == true;

    public override void NeedInterval()
    {
        if (IsFrozen || pawn?.apparel?.WornApparel == null) return;
        bool covered = false;
        List<Apparel> apparel = pawn.apparel.WornApparel;
        for (int i = 0; i < apparel.Count; i++)
            if (apparel[i].def.apparel.bodyPartGroups.Contains(BodyPartGroupDefOf.FullHead)) { covered = true; break; }
        CurLevel += (covered ? def.seekerRisePerHour : -def.seekerFallPerHour) / 250f;
    }
}

public class ThoughtWorker_SamhainNeedMasked : ThoughtWorker
{
    protected override ThoughtState CurrentStateInternal(Pawn pawn)
    {
        if (pawn?.ideo?.Ideo?.HasPrecept(DefDatabase<PreceptDef>.GetNamedSilentFail("VME_Masked_Required")) == true)
            return ThoughtState.Inactive;
        Need_SamhainMasked need = pawn?.needs?.TryGetNeed<Need_SamhainMasked>();
        if (need == null) return ThoughtState.Inactive;
        return need.Category switch
        {
            SamhainMaskedCategory.Violated => ThoughtState.ActiveAtStage(0),
            SamhainMaskedCategory.Compromised => ThoughtState.ActiveAtStage(1),
            SamhainMaskedCategory.Threatened => ThoughtState.ActiveAtStage(2),
            SamhainMaskedCategory.CompletelyAnonymous => ThoughtState.ActiveAtStage(3),
            _ => ThoughtState.Inactive
        };
    }
}
