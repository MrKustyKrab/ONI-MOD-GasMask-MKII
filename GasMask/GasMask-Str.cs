using static STRINGS.UI;
namespace krt_Oxygen_Mask_2
{
    class krt_Oxygen_Mask_2_strings
    {

        public class STRINGS
        {
            public class EQUIPMENT
            {
                public class PREFABS
                {
                    public class KRT_OXYGEN_MASK_2
                    {
                        public static LocString NAME =  FormatAsLink("Oxygen Mask MKII", "krt_Oxygen_Mask_2_Conf");
                        public static LocString DESC = "Ensures my Duplicants can breathe easy... for a little longer than with normal gas mask, anyways.";
                        public static LocString EFFECT = $"Supplies Duplicants with <style=\"oxygen\">Oxygen</style> in toxic and low breathability environments.\n\nMust be refilled with oxygen at an " + FormatAsLink("Oxygen Mask Dock", "OXYGENMASKLOCKER") + " when depleted.";
                        public static LocString RECIPE_DESC = "Supplies Duplicants with <style=\"oxygen\">Oxygen</style> in toxic and low breathability environments.";
                        public static LocString GENERICNAME = "Suit";
                        public static LocString WORN_NAME = FormatAsLink("Worn MKII Oxygen Mask", "krt_Oxygen_Mask_2_Conf");
                        public static LocString WORN_DESC = "A worn out " + FormatAsLink("Oxygen Mask", "krt_Worn_Oxygen_Mask_2") + ".\n\nMasks can be repaired at a " + FormatAsLink("Crafting Station", "CRAFTINGTABLE") + ".";
                        public static LocString REPAIR_WORN_RECIPE_NAME = "Repair " + NAME;
                        public static LocString REPAIR_WORN_DESC = "Restore an " + FormatAsLink("Oxygen Mask", "krt_Worn_Oxygen_Mask_2") + " to working order.";

                    }
                }
            }
        }
    }
}