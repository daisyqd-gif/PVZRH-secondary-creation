using CustomPlantClass.CustomizeLib;

namespace CustomPlantClass.Expansions
{
    /// <summary>
    /// For registering final ultimate plants. Final ultimate plants are fused by 2 other ultimates and can only be unlocked in super random and purgatory travel (hell/curse)
    /// </summary>
    public static class FinalUltimateManager
    {
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
        public static HashSet<PlantType> FinalUltimatePlants = new();
        public static HashSet<AdvBuff> FinalUltimateBuffs = new();
        public static Dictionary<PlantType,AdvBuff> FinalUltimatePlantBuffs = new();
#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
        /// <summary>
        /// Formats the unlock text for a final plant
        /// </summary>
        public static string FormatStrongUltimateUnlockBuff
        (
            string unlockedPlantName,
            string basePlant1,
            string baseplant2
        )
        {
            return $"<nobr><color=#800080>【终极植物】</color>解锁<color=red>{unlockedPlantName}</color>\n" +
                    $"{basePlant1}+{baseplant2}</nobr>\n";

        }
        /// <summary>
        /// Registers a custom final ultimate plant with 2 strong ultimate bases
        /// </summary>
        public static AdvBuff RegisterCustomFinalUltimatePlant(PlantType thePlantType, string unlockText, EnumContainer<UltiBuff> base1buff1, EnumContainer<UltiBuff> base1buff2, EnumContainer<UltiBuff> base2buff1, EnumContainer<UltiBuff> base2buff2, bool isWater = false)
        {
            EnumContainer<AdvBuff> buff = CustomCore.RegisterCustomBuff(unlockText,BuffType.UnlockPlant,()=>TravelStore.Instance != null && (TravelMgr.Instance.data.travelDifficulty == TravelDifficulty.Hell || TravelMgr.Instance.data.travelDifficulty == TravelDifficulty.Curse),15000,thePlantType,1,isWater ? BuffBgType.Pool : BuffBgType.Day);
            return buff;
        }
    }
    /// <summary/>
    [HarmonyPatch(typeof(CreatePlant))]
    public static partial class CreatePlant_Patch
    {
        /// <summary/>
        [HarmonyPatch(nameof(CreatePlant.LimTravel))]
        [HarmonyPostfix]
        public static void LimTravel_Postfix(PlantType theSeedType, ref bool __result)
        {
            
        }
    }
}