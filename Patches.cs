using System;
using HarmonyLib;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using System.IO;
using static Localization;
using KModManager = KMod.Manager; // to lazy to move it to a diffrent file/namespace :p
using KSerializationManager = KSerialization.Manager; // to lazy to move it to a diffrent file/namespace :p
using Klei;
namespace krt_Oxygen_Mask_2 //very convoluted, might add comments to explain shit to make it easier to navigate
// to lazy to move it to a diffrent file :p
{
	class Patches
	{
		
		// strings
		[HarmonyPatch(typeof(Localization), "Initialize")]
		public class Localization_Initialize_Patch
		{
			public static void Postfix() => Translate(typeof(krt_Oxygen_Mask_2_strings.STRINGS));

			public static void Translate(Type root)
			// source: https://kleiforums.com/forums/topic/123339-guide-for-creating-translatable-mods/?tab=comments
			{
				// Basic intended way to register strings, keeps namespace
				RegisterForTranslation(root);

				// Load user created translation files
				LoadStrings();

				// Register strings without namespace
				// because we already loaded user transltions, custom languages will overwrite these
				LocString.CreateLocStringKeys(root, null);

				// Creates template for users to edit
				GenerateStringsTemplate(root, Path.Combine(KMod.Manager.GetDirectory(), "strings_templates"));
			}

			private static void LoadStrings()
			{
				string path = Path.Combine(KMod.Manager.GetDirectory(), "translations", GetLocale()?.Code + ".po");
				if (File.Exists(path)) {
					OverloadStrings(LoadStringsFile(path, false));
				}
			}
			
		}
		// adding gasmask tag to the makslocker, to make it accept it
		[HarmonyPatch(typeof(OxygenMaskLockerConfig), "ConfigureBuildingTemplate")]
		public static class OxygenMaskLockerConfig_ConfigureBuildingTemplate_Patch
		{
			public static void Postfix(GameObject go)
			{
				Tag item = "krt_Oxygen_Mask_2".ToTag();
				SuitLocker component = go.GetComponent<SuitLocker>();
				List<Tag> list = component.OutfitTags?.ToList() ?? new List<Tag>();
				list.Add(item);
				component.OutfitTags = list.Distinct().ToArray();
				Storage component2 = go.GetComponent<Storage>();
				List<Tag> list2 = component2.storageFilters?.ToList() ?? new List<Tag>();
				list2.Add(item);
				component2.storageFilters = list2.Distinct().ToList();

			}
		}
		// adding a bool variable to every instance of the bulding for later use
		[HarmonyPatch(typeof(OxygenMaskLockerConfig), nameof(SuitLockerConfig.DoPostConfigureComplete))]
		public static class SuitLockerConfig_DoPostConfigureCompleate_Patch
		{
			public static void Postfix(GameObject go)
			{
				go.AddOrGet<MaskLockerData>();
			}
		}
		// logic to change the symbol for the locker
		public static void PatchLockerSymbol(SuitLocker obj)
		{
			var controller = obj.GetComponent<SymbolOverrideController>(); if (controller == null) {Debug.Log("[OxygenMaskMK2] controller is null");return;}
			var data = obj.GetComponent<MaskLockerData>(); if (data == null) {Debug.Log("[OxygenMaskMK2] data is null");return;}
			if (obj.GetComponent<Storage>() == null) {Debug.Log("[OxygenMaskMK2] bool is null");return;}
			bool hasGasMaskMK2 = obj.GetComponent<Storage>().items.Any(item => item.HasTag("krt_Oxygen_Mask_2".ToTag()));
			KAnim.Build.Symbol symbol = Assets.GetAnim("test_station_kanim").GetData().build.GetSymbol("o2tank");
			// Debug.Log("[OxygenMaskMK2] before " + data.IsOverridenAlready);
			
			if (hasGasMaskMK2){
				if (!data.IsOverridenAlready) {
					controller.AddSymbolOverride("o2tank",symbol,10);
					data.IsOverridenAlready = true;
				} else {
					return;
				}
			} else {
				if (data.IsOverridenAlready) {
					controller.RemoveSymbolOverride("o2tank",10);
					data.IsOverridenAlready = false;
				} else {
					return; 
				}
			}
			// Debug.Log("[OxygenMaskMK2] after " + data.IsOverridenAlready);
		}
		// I AM STUPIF, WHY DIDN"T I THIK OF SUBSCRIBING TO THE EVENT
		// toggling variable on load bc ofc changing symbols doesn't save but the var is saved
		[HarmonyPatch(typeof(SuitLocker), "OnSpawn")]
		public static class SuitLocker_GasMaskMK2_Spawn_Patch
		{
			public static void Postfix(SuitLocker __instance)
			{
				var data = __instance.GetComponent<MaskLockerData>(); if (data == null) {Debug.Log("[OxygenMaskMK2] data is null");return;}
				data.IsOverridenAlready = false; //to make sure on loading the save it will run logic again, i dunno how to do it in other way
				__instance.Subscribe((int)GameHashes.OnStorageChange,_ =>{PatchLockerSymbol(__instance);/*Debug.Log("[OxygenMaskMK2] STORAGE EVENT FIRED!");*/});
				PatchLockerSymbol(__instance);
			}
		}
		[HarmonyPatch(typeof(SuitLocker), "OnCleanUp")]
		public static class SuitLocker_GasMaskMK2_Clean_Patch
		{
			public static void Postfix(SuitLocker __instance)
			{
				__instance.Unsubscribe((int)GameHashes.OnStorageChange);
			}
		}
		//adding gasmask recipes to the craftingtable
		[HarmonyPatch(typeof(CraftingTableConfig),"ConfigureRecipes")]
		public class CraftingTableConfig_ConfigureRecipes_Patch
		{
			private static void Postfix()
			{
				krt_Oxygen_Mask_2_Conf.ConfigureRecipes();
			}
		}
		//here we add a new Snap Point to override Symbols we wanna for the gasmask itself
		[HarmonyPatch(typeof(BaseMinionConfig), "BaseMinion")]
		public static class BaseMinion_SnapPoint_Patch
		{
			public static void Postfix(GameObject __result)
			{
				SnapOn snapOn = __result.GetComponent<SnapOn>();
				snapOn.snapPoints.AddRange([
					new SnapOn.SnapPoint{
						pointName = "tank_oxygen",
						automatic = false,
						context = "",
						buildFile = Assets.GetAnim("test_tank_kanim"),
						overrideSymbol = "snapTo_chest"
					}, new SnapOn.SnapPoint{
						pointName = "gasmask_oxygen",
						automatic = false,
						context = "",
						buildFile = Assets.GetAnim("test_mask_kanim"),
						overrideSymbol = "snapTo_goggles"
					},
				]);
			}
		}
	}
}