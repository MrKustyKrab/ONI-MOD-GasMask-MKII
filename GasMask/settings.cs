using System;
using Newtonsoft.Json;
using PeterHan.PLib.Options;

namespace krt_Oxygen_Mask_2 
{
    [JsonObject(MemberSerialization.OptIn)]
    public class OxyConf 
    {
        [Option("Oxygen Capacity","vanilla has value of \"20\"")]
        [Limit(0,200)]
        [JsonProperty]
        public int Capacity { get; set; }

        [Option("Recipe has Refined Metal")]
        [JsonProperty]
        public int Refined { get; set; }

        [Option("Recipe cost amount","amount of ore/metal reqired")]
        [Limit(0,200)]
        [JsonProperty]
        public int Cost { get; set; }

        [Option("Craft Time","vanilla has value of \"20\"")]
        [Limit(1,400)]
        [JsonProperty]
        public int Time { get; set; }
    }
}