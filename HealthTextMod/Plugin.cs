using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using System;
using System.Reflection;
using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using CustomPlantClass.Runtime.Core;
using Unity.VisualScripting;
using System.Linq;
using CustomPlantClass.Registry;
using BepInEx.Configuration;
using AlmanacData;
namespace HealthTextMod
{
    [BepInPlugin(MyPluginInfo.PluginGuid, MyPluginInfo.PluginName, MyPluginInfo.PluginVersion)]
    public class Plugin : RegisteredPlugin
    {
        public static Language lang = Language.简体中文;
        public static ConfigEntry<Language> langEntry;
        public override void RegisterData()
        {
            RegistryManager.CreateConfigRegistry("BetterShow", "显示语言 / Display language", "", Cfg =>
            {
                langEntry = Cfg;
                lang = Cfg.Value;
            }, Language.简体中文);
        }
        public override void OnLoad()
        {
            Log.LogInfo($"{MyPluginInfo.PluginName} {MyPluginInfo.PluginVersion} loaded.");
        }
        public static Color GetColorFromHex(string hex)
        {
            if (ColorUtility.TryParseHtmlString(hex, out Color color))
            {
                return color;
            }
            return Color.magenta;
        }
    }
    public enum Language
    {
        简体中文,
        English
    }
    [HarmonyPatch(typeof(Zombie))]
    public static class Zombie_Patch
    {
        [HarmonyPatch(nameof(Zombie.UpdateHealthText))]
        [HarmonyPostfix]
        public static void UpdateHealthText_Postfix(Zombie __instance)
        {
            if (__instance is not null and var zombie)
            {
                Color color;
                if (zombie.Team == Team.Player)
                {
                    if (zombie.theHealth <= zombie.theMaxHealth / 4)
                    {
                        color = Plugin.GetColorFromHex("#ff0000");
                    }
                    else if (zombie.theHealth <= zombie.theMaxHealth / 2)
                    {
                        color = Plugin.GetColorFromHex("#ffff00");
                    }
                    else if (zombie.theHealth <= zombie.theMaxHealth)
                    {
                        color = Plugin.GetColorFromHex("#00ff00");
                    }
                    else if (zombie.theHealth <= zombie.theMaxHealth * 4)
                    {
                        color = Plugin.GetColorFromHex("#00ffff");
                    }
                    else
                    {
                        color = Plugin.GetColorFromHex("#0099ff");
                    }
                }
                else if (!TypeMgr.IsBossZombie(zombie.theZombieType))
                {
                    if (zombie.theHealth <= zombie.theMaxHealth / 4)
                    {
                        color = Plugin.GetColorFromHex("#ff5e00");
                    }
                    else if (zombie.theHealth <= zombie.theMaxHealth / 2)
                    {
                        color = Plugin.GetColorFromHex("#ffbf00");
                    }
                    else
                    {
                        color = Plugin.GetColorFromHex("#00ffea");
                    }
                }
                else
                {
                    if (zombie.theHealth <= zombie.theMaxHealth / 4)
                    {
                        color = Plugin.GetColorFromHex("#c3006f");
                    }
                    else if (zombie.theHealth <= zombie.theMaxHealth / 2)
                    {
                        color = Plugin.GetColorFromHex("#990099");
                    }
                    else
                    {
                        color = Plugin.GetColorFromHex("#ff00ff");
                    }
                }
                if (zombie.healthText is not null and TextMeshPro text)
                {
                    /*
                    if(zombie.Team != Team.Player && !zombie.board.boardTag.isIZ && Physics2D.RaycastAll(zombie.axis.position,zombie.rb.velocity,2f).Any((RaycastHit2D ray) => ray.collider != null && ray.collider.TryGetComponent<GameLose>(out _)))
                    {
                        color = Plugin.GetColorFromHex("#ff0000"); // Contribution is requested, how will I do this?
                        text.text+="\n!!!!!!!";
                    }
                    */
                    text.color = color;
                    text.text+=$"\n{AlmanacDataLoader.GetZombieData(zombie.theZombieType).name}";
                    if (!zombie.Alive)
                    {
                        text.text += Plugin.lang == Language.简体中文 ? "\n已死" : "\nDead";
                    }
                    if (zombie.theFirstArmor != null && zombie.theFirstArmorHealth > 0)
                    {
                        text.text += Plugin.lang == Language.简体中文 ? "\n一类防具：" : "\nFirst armor: ";
                        switch (zombie.theFirstArmorType)
                        {
                            case Zombie.FirstArmorType.Balloon: text.text += Plugin.lang == Language.简体中文 ? "气球" : "Balloon"; break;
                            case Zombie.FirstArmorType.Bucket: text.text += Plugin.lang == Language.简体中文 ? "铁桶（强磁性）" : "Bucket (magnetic)"; break;
                            case Zombie.FirstArmorType.BucketNut: text.text += Plugin.lang == Language.简体中文 ? "铁桶坚果头（强磁性）" : "Iron wallnut (magnetic)"; break;
                            case Zombie.FirstArmorType.Cone: text.text += Plugin.lang == Language.简体中文 ? "路障" : "Cone"; break;
                            case Zombie.FirstArmorType.Doll: text.text += Plugin.lang == Language.简体中文 ? "套娃头套" : "Doll"; break;
                            case Zombie.FirstArmorType.FootballHelmet: text.text += Plugin.lang == Language.简体中文 ? "橄榄头盔（强磁性）" : "Football helmet (magnetic)"; break;
                            case Zombie.FirstArmorType.IronBalloon: text.text += Plugin.lang == Language.简体中文 ? "铁气球" : "Iron balloon"; break;
                            default:
                            case Zombie.FirstArmorType.Nothing: text.text += Plugin.lang == Language.简体中文 ? "未知" : "Nothing"; break;
                            case Zombie.FirstArmorType.TallNut: text.text += Plugin.lang == Language.简体中文 ? "高坚果头" : "Tall-nut"; break;
                            case Zombie.FirstArmorType.TallNutFootball: text.text += Plugin.lang == Language.简体中文 ? "橄榄球高坚果头（强磁性）" : "Tall nut football (magnetic)"; break;
                            case Zombie.FirstArmorType.WallNut: text.text += Plugin.lang == Language.简体中文 ? "坚果头" : "Wallnut"; break;
                        }
                    }
                    if (zombie.theSecondArmor != null && zombie.theSecondArmorHealth > 0)
                    {
                        text.text += Plugin.lang == Language.简体中文 ? "\n二类防具：" : "\nSecond armor: ";
                        switch (zombie.theSecondArmorType)
                        {
                            case Zombie.SecondArmorType.Door: text.text += Plugin.lang == Language.简体中文 ? "铁门" : "Screen door"; break;
                            case Zombie.SecondArmorType.Ladder: text.text += Plugin.lang == Language.简体中文 ? "扶梯" : "Ladder"; break;
                            case Zombie.SecondArmorType.Nothing: text.text += Plugin.lang == Language.简体中文 ? "未知" : "Unknown"; break;
                            case Zombie.SecondArmorType.Paper: text.text += Plugin.lang == Language.简体中文 ? "报纸/其他" : "Newspaper / other"; break;
                            case Zombie.SecondArmorType.Protal: text.text += Plugin.lang == Language.简体中文 ? "传送门" : "Portal"; break;
                            case Zombie.SecondArmorType.RedLadder: text.text += Plugin.lang == Language.简体中文 ? "咒梯" : "Curse ladder"; break;
                            case Zombie.SecondArmorType.SnowShield: text.text += Plugin.lang == Language.简体中文 ? "雪盾" : "Snow shield"; break;
                        }
                    }
                    text.text += $"\n{zombie.attributeCountDown:F2}/{zombie.GetOrAddComponent<ACDCounter>().max:F1}";
                }
            }
        }
    }
    public class ACDCounter : MonoBehaviour
    {
        public Zombie zombie => GetComponent<Zombie>();
        public float max = 0f;
        public float cd = 5f;
        public void FixedUpdate()
        {
            cd -= Time.deltaTime;
            if (cd <= 0f)
            {
                max = 0f;
            }
            if (zombie != null)
            {
                max = Math.Max(zombie.attributeCountDown, max);
                zombie.UpdateHealthText();
            }
        }
    }
    public class PlantTextUpgrade : MonoBehaviour
    {
        public Plant plant => GetComponent<Plant>();
        public TextMeshProUGUI txt = new();
        public string text = "";
        public void Start()
        {
            if (plant != null && plant.healthSlider != null)
            {
                var f = () => text;
                txt = plant.healthSlider.RegisterText(Plugin.GetColorFromHex("#aa00ff"), f, new());
            }
        }
        public void FixedUpdate()
        {
            text = "";
            if (plant != null)
            {
                text+=$"{AlmanacDataLoader.GetPlantData(plant.thePlantType).name}\n";
                if (plant.thePlantAttackCountDown >= 0 || plant.thePlantAttackInterval >= 0)
                {
                    text += $"{(Plugin.lang == Language.简体中文 ? "攻击冷却：" : "Attack countdown: ")}{plant.thePlantAttackCountDown:F2}/{plant.thePlantAttackInterval:F2}\n";
                }
                else if (plant.thePlantProduceCountDown >= 0 || plant.thePlantProduceInterval >= 0)
                {
                    text += $"{(Plugin.lang == Language.简体中文 ? "生产冷却：" : "Production countdown: ")}{plant.thePlantProduceCountDown:F2}/{plant.thePlantProduceInterval:F2}\n";
                }
                else
                {
                    text += $"\n";
                }
                text += $"{plant.attributeCountdown:F2}/{plant.AttributeCountdownMaximum:F1}";
                if (plant.TryGetComponent<SuperSnowGatling>(out var superSnowGatling) && superSnowGatling.timer > 0f)
                {
                    text += $"{(Plugin.lang == Language.简体中文 ? "大招：" : "Super skill: ")}{superSnowGatling.timer:F2}/5\n";
                }
                else if (plant.TryGetComponent<SniperPea>(out var sniperPea))
                {
                    text += $"{(Plugin.lang == Language.简体中文 ? "爆头：" : "Headshot: ")}{sniperPea.attackCount:F2}/{(Lawnf.TravelUltimate((UltiBuff)51) ? 3 : 6)}\n";
                }
                if (plant.shootingLevel > 0)
                {
                    text += $"{(Plugin.lang == Language.简体中文 ? "诸神等级：" : "Shooting level: ")}{plant.shootingLevel}\n";
                }
                if (plant.shootingCurse > 0)
                {
                    text += $"{(Plugin.lang == Language.简体中文 ? "诅咒任务：" : "Shooting curse: ")}{plant.shootingCurse}\n";
                }
                plant.UpdateText();
            }
        }
    }
    [HarmonyPatch(typeof(Plant))]
    public static class Plant_Patch
    {
        [HarmonyPatch(nameof(Plant.InitText))]
        [HarmonyPostfix]
        public static void InitText_Postfix(Plant __instance)
        {
            if (__instance is not null and var plant)
            {
                plant.GetOrAddComponent<PlantTextUpgrade>();
            }
        }
        [HarmonyPatch(nameof(Plant.UpdateText))]
        [HarmonyPostfix]
        public static void UpdateText_Postfix(Plant __instance)
        {
            if (__instance is not null and var plant)
            {
                Color color;
                if (plant.thePlantHealth <= plant.thePlantMaxHealth / 4)
                {
                    color = Plugin.GetColorFromHex("#ff0000");
                }
                else if (plant.thePlantHealth <= plant.thePlantMaxHealth / 2)
                {
                    color = Plugin.GetColorFromHex("#ffff00");
                }
                else if (plant.thePlantHealth <= plant.thePlantMaxHealth)
                {
                    color = Plugin.GetColorFromHex("#00ff00");
                }
                else if (plant.thePlantHealth <= plant.thePlantMaxHealth * 4)
                {
                    color = Plugin.GetColorFromHex("#00ffff");
                }
                else
                {
                    color = Plugin.GetColorFromHex("#0099ff");
                }
                if (plant.healthSlider is not null and HealthSlider slider)
                {
                    slider.FillColor = color;
                }
            }
        }
    }
    public class MyPluginInfo
    {
        public const string PluginGuid = "HealthTextMod.Bepinex";
        public const string PluginName = "HealthTextMod";
        public const string PluginVersion = CustomPlantClass.MyPluginInfo.TargetVersion;
    }
}
