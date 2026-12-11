using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace SamhainXenotypeHH;

[StaticConstructorOnStartup]
public static class SamhainApparelPolicies
{
    private static readonly Harmony HarmonyInstance = new("oldmanwhistler.SamhainXenotypeHH.ApparelPolicies");

    static SamhainApparelPolicies()
    {
        HarmonyInstance.Patch(
            AccessTools.Constructor(typeof(OutfitDatabase), Type.EmptyTypes),
            postfix: new HarmonyMethod(typeof(SamhainApparelPolicies), nameof(OutfitDatabaseConstructorPostfix)));
        HarmonyInstance.Patch(
            AccessTools.Method(typeof(OutfitDatabase), nameof(OutfitDatabase.ExposeData)),
            postfix: new HarmonyMethod(typeof(SamhainApparelPolicies), nameof(OutfitDatabaseExposeDataPostfix)));
    }

    private static void OutfitDatabaseConstructorPostfix(OutfitDatabase __instance)
    {
        EnsureSamhainPolicies(__instance);
    }

    private static void OutfitDatabaseExposeDataPostfix(OutfitDatabase __instance)
    {
        if (Scribe.mode == LoadSaveMode.PostLoadInit)
        {
            EnsureSamhainPolicies(__instance);
            ResetSamhainPolicies(__instance);
        }
    }

    private static void EnsureSamhainPolicies(OutfitDatabase database)
    {
        EnsurePolicy(database, "OutfitWorker", "OMW_WorkerSamhainPolicyLabel");
        EnsurePolicy(database, "OutfitSoldier", "OMW_SoldierSamhainPolicyLabel");
    }

    public static bool ResetSamhainPolicies()
    {
        OutfitDatabase? database = Current.Game?.outfitDatabase;
        if (database == null)
            return false;

        ResetSamhainPolicies(database);
        return true;
    }

    private static void ResetSamhainPolicies(OutfitDatabase database)
    {
        ResetPolicy(database, "OutfitWorker", "OMW_WorkerSamhainPolicyLabel");
        ResetPolicy(database, "OutfitSoldier", "OMW_SoldierSamhainPolicyLabel");
    }

    private static void EnsurePolicy(OutfitDatabase database, string sourcePolicyKey, string labelKey)
    {
        string label = labelKey.Translate().ToString();
        if (database.AllOutfits.Exists(policy => policy.label == label))
            return;

        ResetPolicy(database, sourcePolicyKey, labelKey);
    }

    private static void ResetPolicy(OutfitDatabase database, string sourcePolicyKey, string labelKey)
    {
        string sourceLabel = sourcePolicyKey.Translate().ToString();
        ApparelPolicy? sourcePolicy = database.AllOutfits.Find(policy => policy.label == sourceLabel);
        if (sourcePolicy == null)
            return;

        string label = labelKey.Translate().ToString();
        ApparelPolicy? targetPolicy = database.AllOutfits.Find(policy => policy.label == label);
        if (targetPolicy == null)
        {
            int id = 1;
            foreach (ApparelPolicy existing in database.AllOutfits)
                id = Math.Max(id, existing.id + 1);

            targetPolicy = new ApparelPolicy(id, label);
            database.AllOutfits.Add(targetPolicy);
        }

        targetPolicy.filter.CopyAllowancesFrom(sourcePolicy.filter);
        foreach (ThingDef thingDef in DefDatabase<ThingDef>.AllDefsListForReading)
        {
            if (!thingDef.IsApparel || !CoversHead(thingDef))
                continue;

            if (!CoversFullHead(thingDef))
                targetPolicy.filter.SetAllow(thingDef, false);
        }
    }

    private static bool CoversHead(ThingDef thingDef)
    {
        if (thingDef.apparel?.bodyPartGroups == null)
            return false;

        foreach (BodyPartGroupDef group in thingDef.apparel.bodyPartGroups)
        {
            if (group.defName == "UpperHead" || group.defName == "FullHead")
                return true;
        }
        return false;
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
