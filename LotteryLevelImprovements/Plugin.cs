using BepInEx;
using HarmonyLib;
//using Core;
using BepInEx.Unity.IL2CPP;
using System.Reflection;
namespace LotteryLevelImprovements
{
    [BepInPlugin(MyPluginInfo.PluginGuid, MyPluginInfo.PluginName, MyPluginInfo.PluginVersion)]
    public class Plugin : BasePlugin
    {
        public override void Load()
        {
            Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly());
            Log.LogInfo($"{MyPluginInfo.PluginName} {MyPluginInfo.PluginVersion} loaded.");
        }
    }
    [HarmonyPatch(typeof(ScratchCell))]
    public static class ScratchCell_Patch
    {
        [HarmonyPatch(nameof(ScratchCell.Awake))]
        [HarmonyPostfix]
        public static void Awake_Postfix(ScratchCell __instance)
        {
            __instance.brushSize *= 3;
            __instance.scratchProgress = 100f;
        }
        [HarmonyPatch(nameof(ScratchCell.Update))]
        [HarmonyPostfix]
        public static void Update_Postfix(ScratchCell __instance)
        {
            __instance.scratchProgress = 100f;
        }
    }
    /*
    [HarmonyPatch(typeof(ScratchOffMenu))]
    public static class ScratchOffMenu_Patch
    {
        [HarmonyPatch(nameof(ScratchOffMenu.CloseMenu))]
        [HarmonyPrefix]
        public static bool CloseMenu_Prefix(ScratchOffMenu __instance)
        {
		    GameAPP.PlaySound(SoundType.Buzzer, 0.5f, 1f);
            __instance.PopMenu();
            InGameText.Instance.ShowText(__instance.ScratchDataSettle()+__instance.ScratchData2Settle(),3f,true);
            return false;
        }
    }
    */
    public class MyPluginInfo
    {
        public const string PluginGuid = "LotteryLevelImprovements.Bepinex";
        public const string PluginName = "LotteryLevelImprovements";
        public const string PluginVersion = CustomPlantClass.MyPluginInfo.TargetVersion;
    }
}
