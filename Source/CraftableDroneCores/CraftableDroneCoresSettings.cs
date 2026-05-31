using Verse;

namespace CraftableDroneCores
{
    public sealed class CraftableDroneCoresSettings : ModSettings
    {
        public const bool DefaultRecipeEnabled = true;
        public const int DefaultSteel = 150;
        public const int DefaultPlasteel = 50;
        public const int DefaultUranium = 25;
        public const int DefaultComponents = 4;
        public const int DefaultAdvancedComponents = 1;
        public const int DefaultCraftingSkill = 12;
        public const int DefaultWorkAmount = 45000;
        public const int DefaultProductCount = 1;
        public const bool DefaultRequireDronetech = true;
        public const bool DefaultRequireAdvancedFabrication = true;

        public const int MinIngredientCount = 0;
        public const int SteelMax = 1000;
        public const int PlasteelMax = 500;
        public const int UraniumMax = 500;
        public const int ComponentsMax = 50;
        public const int AdvancedComponentsMax = 25;
        public const int IngredientTypedValueMax = 1000000000;

        public const int ProductCountMin = 1;
        public const int ProductCountMax = 10;
        // Product count hard safety cap for typed output counts: keeps custom values above the 1-10 slider range useful
        // without allowing accidental runaway product stacks from a malformed or extreme settings file.
        public const int ProductCountHardMax = 1000;
        public const int CraftingSkillMin = 0;
        public const int CraftingSkillMax = 20;
        public const int WorkAmountMin = 1;
        public const int WorkAmountMax = 200000;
        public const int WorkAmountStep = 500;
        public const int WorkAmountTypedValueMax = 1000000000;

        public bool recipeEnabled = DefaultRecipeEnabled;
        public int steel = DefaultSteel;
        public int plasteel = DefaultPlasteel;
        public int uranium = DefaultUranium;
        public int components = DefaultComponents;
        public int advancedComponents = DefaultAdvancedComponents;
        public int craftingSkill = DefaultCraftingSkill;
        public int workAmount = DefaultWorkAmount;
        public int productCount = DefaultProductCount;
        public bool requireDronetech = DefaultRequireDronetech;
        public bool requireAdvancedFabrication = DefaultRequireAdvancedFabrication;

        public override void ExposeData()
        {
            Scribe_Values.Look(ref recipeEnabled, "recipeEnabled", DefaultRecipeEnabled);
            Scribe_Values.Look(ref steel, "steel", DefaultSteel);
            Scribe_Values.Look(ref plasteel, "plasteel", DefaultPlasteel);
            Scribe_Values.Look(ref uranium, "uranium", DefaultUranium);
            Scribe_Values.Look(ref components, "components", DefaultComponents);
            Scribe_Values.Look(ref advancedComponents, "advancedComponents", DefaultAdvancedComponents);
            Scribe_Values.Look(ref craftingSkill, "craftingSkill", DefaultCraftingSkill);
            Scribe_Values.Look(ref workAmount, "workAmount", DefaultWorkAmount);
            Scribe_Values.Look(ref productCount, "productCount", DefaultProductCount);
            Scribe_Values.Look(ref requireDronetech, "requireDronetech", DefaultRequireDronetech);
            Scribe_Values.Look(ref requireAdvancedFabrication, "requireAdvancedFabrication", DefaultRequireAdvancedFabrication);

            ClampValues();
        }

        public void ResetToDefaults()
        {
            recipeEnabled = DefaultRecipeEnabled;
            steel = DefaultSteel;
            plasteel = DefaultPlasteel;
            uranium = DefaultUranium;
            components = DefaultComponents;
            advancedComponents = DefaultAdvancedComponents;
            craftingSkill = DefaultCraftingSkill;
            workAmount = DefaultWorkAmount;
            productCount = DefaultProductCount;
            requireDronetech = DefaultRequireDronetech;
            requireAdvancedFabrication = DefaultRequireAdvancedFabrication;
        }

        public void ClampValues()
        {
            steel = Clamp(steel, MinIngredientCount, IngredientTypedValueMax);
            plasteel = Clamp(plasteel, MinIngredientCount, IngredientTypedValueMax);
            uranium = Clamp(uranium, MinIngredientCount, IngredientTypedValueMax);
            components = Clamp(components, MinIngredientCount, IngredientTypedValueMax);
            advancedComponents = Clamp(advancedComponents, MinIngredientCount, IngredientTypedValueMax);
            craftingSkill = Clamp(craftingSkill, CraftingSkillMin, CraftingSkillMax);
            workAmount = Clamp(workAmount, WorkAmountMin, WorkAmountTypedValueMax);
            productCount = Clamp(productCount, ProductCountMin, ProductCountHardMax);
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
    }
}
