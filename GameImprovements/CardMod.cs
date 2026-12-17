using System.Collections;
using System.Linq;
using AlmanacData;
using BepInEx.Unity.IL2CPP.Utils;
using GameLevel.RogueShooting;
using HarmonyLib;
using TMPro;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace GameImprovements
{
    [HarmonyPatch(typeof(DroppedCard))]
    public static class DroppedCard_Patch
    {
        [HarmonyPatch(nameof(DroppedCard.Start))]
        [HarmonyPostfix]
        public static void Start_Postfix(DroppedCard __instance)
        {
            if(__instance != null)
            {
                if(Plugin.m_cdText.Value == null) Plugin.m_cdText = new(() => new GameObject("cdText"));
                var go = Object.Instantiate(Plugin.cdText,Vector2.zero,Quaternion.identity,__instance.transform);
                var t = go.GetOrAddComponent<RectTransform>();
                go.GetOrAddComponent<CanvasRenderer>();
                var text = go.GetOrAddComponent<TextMeshProUGUI>();
                t.anchoredPosition = Vector2.zero;
                var d = __instance.GetComponent<RectTransform>().sizeDelta;
                t.sizeDelta = new(d.x,30f);
                text.font = Plugin.font;
                text.alignment = TextAlignmentOptions.Top;
                text.fontSize = 25f;
                text.color = Plugin.GetColorFromHex("#ffaa00");
                text.outlineWidth = 0;
                text.fontStyle = FontStyles.Bold;
                text.enableAutoSizing = true;
                if(Plugin.pvz2cards && (__instance.cardBgType == CardBgType.Default || __instance.cardBgType == CardBgType.White))
                {
                    if(__instance.thePlantType != PlantType.Nothing)
                    {
                        if (TypeData.WhiteCardPlants.Contains(__instance.thePlantType))
                        {
                            __instance.SetImage(CardBgType.White);
                        }
                        else if (TypeData.SpecialCardPlants.Contains(__instance.thePlantType) || Lawnf.TowerPlant(__instance.thePlantType))
                        {
                            __instance.SetImage(CardBgType.Colorful);
                        }
                        else if (Plugin.upgradeplants.Contains(__instance.thePlantType))
                        {
                            __instance.SetImage(CardBgType.Purple);
                        }
                        else if(TreasureData.GetCardLevel(__instance.thePlantType) == CardLevel.Green)
                        {
                            __instance.GetComponent<Image>().sprite = Plugin.GreenCard;
                        }
                        else if(TreasureData.GetCardLevel(__instance.thePlantType) == CardLevel.Purple)
                        {
                            __instance.GetComponent<Image>().sprite = Plugin.PurpleCard;
                        }
                        else
                        {
                            __instance.SetImage(TreasureData.GetCardLevel(__instance.thePlantType) switch
                            {
                                CardLevel.White => CardBgType.Default,
                                CardLevel.Blue => CardBgType.Pool,
                                CardLevel.Gold => CardBgType.Gold,
                                CardLevel.Red => CardBgType.Red,
                                _ => CardBgType.White,
                            });
                        }
                    }
                }

                //go.AddComponent<CardCDDisplay>();
            }
        }
        [HarmonyPatch(nameof(DroppedCard.Update))]
        [HarmonyPostfix]
        public static void Update_Postfix(DroppedCard __instance)
        {
            if(__instance != null)
            {
                if (Plugin.showCD)
                {
                    if(__instance.GetComponentsInChildren<TextMeshProUGUI>().FirstOrDefault(
                        text => 
                        text.color == Plugin.GetColorFromHex("#ffaa00") &&
                        text.alignment == TextAlignmentOptions.Top
                    ) is not null and var text)
                    {
                        text.text = $"{__instance.existTime:f1}";
                    }
                }
            }
        }
    }
    [HarmonyPatch(typeof(IZECard))]
    public static class IZECard_Patch
    {
        [HarmonyPatch(nameof(IZECard.Start))]
        [HarmonyPostfix]
        public static void Start_Postfix(IZECard __instance)
        {
            if(__instance != null)
            {
                if(Plugin.m_cdText.Value == null) Plugin.m_cdText = new(() => new GameObject("cdText"));
                var go = Object.Instantiate(Plugin.cdText,Vector2.zero,Quaternion.identity,__instance.transform);
                var t = go.GetOrAddComponent<RectTransform>();
                go.GetOrAddComponent<CanvasRenderer>();
                var text = go.GetOrAddComponent<TextMeshProUGUI>();
                t.anchoredPosition = Vector2.zero;
                var d = __instance.GetComponent<RectTransform>().sizeDelta;
                t.sizeDelta = new(d.x,30f);
                text.font = Plugin.font;
                text.alignment = TextAlignmentOptions.Top;
                text.fontSize = 25f;
                text.color = Plugin.GetColorFromHex("#ffaa00");
                text.outlineWidth = 0;
                text.fontStyle = FontStyles.Bold;
                text.enableAutoSizing = true;
                if(Plugin.pvz2cards && __instance.theZombieType != ZombieType.Nothing)
                {
                    CardBgType l;
                    if(__instance.theZombieType == ZombieType.TrainingDummy)
                    {
                        l = CardBgType.Colorful;
                        __instance.SetImage(l);
                    }
                    else if ( TypeMgr.IsBossZombie(__instance.theZombieType) )
                    {
                        __instance.GetComponent<Image>().sprite = Plugin.BossZombieCard;
                        try
                        {
                            if (AlmanacDataLoader.GetZombieData(__instance.theZombieType)?.name?.Contains("BOSS") is not null and true)
                            {
                                __instance.GetComponent<Image>().sprite = Plugin.UltiBossZombieCard;
                            }
                        }
                        catch
                        {
                            
                        }
                    }
                    else if ( TypeMgr.UltiZombie_level_c.Contains(__instance.theZombieType) )
                    {
                        l = CardBgType.Red;
                        __instance.SetImage(l);
                    }
                    else if ( TypeMgr.UltiZombie_level_b.Contains(__instance.theZombieType) )
                    {
                        l = CardBgType.Gold;
                        __instance.SetImage(l);
                    }
                    else if ( TypeMgr.UltiZombie_level_a.Contains(__instance.theZombieType) )
                    {
                        l = CardBgType.Purple;
                        __instance.SetImage(l);
                    }
                    else if ( TypeMgr.UltimateZombie(__instance.theZombieType) )
                    {
                        __instance.GetComponent<Image>().sprite = Plugin.UltiZombieCard;
                    }
                    else if ( TypeMgr.IsNormalZombie(__instance.theZombieType) )
                    {
                        __instance.GetComponent<Image>().sprite = Plugin.ZombieCard;
                    }
                    else
                    {
                        __instance.GetComponent<Image>().sprite = Plugin.ZombieCard;
                    }

                    
                }

                //go.AddComponent<CardCDDisplay>();
            }
        }
        [HarmonyPatch(nameof(IZECard.Update))]
        [HarmonyPostfix]
        public static void Update_Postfix(IZECard __instance)
        {
            if(__instance != null)
            {
                if (Plugin.showCD)
                {
                    if(__instance.GetComponentsInChildren<TextMeshProUGUI>().FirstOrDefault(
                        text => 
                        text.color == Plugin.GetColorFromHex("#ffaa00") &&
                        text.fontSize == 25f &&
                        text.alignment == TextAlignmentOptions.Top
                    ) is not null and var text)
                    {
                        text.text = $"{__instance.CD:f1}/{__instance.fullCD:f1}";
                    }
                }
            }
        }
    }
    public class AlmanacCardMod : MonoBehaviour
    {
        public AlmanacCardUI card => GetComponent<AlmanacCardUI>();
        public bool unlock = true;
        public bool zombie = true;
        public PlantType prev = PlantType.Nothing;
        public ZombieType prevz = ZombieType.Nothing;
        public Image cardbg;
        public GameObject selectedoverlay;
        public bool Selected {
            get => field;
            set
            {
                field = value;
                selectedoverlay.SetActive(value);
            }
        }
        public void Awake()
        {
            if(Plugin.m_cdText.Value == null) Plugin.m_cdText = new(() => new GameObject("cdText"));
            var go = Instantiate(Plugin.cdText,Vector3.zero,Quaternion.identity,card.transform);
            var rect = go.GetOrAddComponent<RectTransform>();
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = card.background.rectTransform.sizeDelta;
            var img = go.GetOrAddComponent<Image>();
            img.sprite = Plugin.Selected;
            go.SetActive(false);
            selectedoverlay = go;
            var go2 = Instantiate(Plugin.cdText,Vector3.zero,Quaternion.identity,card.transform);
            var rect2 = go2.GetOrAddComponent<RectTransform>();
            rect2.anchoredPosition = Vector2.zero;
            rect2.sizeDelta = card.background.rectTransform.sizeDelta;
            var img2 = go2.GetOrAddComponent<Image>();
            go2.SetActive(true);
            go2.transform.SetSiblingIndex(0);
            cardbg = img2;
        }
        public void Start()
        {
            if(!zombie)
                SwitchImage(card,card.PlantType,unlock);
            else
                SwitchImage(card,card.ZombieType,unlock);
        }
        public void Reset(bool unlocked = true, bool z = false)
        {
            unlock = unlocked;
            zombie = z;
            if(!zombie)
                SwitchImage(card,card.PlantType,unlock);
            else
                SwitchImage(card,card.ZombieType,unlock);
        }
        public void FixedUpdate()
        {
            if(card.PlantType != prev && !zombie)
            {
                prev = card.PlantType;
                SwitchImage(card,card.PlantType,unlock);
            }
            if(card.ZombieType != prevz && zombie)
            {
                prevz = card.ZombieType;
                SwitchImage(card,card.ZombieType,unlock);
            }
            Selected = card.background.sprite == GameAPP.resourcesManager.CardBgTypes[CardBgType.Gold];
        }
        public void SwitchImage(AlmanacCardUI __instance, ZombieType theZombieType, bool unlocked = true)
        {
            if(Plugin.pvz2cards && theZombieType != ZombieType.Nothing)
            {
                if(theZombieType == ZombieType.TrainingDummy)
                {
                    cardbg.sprite = GameAPP.resourcesManager.CardBgTypes[CardBgType.Colorful];
                }
                else if ( TypeMgr.IsBossZombie(theZombieType) )
                {
                    cardbg.sprite = Plugin.BossZombieCard;
                    try
                    {
                        if (AlmanacDataLoader.GetZombieData(theZombieType)?.name?.Contains("BOSS") is not null and true)
                        {
                            cardbg.sprite = Plugin.UltiBossZombieCard;
                        }
                    }
                    catch
                    {
                        
                    }
                }
                else if ( TypeMgr.UltiZombie_level_c.Contains(theZombieType) )
                {
                    cardbg.sprite = GameAPP.resourcesManager.CardBgTypes[CardBgType.Red];
                }
                else if ( TypeMgr.UltiZombie_level_b.Contains(theZombieType) )
                {
                    cardbg.sprite = GameAPP.resourcesManager.CardBgTypes[CardBgType.Gold];
                }
                else if ( TypeMgr.UltiZombie_level_a.Contains(theZombieType) )
                {
                    cardbg.sprite = GameAPP.resourcesManager.CardBgTypes[CardBgType.Purple];
                }
                else if ( TypeMgr.UltimateZombie(theZombieType) )
                {
                    cardbg.sprite = Plugin.UltiZombieCard;
                }
                else if ( TypeMgr.IsNormalZombie(theZombieType) )
                {
                    cardbg.sprite = Plugin.ZombieCard;
                }
                else
                {
                    cardbg.sprite = Plugin.ZombieCard;
                }
            }
            else
            {
                cardbg.sprite = GameAPP.resourcesManager.CardBgTypes[CardBgType.Default];
            }
        }
        public void SwitchImage(AlmanacCardUI __instance, PlantType plantType, bool unlocked = true)
        {
            if(Plugin.pvz2cards && unlocked)
            {
                if (TypeData.WhiteCardPlants.Contains(plantType))
                {
                    cardbg.sprite = GameAPP.resourcesManager.CardBgTypes[CardBgType.White];
                }
                else if (TypeData.SpecialCardPlants.Contains(plantType) || Lawnf.TowerPlant(plantType))
                {
                    cardbg.sprite = GameAPP.resourcesManager.CardBgTypes[CardBgType.Colorful];
                }
                else if (Plugin.upgradeplants.Contains(plantType))
                {
                    cardbg.sprite = GameAPP.resourcesManager.CardBgTypes[CardBgType.Purple];
                }
                else if(TreasureData.GetCardLevel(plantType) == CardLevel.Green)
                {
                    cardbg.sprite = Plugin.GreenCard;
                }
                else if(TreasureData.GetCardLevel(plantType) == CardLevel.Purple)
                {
                    cardbg.sprite = Plugin.PurpleCard;
                }
                else
                {
                    cardbg.sprite = GameAPP.resourcesManager.CardBgTypes[TreasureData.GetCardLevel(plantType) switch
                    {
                        CardLevel.White => CardBgType.Default,
                        CardLevel.Blue => CardBgType.Pool,
                        CardLevel.Gold => CardBgType.Gold,
                        CardLevel.Red => CardBgType.Red,
                        _ => CardBgType.White,
                    }];
                }
            }
            else
            {
                cardbg.sprite = GameAPP.resourcesManager.CardBgTypes[CardBgType.Default];
            }
        }
    }
    [HarmonyPatch(typeof(TreasureCard))]
    public static class TreasureCard_Patch
    {
        [HarmonyPatch(nameof(TreasureCard.Start))]
        [HarmonyPostfix]
        public static void Start_Postfix(TreasureCard __instance)
        {
            if(__instance != null && Plugin.pvz2cards)
            {
                if(__instance.level == CardLevel.Purple)
                {
                    __instance.back.sprite = Plugin.PurpleCard;
                }
                else if (__instance.level == CardLevel.White)
                {
                    __instance.back.sprite = GameAPP.resourcesManager.CardBgTypes[CardBgType.Default];
                }
                else if (__instance.level == CardLevel.Green)
                {
                    __instance.back.sprite = Plugin.GreenCard;
                }
            }
        }
    }
    [HarmonyPatch(typeof(AlmanacCardUI))]
    public static class AlmanacCardUI_Patch
    {
        public static void SwitchImage(AlmanacCardUI __instance, bool unlocked = true)
        {
            if(Plugin.pvz2cards && unlocked)
            {
                __instance.GetOrAddComponent<AlmanacCardMod>().Reset(unlocked);
            }
        }
        [HarmonyPatch(nameof(AlmanacCardUI.Awake))]
        [HarmonyPostfix]
        public static void Awake_Postfix(AlmanacCardUI __instance)
        {
            if(__instance != null)
            {
                SwitchImage(__instance);
            }
        }
        [HarmonyPatch(nameof(AlmanacCardUI.SetPlantForDisplay))]
        [HarmonyPostfix]
        public static void SetPlantForDisplay_Postfix(AlmanacCardUI __instance, PlantType plantType, bool unlocked)
        {
            if(__instance != null)
            {
                SwitchImage(__instance,unlocked);
            }
        }
        [HarmonyPatch(nameof(AlmanacCardUI.ChangeSprite), [typeof(PlantType)])]
        [HarmonyPostfix]
        public static void ChangeSprite_Postfix_PlantType(AlmanacCardUI __instance)
        {
            if(__instance != null)
            {
                SwitchImage(__instance);
            }
        }
        [HarmonyPatch(nameof(AlmanacCardUI.ChangeSprite), [typeof(ZombieType)])]
        [HarmonyPostfix]
        public static void ChangeSprite_Postfix_ZombieType(AlmanacCardUI __instance, ZombieType theZombieType)
        {
            if(__instance != null)
            {
                __instance.GetOrAddComponent<AlmanacCardMod>().Reset(true,true);
            }
        }
    }
    [HarmonyPatch(typeof(CardUI))]
    public static class CardUI_Patch
    {
        [HarmonyPatch(nameof(CardUI.Start))]
        [HarmonyPostfix]
        public static void Start_Postfix(CardUI __instance)
        {
            if(__instance != null)
            {
                if(Plugin.m_cdText.Value == null) Plugin.m_cdText = new(() => new GameObject("cdText"));
                var go = Object.Instantiate(Plugin.cdText,Vector2.zero,Quaternion.identity,__instance.transform);
                var t = go.GetOrAddComponent<RectTransform>();
                go.GetOrAddComponent<CanvasRenderer>();
                var text = go.GetOrAddComponent<TextMeshProUGUI>();
                t.anchoredPosition = Vector2.zero;
                var d = __instance.GetComponent<RectTransform>().sizeDelta;
                t.sizeDelta = new(d.x,30f);
                text.font = Plugin.font;
                text.alignment = TextAlignmentOptions.Top;
                text.fontSize = 25f;
                text.color = Plugin.GetColorFromHex("#ffaa00");
                text.outlineWidth = 0;
                text.fontStyle = FontStyles.Bold;
                text.enableAutoSizing = true;
                if(Plugin.pvz2cards && (__instance.cardBgType == CardBgType.Default || __instance.cardBgType == CardBgType.White))
                {
                    if(__instance.thePlantType != PlantType.Nothing)
                    {
                        if (TypeData.WhiteCardPlants.Contains(__instance.thePlantType))
                        {
                            __instance.SetImage(CardBgType.White);
                        }
                        else if (TypeData.SpecialCardPlants.Contains(__instance.thePlantType) || Lawnf.TowerPlant(__instance.thePlantType))
                        {
                            __instance.SetImage(CardBgType.Colorful);
                        }
                        else if (Plugin.upgradeplants.Contains(__instance.thePlantType))
                        {
                            __instance.SetImage(CardBgType.Purple);
                        }
                        else if(TreasureData.GetCardLevel(__instance.thePlantType) == CardLevel.Green)
                        {
                            __instance.GetComponent<Image>().sprite = Plugin.GreenCard;
                        }
                        else if(TreasureData.GetCardLevel(__instance.thePlantType) == CardLevel.Purple)
                        {
                            __instance.GetComponent<Image>().sprite = Plugin.PurpleCard;
                        }
                        else
                        {
                            __instance.SetImage(TreasureData.GetCardLevel(__instance.thePlantType) switch
                            {
                                CardLevel.White => CardBgType.Default,
                                CardLevel.Blue => CardBgType.Pool,
                                CardLevel.Gold => CardBgType.Gold,
                                CardLevel.Red => CardBgType.Red,
                                _ => CardBgType.White,
                            });
                        }
                    }
                }

                //go.AddComponent<CardCDDisplay>();
            }
        }
        [HarmonyPatch(nameof(CardUI.Update))]
        [HarmonyPostfix]
        public static void Update_Postfix(CardUI __instance)
        {
            if(__instance != null)
            {
                if (Plugin.showCD)
                {
                    if(__instance.GetComponentsInChildren<TextMeshProUGUI>().FirstOrDefault(
                        text => 
                        text.color == Plugin.GetColorFromHex("#ffaa00") &&
                        text.fontSize == 25f &&
                        text.alignment == TextAlignmentOptions.Top
                    ) is not null and var text)
                    {
                        text.text = $"{__instance.CD:f1}/{__instance.fullCD:f1}";
                    }
                }
            }
        }
    }
}