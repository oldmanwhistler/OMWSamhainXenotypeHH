using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace SamhainXenotypeHH;

internal static class SamhainEdiblesSettingsPage
{
    private const float RowPadding = 8f;
    private const float IconSize = 48f;

    public static void Draw(Rect inRect, ref Vector2 scrollPosition)
    {
        List<(string sourceMod, List<SamhainCandyIngestibleDef> entries)> groups = DefDatabase<SamhainCandyIngestibleDef>.AllDefsListForReading
            .Where(def => def.ingestible != null)
            .GroupBy(def => def.ingestible!.modContentPack?.Name ?? "OMW_UnknownMod".Translate().ToString())
            .OrderBy(group => group.Key)
            .Select(group => (group.Key, group.OrderBy(def => def.ingestible!.LabelCap.ToString()).ToList()))
            .ToList();

        if (groups.Count == 0)
        {
            Widgets.Label(inRect, "OMW_NoCandyIngestibles".Translate());
            return;
        }

        float contentWidth = inRect.width - 16f;
        float textWidth = contentWidth - IconSize - 24f;
        const float groupHeaderHeight = 32f;
        const float nameHeight = 24f;
        Text.Font = GameFont.Tiny;
        float lineHeight = Mathf.Max(18f, Mathf.Ceil(Text.LineHeight) + 2f);
        List<List<float>> rowHeights = new();
        float contentHeight = RowPadding;
        foreach ((string _, List<SamhainCandyIngestibleDef> entries) in groups)
        {
            contentHeight += groupHeaderHeight + RowPadding;
            List<float> heights = new(entries.Count);
            foreach (SamhainCandyIngestibleDef entry in entries)
            {
                float descriptionHeight = Mathf.Max(lineHeight, Text.CalcHeight(entry.ingestible!.DescriptionDetailed, textWidth));
                float height = Mathf.Max(IconSize + RowPadding, nameHeight + lineHeight * 2f + descriptionHeight + RowPadding);
                heights.Add(height);
                contentHeight += height;
            }
            rowHeights.Add(heights);
        }

        Rect viewRect = new(0f, 0f, contentWidth, Mathf.Max(inRect.height, contentHeight));
        Widgets.BeginScrollView(inRect, ref scrollPosition, viewRect);
        try
        {
            float y = RowPadding;
            for (int groupIndex = 0; groupIndex < groups.Count; groupIndex++)
            {
                (string sourceMod, List<SamhainCandyIngestibleDef> entries) = groups[groupIndex];
                Text.Font = GameFont.Small;
                Widgets.Label(new Rect(4f, y, viewRect.width - 8f, groupHeaderHeight), sourceMod);
                Widgets.DrawLine(new Vector2(0f, y + groupHeaderHeight - 2f), new Vector2(viewRect.width, y + groupHeaderHeight - 2f), new Color(0.55f, 0.55f, 0.55f), 1f);
                y += groupHeaderHeight;

                for (int entryIndex = 0; entryIndex < entries.Count; entryIndex++)
                {
                    SamhainCandyIngestibleDef entry = entries[entryIndex];
                    ThingDef thing = entry.ingestible!;
                    float rowHeight = rowHeights[groupIndex][entryIndex];
                    Rect row = new(0f, y, viewRect.width, rowHeight);
                    Rect iconRect = new(row.x + 4f, row.y + 4f, IconSize, IconSize);
                    Widgets.DefIcon(iconRect, thing);
                    TipRegion(row, thing);

                    float x = iconRect.xMax + 8f;
                    float width = row.width - x - 6f;
                    Text.Font = GameFont.Small;
                    Widgets.Label(new Rect(x, y + 2f, width, nameHeight), thing.LabelCap);
                    Text.Font = GameFont.Tiny;
                    float statsY = y + nameHeight;
                    Widgets.Label(new Rect(x, statsY, width * 0.5f, lineHeight), "OMW_CandyNeedGain".Translate((entry.NeedGain * 100f).ToString("0.#")));
                    Widgets.Label(new Rect(x + width * 0.5f, statsY, width * 0.5f, lineHeight), "OMW_CandyDays".Translate(entry.needGainDay.ToString("0.##")));
                    string marketValue = thing.GetStatValueAbstract(StatDefOf.MarketValue).ToStringMoney();
                    Widgets.Label(new Rect(x, statsY + lineHeight, width, lineHeight), "OMW_CandyMarketValue".Translate(marketValue));
                    float descriptionY = statsY + lineHeight * 2f + 4f;
                    float descriptionHeight = Mathf.Max(lineHeight, Text.CalcHeight(thing.DescriptionDetailed, width));
                    Widgets.Label(new Rect(x, descriptionY, width, descriptionHeight), thing.DescriptionDetailed);
                    Widgets.DrawLine(new Vector2(row.x, row.yMax - 1f), new Vector2(row.xMax, row.yMax - 1f), new Color(0.35f, 0.35f, 0.35f), 1f);
                    y += rowHeight;
                }
                y += RowPadding;
            }
        }
        finally
        {
            Widgets.EndScrollView();
        }
    }

    private static void TipRegion(Rect rect, ThingDef thing)
    {
        System.Text.StringBuilder tooltip = new();
        tooltip.Append(thing.LabelCap).AppendLine().AppendLine().Append(thing.DescriptionDetailed);
        List<string> effects = GetIngestibleEffects(thing);
        if (effects.Count > 0)
        {
            tooltip.AppendLine().AppendLine().Append("Effects".Translate()).AppendLine();
            foreach (string effect in effects)
                tooltip.Append("  ").AppendLine(effect);
        }
        TooltipHandler.TipRegion(rect, new TipSignal(tooltip.ToString(), thing.GetHashCode()));
    }

    internal static List<string> GetIngestibleEffects(ThingDef thing)
    {
        List<string> effects = new();
        IngestibleProperties? ingestible = thing.ingestible;
        if (ingestible == null)
            return effects;

        if (ingestible.HumanEdible)
        {
            float nutrition = thing.GetStatValueAbstract(StatDefOf.Nutrition);
            if (nutrition > 0f)
                effects.Add("Nutrition".Translate() + ": " + nutrition.ToString("0.00"));
        }
        if (ingestible.joy > 0f)
            effects.Add("Recreation".Translate() + ": " + ingestible.joy.ToStringPercent("F0"));

        if (ingestible.outcomeDoers != null)
        {
            foreach (IngestionOutcomeDoer doer in ingestible.outcomeDoers)
            {
                foreach (StatDrawEntry stat in doer.SpecialDisplayStats(thing))
                {
                    if (stat.ShouldDisplay())
                        effects.Add(stat.LabelCap + ": " + stat.ValueString);
                }
            }
        }
        return effects;
    }
}
