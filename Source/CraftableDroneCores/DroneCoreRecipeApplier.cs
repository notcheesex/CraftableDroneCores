using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace CraftableDroneCores
{
    [StaticConstructorOnStartup]
    internal static class DroneCoreRecipeApplyStartupHook
    {
        private static bool applyQueued;

        static DroneCoreRecipeApplyStartupHook()
        {
            ScheduleApplyAfterDefsLoaded();
        }

        internal static void ScheduleApplyAfterDefsLoaded()
        {
            if (applyQueued)
            {
                return;
            }

            applyQueued = true;
            LongEventHandler.ExecuteWhenFinished(delegate
            {
                applyQueued = false;
                ApplyAfterDefsLoaded();
            });
        }

        private static void ApplyAfterDefsLoaded()
        {
            try
            {
                CraftableDroneCoresSettings settings = CraftableDroneCoresMod.GetSettingsForRecipeApplication();
                if (settings == null)
                {
                    Log.Warning(DroneCoreRecipeApplier.LogPrefix + ": Could not retrieve the shared mod settings instance; skipping runtime recipe rebuild.");
                    return;
                }

                DroneCoreRecipeApplier.Apply(settings);
            }
            catch (Exception ex)
            {
                Log.Warning(DroneCoreRecipeApplier.LogPrefix + ": Runtime recipe rebuild failed without mutating external defs. " + ex.GetType().Name + ": " + ex.Message);
            }
        }
    }

    internal static class DroneCoreRecipeApplier
    {
        internal const string LogPrefix = "Craftable Drone Cores";

        private const string RecipeDefName = "CraftableDroneCores_MakeDroneCore";
        private const string UnfinishedThingDefName = "CraftableDroneCores_UnfinishedDroneCore";
        private const string DroneCoreDefName = "VQE_DroneCore";
        private const string DroneTinkeringBenchDefName = "VQE_DroneTinkeringBench";
        private const string DronetechResearchDefName = "VQE_Dronetech";
        private const string AdvancedFabricationResearchDefName = "AdvancedFabrication";
        private const string SteelDefName = "Steel";
        private const string PlasteelDefName = "Plasteel";
        private const string UraniumDefName = "Uranium";
        private const string IndustrialComponentDefName = "ComponentIndustrial";
        private const string SpacerComponentDefName = "ComponentSpacer";
        private const string CraftingSkillDefName = "Crafting";
        private const string WorkSpeedStatDefName = "GeneralLaborSpeed";
        private const string SoundWorkingDefName = "Recipe_Machining";

        internal static void Apply(CraftableDroneCoresSettings settings)
        {
            if (settings == null)
            {
                Log.Warning(LogPrefix + ": Cannot rebuild the owned recipe because settings were null.");
                return;
            }

            settings.ClampValues();

            RecipeDef recipe = ResolveDef<RecipeDef>(RecipeDefName, "owned recipe");
            if (recipe == null)
            {
                return;
            }

            ThingDef droneCore = ResolveDef<ThingDef>(DroneCoreDefName, "product");
            ThingDef droneTinkeringBench = ResolveDef<ThingDef>(DroneTinkeringBenchDefName, "recipe user");
            ThingDef unfinishedThing = ResolveDef<ThingDef>(UnfinishedThingDefName, "unfinished item");
            SkillDef craftingSkill = ResolveDef<SkillDef>(CraftingSkillDefName, "skill requirement");
            StatDef workSpeedStat = ResolveDef<StatDef>(WorkSpeedStatDefName, "work speed stat");
            SoundDef soundWorking = ResolveDef<SoundDef>(SoundWorkingDefName, "working sound");

            ValidateInvariant(recipe.unfinishedThingDef, unfinishedThing, "unfinishedThingDef", UnfinishedThingDefName);
            ValidateInvariant(recipe.workSkill, craftingSkill, "workSkill", CraftingSkillDefName);
            ValidateInvariant(recipe.workSpeedStat, workSpeedStat, "workSpeedStat", WorkSpeedStatDefName);
            ValidateInvariant(recipe.soundWorking, soundWorking, "soundWorking", SoundWorkingDefName);

            ApplyRecipeUsers(recipe, settings.recipeEnabled, droneTinkeringBench);
            ApplyResearchPrerequisites(recipe, settings.requireDronetech, settings.requireAdvancedFabrication);
            ApplyIngredientsAndFilters(recipe, settings);
            ApplyProducts(recipe, droneCore, settings.productCount);
            ApplySkillRequirements(recipe, craftingSkill, settings.craftingSkill);
            recipe.workAmount = settings.workAmount;
        }

        private static void ApplyRecipeUsers(RecipeDef recipe, bool recipeEnabled, ThingDef droneTinkeringBench)
        {
            if (!recipeEnabled)
            {
                recipe.recipeUsers = new List<ThingDef>();
                return;
            }

            if (droneTinkeringBench == null)
            {
                recipe.recipeUsers = new List<ThingDef>();
                return;
            }

            recipe.recipeUsers = new List<ThingDef>
            {
                droneTinkeringBench,
            };
        }

        private static void ApplyResearchPrerequisites(RecipeDef recipe, bool requireDronetech, bool requireAdvancedFabrication)
        {
            List<ResearchProjectDef> prerequisites = new List<ResearchProjectDef>();

            if (requireDronetech)
            {
                ResearchProjectDef dronetech = ResolveDef<ResearchProjectDef>(DronetechResearchDefName, "research prerequisite");
                if (dronetech != null)
                {
                    prerequisites.Add(dronetech);
                }
            }

            if (requireAdvancedFabrication)
            {
                ResearchProjectDef advancedFabrication = ResolveDef<ResearchProjectDef>(AdvancedFabricationResearchDefName, "research prerequisite");
                if (advancedFabrication != null)
                {
                    prerequisites.Add(advancedFabrication);
                }
            }

            recipe.researchPrerequisites = prerequisites;
        }

        private static void ApplyIngredientsAndFilters(RecipeDef recipe, CraftableDroneCoresSettings settings)
        {
            List<IngredientCount> ingredients = new List<IngredientCount>();
            ThingFilter fixedIngredientFilter = new ThingFilter();
            ThingFilter defaultIngredientFilter = new ThingFilter();

            foreach (IngredientSetting ingredientSetting in IngredientSettings(settings))
            {
                ThingDef thingDef = ResolveDef<ThingDef>(ingredientSetting.DefName, "ingredient");
                if (ingredientSetting.Count <= 0)
                {
                    continue;
                }

                if (thingDef == null)
                {
                    continue;
                }

                IngredientCount ingredient = new IngredientCount();
                ingredient.filter.SetAllow(thingDef, true);
                ingredient.SetBaseCount(ingredientSetting.Count);
                ingredients.Add(ingredient);

                fixedIngredientFilter.SetAllow(thingDef, true);
                defaultIngredientFilter.SetAllow(thingDef, true);
            }

            recipe.ingredients = ingredients;
            recipe.fixedIngredientFilter = fixedIngredientFilter;
            recipe.defaultIngredientFilter = defaultIngredientFilter;
        }

        private static void ApplyProducts(RecipeDef recipe, ThingDef droneCore, int productCount)
        {
            if (droneCore == null)
            {
                return;
            }

            recipe.products = new List<ThingDefCountClass>
            {
                new ThingDefCountClass(droneCore, Clamp(productCount, CraftableDroneCoresSettings.ProductCountMin, CraftableDroneCoresSettings.ProductCountHardMax)),
            };
        }

        private static void ApplySkillRequirements(RecipeDef recipe, SkillDef craftingSkill, int craftingSkillLevel)
        {
            if (craftingSkill == null)
            {
                return;
            }

            SkillRequirement requirement = new SkillRequirement
            {
                skill = craftingSkill,
                minLevel = Clamp(craftingSkillLevel, CraftableDroneCoresSettings.CraftingSkillMin, CraftableDroneCoresSettings.CraftingSkillMax),
            };

            recipe.skillRequirements = new List<SkillRequirement>
            {
                requirement,
            };
        }

        private static IEnumerable<IngredientSetting> IngredientSettings(CraftableDroneCoresSettings settings)
        {
            yield return new IngredientSetting(SteelDefName, settings.steel);
            yield return new IngredientSetting(PlasteelDefName, settings.plasteel);
            yield return new IngredientSetting(UraniumDefName, settings.uranium);
            yield return new IngredientSetting(IndustrialComponentDefName, settings.components);
            yield return new IngredientSetting(SpacerComponentDefName, settings.advancedComponents);
        }

        private static T ResolveDef<T>(string defName, string role) where T : Def
        {
            T def = DefDatabase<T>.GetNamedSilentFail(defName);
            if (def == null)
            {
                Log.Warning(LogPrefix + ": Missing required " + role + " def '" + defName + "'; skipping the affected owned-recipe rebuild step.");
            }

            return def;
        }

        private static void ValidateInvariant<T>(T current, T expected, string fieldName, string expectedDefName) where T : Def
        {
            if (expected == null)
            {
                return;
            }

            if (current == null)
            {
                Log.Warning(LogPrefix + ": Owned recipe '" + RecipeDefName + "' has no " + fieldName + "; expected '" + expectedDefName + "'. Runtime settings will not overwrite invariant wiring.");
                return;
            }

            if (current.defName != expectedDefName)
            {
                Log.Warning(LogPrefix + ": Owned recipe '" + RecipeDefName + "' has " + fieldName + " '" + current.defName + "'; expected '" + expectedDefName + "'. Runtime settings will not overwrite invariant wiring.");
            }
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

        private struct IngredientSetting
        {
            internal readonly string DefName;
            internal readonly int Count;

            internal IngredientSetting(string defName, int count)
            {
                DefName = defName;
                Count = count;
            }
        }
    }
}
