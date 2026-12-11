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
        List<SamhainCandyIngestibleDef> ingestibles = DefDatabase<SamhainCandyIngestibleDef>.AllDefsListForReading
            .Where(def => def.ingestible != null)
            .OrderBy(def => def.ingestible!.LabelCap.ToString())
            .ToList();

        if (ingestibles.Count == 0)
        {
            Widgets.Label(inRect, "OMW_NoCandyIngestibles".Translate());
            return;
        }

        float textWidth = inRect.width - IconSize - 24f;
        Text.Font = GameFont.Tiny;
        float lineHeight = Mathf.Max(18f, Mathf.Ceil(Text.LineHeight) + 2f);
        List<float> rowHeights = new(ingestibles.Count);
        float contentHeight = RowPadding;
        foreach (SamhainCandyIngestibleDef entry in ingestibles)
        {
            string description = entry.ingestible!.DescriptionDetailed;
            float descriptionHeight = Mathf.Max(lineHeight, Text.CalcHeight(description, textWidth));
            float height = Mathf.Max(IconSize + RowPadding, lineHeight * 2f + descriptionHeight + RowPadding);
            rowHeights.Add(height);
            contentHeight += height;
        }

        Rect viewRect = new(0f, 0f, inRect.width - 16f, Mathf.Max(inRect.height, contentHeight));
        Widgets.BeginScrollView(inRect, ref scrollPosition, viewRect);
        try
        {
            float y = RowPadding;
            for (int i = 0; i < ingestibles.Count; i++)
            {
                SamhainCandyIngestibleDef entry = ingestibles[i];
                ThingDef thing = entry.ingestible!;
                float rowHeight = rowHeights[i];
                Rect row = new(0f, y, viewRect.width, rowHeight);
                Rect iconRect = new(row.x + 4f, row.y + 4f, IconSize, IconSize);
                Widgets.DefIcon(iconRect, thing);
                TipRegion(row, thing);

                float x = iconRect.xMax + 8f;
                float width = row.width - x - 6f;
                Text.Font = GameFont.Small;
                Widgets.Label(new Rect(x, y + 2f, width * 0.68f, 24f), thing.LabelCap);
                Text.Font = GameFont.Tiny;
                Widgets.Label(new Rect(x + width * 0.68f, y + 2f, width * 0.32f, lineHeight), "OMW_CandyNeedGain".Translate((entry.needGain * 100f).ToString("0.#")));
                float descriptionY = y + lineHeight + 8f;
                float descriptionHeight = Mathf.Max(lineHeight, Text.CalcHeight(thing.DescriptionDetailed, width));
                Widgets.Label(new Rect(x, descriptionY, width, descriptionHeight), thing.DescriptionDetailed);
                Widgets.DrawLine(new Vector2(row.x, row.yMax - 1f), new Vector2(row.xMax, row.yMax - 1f), new Color(0.35f, 0.35f, 0.35f), 1f);
                y += rowHeight;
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

    private static List<string> GetIngestibleEffects(ThingDef thing)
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
