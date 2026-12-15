using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace SamhainXenotypeHH;

public enum SamhainMaskedCategory { Violated, Compromised, Threatened, Anonymous, CompletelyAnonymous }

public class Need_SamhainMasked : Need
{
    public Need_SamhainMasked(Pawn pawn) : base(pawn) { }

    public SamhainMaskedCategory Category => 
                CurLevel < 0.1f ? SamhainMaskedCategory.Violated : 
                CurLevel < 0.2f ? SamhainMaskedCategory.Compromised : 
                CurLevel < 0.3f ? SamhainMaskedCategory.Threatened : 
                CurLevel < 0.75f ? SamhainMaskedCategory.Anonymous : 
                SamhainMaskedCategory.CompletelyAnonymous;

    public override bool ShowOnNeedList => pawn?.genes?.EnablesNeed(def) == true && SamhainXenotypeHHMod.ActiveSettings?.MaskedNeedEnabled != false;

    public override void NeedInterval()
    {
        SamhainXenotypeHHSettings? settings = SamhainXenotypeHHMod.ActiveSettings;
        if (settings?.MaskedNeedEnabled == false || IsFrozen || pawn?.apparel?.WornApparel == null) return;
        bool covered = false;
        List<Apparel> apparel = pawn.apparel.WornApparel;
        for (int i = 0; i < apparel.Count; i++)
            if (apparel[i].def.apparel.bodyPartGroups.Contains(BodyPartGroupDefOf.FullHead)) { covered = true; break; }
        float risePerHour = settings?.MaskedRisePerHour ?? def.seekerRisePerHour;
        float fallPerHour = settings?.MaskedFallPerHour ?? def.seekerFallPerHour;
        CurLevel += (covered ? risePerHour : -fallPerHour) / 250f;
    }
}

public class ThoughtWorker_SamhainNeedMasked : ThoughtWorker
{
    protected override ThoughtState CurrentStateInternal(Pawn pawn)
    {
        if (SamhainXenotypeHHMod.ActiveSettings?.MaskedNeedEnabled == false)
            return ThoughtState.Inactive;
        Need_SamhainMasked need = pawn?.needs?.TryGetNeed<Need_SamhainMasked>();
        if (need == null || pawn?.genes?.EnablesNeed(need.def) != true)
            return ThoughtState.Inactive;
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
