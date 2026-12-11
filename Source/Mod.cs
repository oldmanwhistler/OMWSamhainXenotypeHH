using RimWorld;
using UnityEngine;
using Verse;

namespace SamhainXenotypeHH;

public class SamhainXenotypeHHMod : Mod
{
    private Vector2 settingsScrollPosition;
    private Vector2 additionalFullHeadScrollPosition;
    private Vector2 ediblesScrollPosition;
    private int selectedSettingsTab;

    public SamhainXenotypeHHMod(ModContentPack content) : base(content)
    {
        Log.Message($"[{content.Name}] loaded.");
    }

    public SamhainXenotypeHHSettings Settings => GetSettings<SamhainXenotypeHHSettings>();

    public static SamhainXenotypeHHSettings? ActiveSettings => LoadedModManager.GetMod<SamhainXenotypeHHMod>()?.Settings;

    public override string SettingsCategory() => "OMW_SamhainSettingsCategory".Translate();

    public override void DoSettingsWindowContents(Rect inRect)
    {
        const float tabHeight = 34f;
        float tabWidth = inRect.width / 4f;
        Rect costumesTab = new(inRect.x, inRect.y, tabWidth, tabHeight);
        Rect additionalTab = new(inRect.x + tabWidth, inRect.y, tabWidth, tabHeight);
        Rect loggingTab = new(inRect.x + tabWidth * 2f, inRect.y, tabWidth, tabHeight);
        Rect ediblesTab = new(inRect.x + tabWidth * 3f, inRect.y, tabWidth, tabHeight);

        if (selectedSettingsTab == 0)
            Widgets.DrawHighlight(costumesTab);
        if (Widgets.ButtonText(costumesTab, "OMW_SettingsTabCostumes".Translate()))
            selectedSettingsTab = 0;

        if (selectedSettingsTab == 1)
            Widgets.DrawHighlight(additionalTab);
        if (Widgets.ButtonText(additionalTab, "OMW_SettingsTabAdditionalFullHead".Translate()))
            selectedSettingsTab = 1;

        if (selectedSettingsTab == 2)
            Widgets.DrawHighlight(loggingTab);
        if (Widgets.ButtonText(loggingTab, "OMW_SettingsTabDebug".Translate()))
            selectedSettingsTab = 2;

        if (selectedSettingsTab == 3)
            Widgets.DrawHighlight(ediblesTab);
        if (Widgets.ButtonText(ediblesTab, "OMW_SettingsTabEdibles".Translate()))
            selectedSettingsTab = 3;

        Rect contents = new(inRect.x, inRect.y + tabHeight + 6f, inRect.width, inRect.height - tabHeight - 6f);
        if (selectedSettingsTab == 0)
        {
            const float buttonHeight = 34f;
            const float footerGap = 8f;
            Rect costumeList = new(contents.x, contents.y, contents.width, contents.height - buttonHeight - footerGap);
            SamhainCostumeSettingsPage.Draw(costumeList, Settings, ref settingsScrollPosition, WriteSettings);

            Rect footer = new(contents.x, contents.yMax - buttonHeight, contents.width, buttonHeight);
            float buttonWidth = 120f;
            Rect saveButton = new(footer.x, footer.y, buttonWidth, buttonHeight);
            Rect resetButton = new(footer.x + buttonWidth + 8f, footer.y, buttonWidth, buttonHeight);
            if (Widgets.ButtonText(saveButton, "OMW_CostumeSettingsSave".Translate()))
            {
                WriteSettings();
                Messages.Message("OMW_CostumeSettingsSaved".Translate(), MessageTypeDefOf.PositiveEvent, historical: false);
            }
            if (Widgets.ButtonText(resetButton, "OMW_CostumeSettingsReset".Translate()))
            {
                Settings.ResetCostumeChoices();
                WriteSettings();
                settingsScrollPosition = Vector2.zero;
                Messages.Message("OMW_CostumeSettingsResetDone".Translate(), MessageTypeDefOf.PositiveEvent, historical: false);
            }
        }
        else if (selectedSettingsTab == 1)
            SamhainAdditionalFullHeadSettingsPage.Draw(contents, Settings, ref additionalFullHeadScrollPosition, WriteSettings);
        else if (selectedSettingsTab == 2)
            DrawDebugSettings(contents);
        else
            SamhainEdiblesSettingsPage.Draw(contents, ref ediblesScrollPosition);
    }

    private void DrawDebugSettings(Rect inRect)
    {
        bool enabled = Settings.LogCostumeAssignments;
        Widgets.CheckboxLabeled(inRect.TopPartPixels(30f), "OMW_LogCostumeAssignments".Translate(), ref enabled);
        if (enabled != Settings.LogCostumeAssignments)
        {
            Settings.LogCostumeAssignments = enabled;
            WriteSettings();
            Log.Message($"[OMW] Costume assignment logging {(enabled ? "enabled" : "disabled")}.");
        }
        Widgets.Label(new Rect(inRect.x, inRect.y + 36f, inRect.width, 44f), "OMW_LogCostumeAssignmentsDescription".Translate());

        Rect resetButton = new(inRect.x, inRect.y + 92f, 280f, 34f);
        if (Widgets.ButtonText(resetButton, "OMW_ResetSamhainApparelPolicies".Translate()))
        {
            if (SamhainApparelPolicies.ResetSamhainPolicies())
                Messages.Message("OMW_SamhainApparelPoliciesReset".Translate(), MessageTypeDefOf.PositiveEvent, historical: false);
        }
    }
}
