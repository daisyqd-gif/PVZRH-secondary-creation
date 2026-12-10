using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using System.Reflection;
namespace CustomPlantClass.Fixes.SkinFix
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
    [HarmonyPatch(typeof(AlmanacPlantWindow))]
    public static class AlmanacPlantWindow_Patch
    {
        [HarmonyPatch(nameof(AlmanacPlantWindow.InitWindow))]
        [HarmonyPostfix]
        public static void InitWindow_Postfix(AlmanacPlantWindow __instance)
        {
            __instance.skinButton.SetActive(true);
        }
    }

    public class MyPluginInfo
    {
        public const string PluginGuid = "CustomizelibSkinFix.Bepinex";
        public const string PluginName = "Template";
        public const string PluginVersion = CustomPlantClass.MyPluginInfo.TargetVersion;
    }
}
