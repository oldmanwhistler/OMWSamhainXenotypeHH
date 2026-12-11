using RimWorld;
using Verse;

namespace SamhainXenotypeHH;

[StaticConstructorOnStartup]
public static class SamhainFullHeadFilter
{
    static SamhainFullHeadFilter()
    {
        ThingCategoryDef? fullHeadCategory = DefDatabase<ThingCategoryDef>.GetNamedSilentFail("OMW_FullHeadApparel");
        if (fullHeadCategory == null)
            return;

        foreach (ThingDef thingDef in DefDatabase<ThingDef>.AllDefsListForReading)
        {
            if (!thingDef.IsApparel || !CoversFullHead(thingDef) || fullHeadCategory.childThingDefs.Contains(thingDef))
                continue;

            fullHeadCategory.childThingDefs.Add(thingDef);
        }

        fullHeadCategory.ResolveReferences();
    }

    private static bool CoversFullHead(ThingDef thingDef)
    {
        if (thingDef.apparel?.bodyPartGroups == null)
            return false;

        foreach (BodyPartGroupDef group in thingDef.apparel.bodyPartGroups)
        {
            if (group.defName == "FullHead")
                return true;
        }
        return false;
    }
}
