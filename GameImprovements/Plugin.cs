using BepInEx;
using HarmonyLib;
using System;
using UnityEngine;
using TMPro;
using CustomPlantClass.Runtime.Core;
using CustomPlantClass.Registry;
using BepInEx.Configuration;
using CustomPlantClass.Main;
using System.Reflection;
using System.Collections.Generic;
namespace GameImprovements
{
    [BepInPlugin(MyPluginInfo.PluginGuid, MyPluginInfo.PluginName, MyPluginInfo.PluginVersion)]
    public class Plugin : RegisteredPlugin
    {
        public static Language lang = Language.简体中文;
        public static Sprite GreenCard;
        public static Sprite ZombieCard;
        public static Sprite UltiZombieCard;
        public static Sprite BossZombieCard;
        public static Sprite UltiBossZombieCard;
        public static Sprite Selected;
        public static Sprite PurpleCard;
        public static bool enable = true;
        public static bool showCD = true;
        public static bool pvz2cards = true;
        public static Lazy<TMP_FontAsset> m_font = new(()=> Resources.Load<TMP_FontAsset>("fonts/fzjz SDF 1"));
        public static TMP_FontAsset font => m_font.Value;
        public static Lazy<GameObject> m_cdText = new(() => new GameObject("CdText"));
        public static GameObject cdText => m_cdText.Value;
        public static readonly HashSet<PlantType> upgradeplants =
        [
            PlantType.TallNut,
            PlantType.GloomShroom,
            PlantType.SpikeRock,
            PlantType.CattailPlant,
            PlantType.CobCannon,
            PlantType.SpruceBallista
        ];
        public override void RegisterData()
        {
            Action<ConfigEntry<bool>> a1 = Cfg =>
            {
                enable = Cfg.Value;
            };
            Action<ConfigEntry<bool>> a2 = Cfg =>
            {
                showCD = Cfg.Value;
            };
            Action<ConfigEntry<bool>> a3 = Cfg =>
            {
                pvz2cards = Cfg.Value;
            };
            Action<ConfigEntry<Language>> a4 = Cfg =>
            {
                lang = Cfg.Value;
            };
            RegistryManager.CreateConfigRegistry("GameImprovements - Bettershow", "允许 / Enable", "Can take effect immediately / 可立即生效", a1, true, a1);
            RegistryManager.CreateConfigRegistry("GameImprovements - ShowCD", "允许 / Enable", "Restart level for changes to take effect / 重启关卡以使更改生效", a2, true, a2);
            RegistryManager.CreateConfigRegistry("GameImprovements - Pvz2CardLevel", "允许 / Enable", "Restart level for changes to take effect / 重启关卡以使更改生效", a2, true, a2);
            RegistryManager.CreateConfigRegistry("GameImprovements", "显示语言 / Display language", "", a4, Language.简体中文, a4);
        }
        public override void OnLoad()
        {
            GreenCard = AssetMgr.LoadSpriteFromResource("GreenCard.png",Assembly.GetExecutingAssembly());
            ZombieCard = AssetMgr.LoadSpriteFromResource("ZombieCard.png",Assembly.GetExecutingAssembly());
            UltiZombieCard = AssetMgr.LoadSpriteFromResource("UltiZombie.png",Assembly.GetExecutingAssembly());
            BossZombieCard = AssetMgr.LoadSpriteFromResource("BossZombie.png",Assembly.GetExecutingAssembly());
            UltiBossZombieCard = AssetMgr.LoadSpriteFromResource("UltiBoss.png",Assembly.GetExecutingAssembly());
            Selected = AssetMgr.LoadSpriteFromResource("Selected.png",Assembly.GetExecutingAssembly());
            PurpleCard = AssetMgr.LoadSpriteFromResource("PurpleCard.png",Assembly.GetExecutingAssembly());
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
    [HarmonyPatch(typeof(CreatePlant))]
    public static class CreatePlant_Patch
    {
        [HarmonyPatch(nameof(CreatePlant.SetPlant))]
        [HarmonyPriority(Priority.First)]
        [HarmonyPrefix]
        public static void SetPlant_Prefix(ref PlantType theSeedType)
        {
            if(theSeedType == PlantType.Ulti_cherryGatling)
            {
                theSeedType = PlantType.UltimateGatling;
            }
            if(Board.Instance?.boardTag is not null and Board.BoardTag bt && !bt.isTowerDefence)
            {
                switch (theSeedType)
                {
                    case PlantType.Tower_BigSunShroom: theSeedType = PlantType.BigSunShroom; break;
                    case PlantType.Tower_cherryChomper: theSeedType = PlantType.CherryChomper; break;
                    case PlantType.Tower_cherryShooter: theSeedType = PlantType.SuperCherryShooter; break;
                    case PlantType.Tower_doomFume: theSeedType = PlantType.DoomFume; break;
                    case PlantType.Tower_doomStar: theSeedType = PlantType.DoomStar; break;
                    case PlantType.Tower_electricOnion: theSeedType = PlantType.ElectricOnion; break;
                    case PlantType.Tower_gravebuster: theSeedType = PlantType.Gravebuster; break;
                    case PlantType.Tower_iceblover: theSeedType = PlantType.IceBlover; break;
                    case PlantType.Tower_iceGloom: theSeedType = PlantType.IceGloom; break;
                    case PlantType.Tower_lilyPad: theSeedType = PlantType.LilyPad; break;
                    case PlantType.Tower_peaPuff: theSeedType = PlantType.PeaPuff; break;
                    case PlantType.Tower_peasunflower: theSeedType = PlantType.PeaSunFlower; break;
                    case PlantType.Tower_scaredyfume: theSeedType = PlantType.ScaredyShroom; break;
                    case PlantType.Tower_squashNut: theSeedType = PlantType.SquashNut; break;
                    case PlantType.Tower_sunmine: theSeedType = PlantType.SunMine; break;
                    case PlantType.Tower_sunShroom: theSeedType = PlantType.SunShroom; break;
                    case PlantType.Tower_threeMine: theSeedType = PlantType.ThreeMine; break;
                    default: break;
                }
            }
        }
    }
    public class MyPluginInfo
    {
        public const string PluginGuid = "GameImprovements.Bepinex";
        public const string PluginName = "GameImprovements";
        public const string PluginVersion = CustomPlantClass.MyPluginInfo.TargetVersion;
    }
}
