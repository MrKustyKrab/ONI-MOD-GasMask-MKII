using System;
using Newtonsoft.Json;
using PeterHan.PLib.Options;
using PeterHan.PLib.Core;
using HarmonyLib;
using KMod;

namespace krt_Oxygen_Mask_2 
{
    public sealed class ModConfig : UserMod2
    {
        public static MaskConf Config;

            public override void OnLoad(Harmony harmony)
            {
                base.OnLoad(harmony);
                PUtil.InitLibrary(false);
                Config = POptions.ReadSettings<MaskConf>() ?? new MaskConf();
                new POptions().RegisterOptions(this ,typeof(MaskConf));
            }
    }
    [JsonObject(MemberSerialization.OptIn)]
    [ModInfo("https://github.com/MrKustyKrab/ONI-MOD-GasMask-MKII")]
    public class MaskConf 
    {
        [Option("Oxygen Capacity","vanilla has value of \"20\" (\"75\" Atmosuit), in kg")]
        [Limit(0,200)]
        [JsonProperty]
        public int Capacity { get; set; }

        [Option("Recipe is Refined Metal")]
        [JsonProperty]
        public bool Refined { get; set; }

        [Option("Recipe cost amount","amount of ore/metal required in kg")]
        [Limit(10,400)]
        [JsonProperty]
        public float Cost { get; set; }

        [Option("Fix recipe cost amount", "amount of ore/metal required in kg, \"0\" means it only takes time")]
        [Limit(0,100)]
        [JsonProperty]
        public float CostFix { get; set; }

        [Option("Craft Time")]
        [Limit(1,400)]
        [JsonProperty]
        public int Time { get; set; }

        [Option("Fixing Time")]
        [Limit(1,400)]
        [JsonProperty]
        public int TimeRecycle { get; set; }

        [Option("Athletics cost to wear")]
        [Limit(0,10)]
        [JsonProperty]

        public int Athletics { get; set; }
        public MaskConf(){
            Capacity = 60;
            Refined = true;
            Cost = 100f;
            CostFix = 0f;
            Time = 30;
            TimeRecycle = 30;
            Athletics = 2;
        }
    }
}