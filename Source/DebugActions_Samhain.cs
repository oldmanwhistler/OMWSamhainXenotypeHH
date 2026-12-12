using System.Collections.Generic;
using System.IO;
using LudeonTK;
using RimWorld;
using Verse;

namespace SamhainXenotypeHH;

public static class DebugActions_Samhain
{
    [DebugAction("Pawns", "Spawn Samhain", actionType = DebugActionType.ToolMap, allowedGameStates = AllowedGameStates.PlayingOnMap)]
    public static void SpawnSamhain()
    {
        Map map = Find.CurrentMap;
        if (map == null) return;

        var request = new PawnGenerationRequest(
            PawnKindDefOf.Villager,
            Faction.OfPlayer,
            PawnGenerationContext.PlayerStarter,
            map.Tile,
            forceGenerateNewPawn: true,
            allowDead: false,
            allowDowned: false,
            forcedXenotype: DefDatabase<XenotypeDef>.GetNamed("OMW_Samhain"));
        Pawn pawn = PawnGenerator.GeneratePawn(request);
        IntVec3 clickedCell = UI.MouseCell();
        IntVec3 cell = SpawnCellNear(map, clickedCell, useExactCell: true);
        GenSpawn.Spawn(pawn, cell, map);
    }

    [DebugAction("Pawns", "Spawn all adult costumes", actionType = DebugActionType.ToolMap, allowedGameStates = AllowedGameStates.PlayingOnMap)]
    public static void SpawnAllAdultCostumes()
    {
        SpawnAllCostumes(child: false, UI.MouseCell());
    }

    [DebugAction("Pawns", "Spawn all child costumes", actionType = DebugActionType.ToolMap, allowedGameStates = AllowedGameStates.PlayingOnMap)]
    public static void SpawnAllChildCostumes()
    {
        SpawnAllCostumes(child: true, UI.MouseCell());
    }

    [DebugAction("Pawns", "Spawn Samhain candy ingestibles", actionType = DebugActionType.ToolMap, allowedGameStates = AllowedGameStates.PlayingOnMap)]
    public static void SpawnAllCandyIngestibles()
    {
        Map map = Find.CurrentMap;
        if (map == null)
        {
            LogCandySpawn("Aborted: there is no current map.");
            return;
        }

        IntVec3 clickedCell = UI.MouseCell();
        if (!clickedCell.InBounds(map))
            clickedCell = map.Center;

        List<SamhainCandyIngestibleDef> entries = DefDatabase<SamhainCandyIngestibleDef>.AllDefsListForReading;
        LogCandySpawn($"Started. Map={map}, tile={map.Tile}, requestedCell={clickedCell}, configuredEntries={entries.Count}.");
        LogCandySpawn($"Core config lookups: Chocolate={DefDatabase<SamhainCandyIngestibleDef>.GetNamedSilentFail("OMW_SamhainCandy_Chocolate")?.ingestible?.defName ?? "MISSING"}, Yayo={DefDatabase<SamhainCandyIngestibleDef>.GetNamedSilentFail("OMW_SamhainCandy_Yayo")?.ingestible?.defName ?? "MISSING"}, GoJuice={DefDatabase<SamhainCandyIngestibleDef>.GetNamedSilentFail("OMW_SamhainCandy_GoJuice")?.ingestible?.defName ?? "MISSING"}, HumanMeat={DefDatabase<SamhainCandyIngestibleDef>.GetNamedSilentFail("OMW_SamhainCandy_HumanMeat")?.ingestible?.defName ?? "MISSING"}.");

        ModContentPack? content = LoadedModManager.GetMod<SamhainXenotypeHHMod>()?.Content;
        if (content != null)
        {
            foreach (string folder in content.foldersToLoadDescendingOrder)
            {
                string defsDirectory = Path.Combine(folder, "Defs");
                if (!Directory.Exists(defsDirectory))
                    continue;

                foreach (string path in Directory.GetFiles(defsDirectory, "SamhainCandyIngestibles*.xml", SearchOption.TopDirectoryOnly))
                    LogCandySpawn($"FOUND candy XML candidate: {path}.");
            }
        }

        int spawned = 0;
        int unresolved = 0;
        int failed = 0;
        foreach (SamhainCandyIngestibleDef entry in entries)
        {
            ThingDef? thingDef = entry.ingestible;
            if (thingDef == null)
            {
                unresolved++;
                LogCandySpawn($"SKIP {entry.defName}: ingestible ThingDef reference is null (cross-reference missing or not loaded).");
                continue;
            }

            LogCandySpawn($"RESOLVED {entry.defName} -> ThingDef={thingDef.defName}, label={thingDef.LabelCap}, source={thingDef.modContentPack?.Name ?? "unknown"}, class={thingDef.thingClass?.FullName ?? "null"}, category={thingDef.category}, ingestibleProps={thingDef.ingestible != null}, plantProps={thingDef.plant != null}, stackLimit={thingDef.stackLimit}.");

            Thing? thing = null;
            try
            {
                thing = ThingMaker.MakeThing(thingDef);
                if (thing.def.stackLimit > 1)
                    thing.stackCount = thing.def.stackLimit;
                LogCandySpawn($"CREATED Thing={thing}, stackCount={thing.stackCount}.");
            }
            catch (System.Exception exception)
            {
                failed++;
                LogCandySpawn($"MAKE FAILED {entry.defName} / {thingDef.defName}: {exception}");
                if (thing != null && !thing.Destroyed)
                    thing.Destroy();
                continue;
            }

            try
            {
                bool placed = GenPlace.TryPlaceThing(thing, clickedCell, map, ThingPlaceMode.Near, out Thing? placedThing);
                if (placed)
                {
                    spawned++;
                    LogCandySpawn($"PLACED {entry.defName} / {thingDef.defName} at {placedThing?.Position.ToString() ?? "unknown cell"}; resultingThing={placedThing}.");
                }
                else
                {
                    failed++;
                    LogCandySpawn($"PLACE FAILED {entry.defName} / {thingDef.defName} near {clickedCell}; destroying unplaced Thing.");
                    if (!thing.Destroyed)
                        thing.Destroy();
                }
            }
            catch (System.Exception exception)
            {
                failed++;
                LogCandySpawn($"PLACE EXCEPTION {entry.defName} / {thingDef.defName}: {exception}");
                if (!thing.Destroyed)
                    thing.Destroy();
            }
        }

        LogCandySpawn($"Finished. Configured={entries.Count}, placed={spawned}, unresolved={unresolved}, failed={failed}.");
    }

    private static void LogCandySpawn(string message)
    {
        if (SamhainXenotypeHHMod.ActiveSettings?.LogCandySpawnDetails == true)
            Log.Message($"[OMW][CandySpawn] {message}");
    }

    private static void SpawnAllCostumes(bool child, IntVec3 clickedCell)
    {
        Map map = Find.CurrentMap;
        if (map == null)
            return;

        SamhainCostumePoolDef? poolDef = DefDatabase<SamhainCostumePoolDef>.GetNamedSilentFail("OMW_SamhainCostumePool");
        if (poolDef == null)
            return;

        List<SamhainCostumeSet> costumes = child ? poolDef.childCostumes : poolDef.adultCostumes;
        IntVec3 placementCenter = clickedCell.InBounds(map) ? clickedCell : map.Center;
        SamhainXenotypeHHSettings? settings = SamhainXenotypeHHMod.ActiveSettings;
        foreach (SamhainCostumeSet? costume in costumes)
        {
            if (costume?.headwear == null || (settings != null && !settings.IsCostumeEnabled(costume)))
                continue;

            SpawnCostumeApparel(costume.headwear, placementCenter, map);
            if (costume.bodyPiece != null)
                SpawnCostumeApparel(costume.bodyPiece, placementCenter, map);
        }
    }

    private static void SpawnCostumeApparel(ThingDef apparelDef, IntVec3 cell, Map map)
    {
        Apparel? apparel = SamhainCostumeGenerator.MakeCostumeApparel(apparelDef);
        if (apparel == null)
            return;

        if (!GenPlace.TryPlaceThing(apparel, cell, map, ThingPlaceMode.Near))
            apparel.Destroy();
    }

    private static IntVec3 SpawnCellNear(Map map, IntVec3 origin, bool useExactCell)
    {
        if (!origin.InBounds(map))
            origin = map.Center;

        if (useExactCell && origin.Standable(map))
            return origin;

        return CellFinder.RandomClosewalkCellNear(origin, map, 6);
    }
}
