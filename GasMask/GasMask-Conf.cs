// OxygenMaskMKIIConfig
using System;
using System.Collections.Generic;
using Klei.AI;
using STRINGS;
using KSerialization;
using TUNING;
using UnityEngine;
namespace krt_Oxygen_Mask_2
{
    // used in SuitLockerConfig_DoPostConfigureCompleate_Patch
    [SerializationConfig(MemberSerialization.OptIn)]
    public class MaskLockerData : KMonoBehaviour
    {
        [Serialize]
        public bool IsOverridenAlready = false;
    }
    public class krt_Oxygen_Mask_2_Conf : IEquipmentConfig
    {
        public const string ID = "krt_Oxygen_Mask_2";

        public const string WORN_ID = "krt_Worn_Oxygen_Mask_2";

        private const PathFinder.PotentialPath.Flags suit_flags = PathFinder.PotentialPath.Flags.HasOxygenMask;

        private AttributeModifier expertAthleticsModifier;

        public static MaskConf Config => ModConfig.Config;

        public EquipmentDef CreateEquipmentDef()
        {
            List<AttributeModifier> list = new List<AttributeModifier>();
            list.Add(new AttributeModifier(TUNING.EQUIPMENT.ATTRIBUTE_MOD_IDS.ATHLETICS, -Config.Athletics, krt_Oxygen_Mask_2_strings.STRINGS.EQUIPMENT.PREFABS.KRT_OXYGEN_MASK_2.NAME));
            expertAthleticsModifier = new AttributeModifier(TUNING.EQUIPMENT.ATTRIBUTE_MOD_IDS.ATHLETICS, Config.Athletics, Db.Get().Skills.Suits1.Name);
            EquipmentDef equipmentDef = EquipmentTemplates.CreateEquipmentDef("krt_Oxygen_Mask_2", TUNING.EQUIPMENT.SUITS.SLOT, SimHashes.Dirt, 60f, "test_mask_kanim", "gasmask_oxygen", null, 6, list, new Tag[3] //if buldoverride isn't null dupes strip down
            {
                GameTags.Suit,
                GameTags.Clothes,
                GameTags.PedestalDisplayable
            },RecipeTechUnlock:"IMPROVEDGASPIPING",SnapOn1:"tank_oxygen");
            equipmentDef.wornID = "krt_Worn_Oxygen_Mask_2";
            // RANDOM BULSHIT GO
            equipmentDef.EffectImmunites.Add(Db.Get().effects.Get("MinorIrritation"));
            equipmentDef.EffectImmunites.Add(Db.Get().effects.Get("MajorIrritation"));
            equipmentDef.EffectImmunites.Add(Db.Get().effects.Get("SmelledStinky"));
            equipmentDef.EffectImmunites.Add(Db.Get().effects.Get("SmelledFlowers"));
            equipmentDef.EffectImmunites.Add(Db.Get().effects.Get("SmelledPutridOdour"));
            equipmentDef.RecipeDescription = krt_Oxygen_Mask_2_strings.STRINGS.EQUIPMENT.PREFABS.KRT_OXYGEN_MASK_2.RECIPE_DESC;
            
            equipmentDef.OnEquipCallBack = delegate(Equippable eq)
            {
                Ownables soleOwner2 = eq.assignee.GetSoleOwner();
                if (soleOwner2 != null)
                {
                    GameObject targetGameObject2 = soleOwner2.GetComponent<MinionAssignablesProxy>().GetTargetGameObject();
                    Navigator component2 = targetGameObject2.GetComponent<Navigator>();
                    if (component2 != null)
                    {
                        component2.SetFlags(PathFinder.PotentialPath.Flags.HasOxygenMask);
                    }
                    MinionResume component3 = targetGameObject2.GetComponent<MinionResume>();
                    if (component3 != null && component3.HasPerk(Db.Get().SkillPerks.ExosuitExpertise.Id))
                    {
                        targetGameObject2.GetAttributes().Get(Db.Get().Attributes.Athletics).Add(expertAthleticsModifier);
                    }
                }
            };
            equipmentDef.OnUnequipCallBack = delegate(Equippable eq)
            {
                if (eq.assignee != null)
                {
                    Ownables soleOwner = eq.assignee.GetSoleOwner();
                    if (soleOwner != null)
                    {
                        GameObject targetGameObject = soleOwner.GetComponent<MinionAssignablesProxy>().GetTargetGameObject();
                        if ((bool)targetGameObject)
                        {
                            targetGameObject.GetAttributes()?.Get(Db.Get().Attributes.Athletics).Remove(expertAthleticsModifier);
                            Navigator component = targetGameObject.GetComponent<Navigator>();
                            component?.ClearFlags(PathFinder.PotentialPath.Flags.HasOxygenMask);
                        }
                    }
                }
            };
            GeneratedBuildings.RegisterWithOverlay(OverlayScreen.SuitIDs, "krt_Oxygen_Mask_2");
            GeneratedBuildings.RegisterWithOverlay(OverlayScreen.SuitIDs, "Helmet");
            return equipmentDef;
        }

        public void DoPostConfigure(GameObject go)
        {
            Storage storage = go.AddComponent<Storage>();
            storage.SetDefaultStoredItemModifiers(Storage.StandardInsulatedStorage);
            storage.showInUI = true;
            SuitTank suitTank = go.AddComponent<SuitTank>();
            suitTank.element = "Oxygen";
            suitTank.capacity = Config.Capacity;
            suitTank.elementTag = GameTags.Breathable;
            suitTank.SafeCellFlagsToIgnoreOnEquipped = SafeCellQuery.SafeFlags.IsBreathable;
            Durability durability = go.AddComponent<Durability>();
            durability.wornEquipmentPrefabID = "krt_Worn_Oxygen_Mask_2";
            durability.durabilityLossPerCycle = TUNING.EQUIPMENT.SUITS.OXYGEN_MASK_DECAY;
            go.AddComponent<SuitDiseaseHandler>();
        }
        public static ComplexRecipe recipe_CreateNew;
        public static ComplexRecipe recipe_RepairWorn;

        public static readonly ComplexRecipe.RecipeElement[] INGREDIENTS_CreateNew = new ComplexRecipe.RecipeElement[1]
        {
            new ComplexRecipe.RecipeElement(Config.Refined ? GameTags.BasicRefinedMetals : GameTags.BasicMetalOres, Config.Cost)
        };
        public static readonly ComplexRecipe.RecipeElement[] RESULTS_CreateNew = new ComplexRecipe.RecipeElement[1]
        {
            new ComplexRecipe.RecipeElement("krt_Oxygen_Mask_2".ToTag(), 1f)
        };
        public static readonly ComplexRecipe.RecipeElement[] RESULTS_RepairWorn = new ComplexRecipe.RecipeElement[1]
        {
            new ComplexRecipe.RecipeElement("krt_Oxygen_Mask_2".ToTag(), 1f)
        };
        public static readonly ComplexRecipe.RecipeElement[] INGREDIENTS_RepairWorn = Config.CostFix == 0f ? new ComplexRecipe.RecipeElement[1] // IF (Config.CostFix == 0f) THEN
        {
            new ComplexRecipe.RecipeElement("krt_Worn_Oxygen_Mask_2".ToTag(), 1f)

        }:new ComplexRecipe.RecipeElement[2] //ELSE
        {
            new ComplexRecipe.RecipeElement("krt_Worn_Oxygen_Mask_2".ToTag(), 1f),
            new ComplexRecipe.RecipeElement(Config.Refined ? GameTags.BasicRefinedMetals : GameTags.BasicMetalOres, Config.CostFix)
        };
        public static void ConfigureRecipes()
		{
			recipe_CreateNew = new ComplexRecipe(ComplexRecipeManager.MakeRecipeID("CraftingTable", INGREDIENTS_CreateNew, RESULTS_CreateNew), INGREDIENTS_CreateNew, RESULTS_CreateNew)
			{
				time = Config.Time,
				description = "Oxygen Mask MK2",
				nameDisplay = ComplexRecipe.RecipeNameDisplay.Result,
				fabricators = new List<Tag> { "CraftingTable".ToTag() },
				sortOrder = 110
			}; 
            recipe_RepairWorn = new ComplexRecipe(ComplexRecipeManager.MakeRecipeID("CraftingTableConfig", INGREDIENTS_RepairWorn, RESULTS_RepairWorn), INGREDIENTS_RepairWorn, RESULTS_RepairWorn)
			{
				time = Config.TimeRecycle,
				description = "Oxygen Mask MK2, wawa description.",
				nameDisplay = ComplexRecipe.RecipeNameDisplay.Ingredient,
				fabricators = new List<Tag> { "CraftingTable".ToTag() },
				sortOrder = 111
			};
		}
    }
}