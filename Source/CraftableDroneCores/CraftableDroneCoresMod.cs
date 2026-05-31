using UnityEngine;
using Verse;

namespace CraftableDroneCores
{
    public sealed class CraftableDroneCoresMod : Mod
    {
        public const string PackageId = "cheesex.craftabledronecores";

        private const float RowHeight = 32f;
        private const float LabelWidth = 210f;
        private const float InputWidth = 80f;
        private const float ControlGap = 8f;

        private static CraftableDroneCoresSettings settings;
        private string steelBuffer;
        private string plasteelBuffer;
        private string uraniumBuffer;
        private string componentsBuffer;
        private string advancedComponentsBuffer;
        private string productCountBuffer;
        private string craftingSkillBuffer;
        private string workAmountBuffer;

        public CraftableDroneCoresMod(ModContentPack content) : base(content)
        {
            settings = GetSettings<CraftableDroneCoresSettings>();
            DroneCoreRecipeApplyStartupHook.ScheduleApplyAfterDefsLoaded();
        }

        public override string SettingsCategory()
        {
            return Translate("CraftableDroneCores_SettingsCategory");
        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            Settings.ClampValues();
            EnsureNumericBuffers();

            Listing_Standard listing = new Listing_Standard();
            listing.Begin(inRect);

            listing.Label(Translate("CraftableDroneCores_SettingsApplyAfterRestart"));
            listing.Gap(6f);
            listing.CheckboxLabeled(
                Translate("CraftableDroneCores_EnableRecipeLabel"),
                ref Settings.recipeEnabled,
                Translate("CraftableDroneCores_EnableRecipeTooltip"));
            listing.GapLine();

            listing.Label(Translate("CraftableDroneCores_ResourceCostsHeader"));
            DrawNumericSlider(listing, Translate("CraftableDroneCores_SteelLabel"), ref Settings.steel, ref steelBuffer, CraftableDroneCoresSettings.MinIngredientCount, CraftableDroneCoresSettings.SteelMax, CraftableDroneCoresSettings.MinIngredientCount, CraftableDroneCoresSettings.IngredientTypedValueMax);
            DrawNumericSlider(listing, Translate("CraftableDroneCores_PlasteelLabel"), ref Settings.plasteel, ref plasteelBuffer, CraftableDroneCoresSettings.MinIngredientCount, CraftableDroneCoresSettings.PlasteelMax, CraftableDroneCoresSettings.MinIngredientCount, CraftableDroneCoresSettings.IngredientTypedValueMax);
            DrawNumericSlider(listing, Translate("CraftableDroneCores_UraniumLabel"), ref Settings.uranium, ref uraniumBuffer, CraftableDroneCoresSettings.MinIngredientCount, CraftableDroneCoresSettings.UraniumMax, CraftableDroneCoresSettings.MinIngredientCount, CraftableDroneCoresSettings.IngredientTypedValueMax);
            DrawNumericSlider(listing, Translate("CraftableDroneCores_IndustrialComponentsLabel"), ref Settings.components, ref componentsBuffer, CraftableDroneCoresSettings.MinIngredientCount, CraftableDroneCoresSettings.ComponentsMax, CraftableDroneCoresSettings.MinIngredientCount, CraftableDroneCoresSettings.IngredientTypedValueMax);
            DrawNumericSlider(listing, Translate("CraftableDroneCores_AdvancedComponentsLabel"), ref Settings.advancedComponents, ref advancedComponentsBuffer, CraftableDroneCoresSettings.MinIngredientCount, CraftableDroneCoresSettings.AdvancedComponentsMax, CraftableDroneCoresSettings.MinIngredientCount, CraftableDroneCoresSettings.IngredientTypedValueMax);
            listing.GapLine();

            DrawNumericSlider(listing, Translate("CraftableDroneCores_ProductCountLabel"), ref Settings.productCount, ref productCountBuffer, CraftableDroneCoresSettings.ProductCountMin, CraftableDroneCoresSettings.ProductCountMax, CraftableDroneCoresSettings.ProductCountMin, CraftableDroneCoresSettings.ProductCountHardMax);
            DrawNumericSlider(listing, Translate("CraftableDroneCores_CraftingSkillLabel"), ref Settings.craftingSkill, ref craftingSkillBuffer, CraftableDroneCoresSettings.CraftingSkillMin, CraftableDroneCoresSettings.CraftingSkillMax, CraftableDroneCoresSettings.CraftingSkillMin, CraftableDroneCoresSettings.CraftingSkillMax);
            DrawNumericSlider(listing, Translate("CraftableDroneCores_WorkAmountLabel"), ref Settings.workAmount, ref workAmountBuffer, CraftableDroneCoresSettings.WorkAmountMin, CraftableDroneCoresSettings.WorkAmountMax, CraftableDroneCoresSettings.WorkAmountMin, CraftableDroneCoresSettings.WorkAmountTypedValueMax, CraftableDroneCoresSettings.WorkAmountStep);
            listing.GapLine();

            listing.Label(Translate("CraftableDroneCores_ResearchRequirementsHeader"));
            listing.CheckboxLabeled(Translate("CraftableDroneCores_RequireDronetechLabel"), ref Settings.requireDronetech);
            listing.CheckboxLabeled(Translate("CraftableDroneCores_RequireAdvancedFabricationLabel"), ref Settings.requireAdvancedFabrication);
            listing.GapLine();

            if (listing.ButtonText(Translate("CraftableDroneCores_ResetDefaultsButton")))
            {
                Settings.ResetToDefaults();
                SyncNumericBuffers();
            }

            listing.End();

            Settings.ClampValues();
        }

        public override void WriteSettings()
        {
            Settings.ClampValues();
            base.WriteSettings();
        }

        internal static CraftableDroneCoresSettings GetSettingsForRecipeApplication()
        {
            if (settings != null)
            {
                return settings;
            }

            CraftableDroneCoresMod mod = LoadedModManager.GetMod<CraftableDroneCoresMod>();
            if (mod == null)
            {
                return null;
            }

            settings = mod.GetSettings<CraftableDroneCoresSettings>();
            return settings;
        }

        private static CraftableDroneCoresSettings Settings
        {
            get
            {
                return settings;
            }
        }

        private void EnsureNumericBuffers()
        {
            if (steelBuffer == null)
            {
                SyncNumericBuffers();
            }
        }

        private void SyncNumericBuffers()
        {
            steelBuffer = Settings.steel.ToString();
            plasteelBuffer = Settings.plasteel.ToString();
            uraniumBuffer = Settings.uranium.ToString();
            componentsBuffer = Settings.components.ToString();
            advancedComponentsBuffer = Settings.advancedComponents.ToString();
            productCountBuffer = Settings.productCount.ToString();
            craftingSkillBuffer = Settings.craftingSkill.ToString();
            workAmountBuffer = Settings.workAmount.ToString();
        }

        private static void DrawNumericSlider(Listing_Standard listing, string label, ref int value, ref string buffer, int sliderMin, int sliderMax, int inputMin, int inputMax, int step = 1)
        {
            int clampedValue = Clamp(value, inputMin, inputMax);
            if (clampedValue != value)
            {
                value = clampedValue;
                buffer = value.ToString();
            }

            if (buffer == null)
            {
                buffer = value.ToString();
            }

            int sliderPosition = ClampAndRound(value, sliderMin, sliderMax, step);

            Rect row = listing.GetRect(RowHeight);
            Rect labelRect = new Rect(row.x, row.y + 4f, LabelWidth, row.height);
            Rect inputRect = new Rect(row.xMax - InputWidth, row.y + 2f, InputWidth, row.height - 4f);
            Rect sliderRect = new Rect(
                labelRect.xMax + ControlGap,
                row.y + 6f,
                inputRect.xMin - labelRect.xMax - (ControlGap * 2f),
                row.height - 12f);

            Widgets.Label(labelRect, label + ": " + value);

            int sliderValue = ClampAndRound(
                Mathf.RoundToInt(Widgets.HorizontalSlider(sliderRect, sliderPosition, sliderMin, sliderMax, false, null, sliderMin.ToString(), sliderMax.ToString(), step)),
                sliderMin,
                sliderMax,
                step);
            if (sliderValue != sliderPosition)
            {
                value = Clamp(sliderValue, inputMin, inputMax);
                buffer = value.ToString();
            }

            int inputValue = value;
            Widgets.TextFieldNumeric(inputRect, ref inputValue, ref buffer, inputMin, inputMax);
            int normalizedInputValue = Clamp(inputValue, inputMin, inputMax);
            if (normalizedInputValue != value)
            {
                value = normalizedInputValue;
            }
            else if (inputValue != normalizedInputValue)
            {
                buffer = value.ToString();
            }
        }

        private static int ClampAndRound(int value, int min, int max, int step)
        {
            int clamped = Clamp(value, min, max);
            if (step <= 1)
            {
                return clamped;
            }

            int rounded = ((clamped + (step / 2)) / step) * step;
            return Clamp(rounded, min, max);
        }

        private static int Clamp(int value, int min, int max)
        {
            if (value < min)
            {
                return min;
            }

            if (value > max)
            {
                return max;
            }

            return value;
        }

        private static string Translate(string key)
        {
            return key.Translate().ToString();
        }
    }
}
