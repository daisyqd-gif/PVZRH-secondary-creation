using Core;
using HarmonyLib;
using UI;

namespace GameImprovements
{
    [HarmonyPatch(typeof(MultipleChoiceMenu))]
    public static class MultipleChoiceMenu_Patch
    {
        [HarmonyPatch(nameof(MultipleChoiceMenu.RegisterOption))]
        [HarmonyPrefix]
        public static void RegisterOption_Prefix(string title, ref Quality frameType)
        {
            if(title.Contains("超质变") && title != "超质变：无限")
            {
                frameType = Quality.supremeRed;
                InGameText.Instance.ShowText("获得了一个超质变",1.5f,true);
                GameAPP.PlaySound(SoundType.Diamond);
            }
        }
    }
}