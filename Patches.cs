using System;
using HarmonyLib;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using KMod;
using System.IO;
using static Localization;
using krt_Oxygen_Mask_2;

namespace krt_Oxygen_Mask_2
{
	class Patches
	{
		[HarmonyPatch(typeof(Localization), "Initialize")]
		public class Localization_Initialize_Patch
		{
			public static void Postfix() => Translate(typeof(krt_Oxygen_Mask_2_strings.STRINGS));

			public static void Translate(Type root)
			{
				// Basic intended way to register strings, keeps namespace
				RegisterForTranslation(root);

				// Load user created translation files
				LoadStrings();

				// Register strings without namespace
				// because we already loaded user transltions, custom languages will overwrite these
				LocString.CreateLocStringKeys(root, null);

				// Creates template for users to edit
				GenerateStringsTemplate(root, Path.Combine(Manager.GetDirectory(), "strings_templates"));
			}

			private static void LoadStrings()
			{
				string path = Path.Combine(Manager.GetDirectory(), "translations", GetLocale()?.Code + ".po");
				if (File.Exists(path))
					OverloadStrings(LoadStringsFile(path, false));
			}
			
		}
		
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
			[HarmonyPatch(typeof(CraftingTableConfig))]
			[HarmonyPatch("ConfigureRecipes")]
			public class CraftingTableConfig_ConfigureRecipes_Patch
			{
				private static void Postfix()
				{
					krt_Oxygen_Mask_2_Conf.ConfigureRecipes();
				}
			}
	}
}
