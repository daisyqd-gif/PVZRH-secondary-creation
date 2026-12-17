global using BepInEx;
global using BepInEx.Unity.IL2CPP;
global using CustomPlantClass.CustomizeLib;
global using HarmonyLib;
global using Il2CppInterop.Runtime.Injection;
global using System;
global using System.Reflection;
global using UnityEngine;
global using TMPro;
global using System.Collections;
global using System.Collections.Generic;
global using CustomPlantClass;
global using CustomPlantClass.Main;
global using CustomPlantClass.Level;
global using Unity.VisualScripting;
using CustomPlantClass.Runtime.Core;
using AlmanacData;
using System.ComponentModel;
using BepInEx.Configuration;
//global using CustomPlantClass.RogueShootingMgr;
namespace CustomPlantClass.Localization
{
    [BepInPlugin(MyPluginInfo.PluginGuid, MyPluginInfo.PluginName, MyPluginInfo.PluginVersion)]
    public class Plugin : RegisteredPlugin
    {
        public static Dictionary<string,string> MechanicStrings = new();
        public static Dictionary<PlantType,PlantInfo> LawnStrings = new();
        public static Dictionary<ZombieType,ZombieInfo> ZombieStrings = new();
        public static Language lang;
        public static ConfigEntry<Language> entry;
        public override void RegisterData()
        {
            base.RegisterData();
        }
        public override void OnLoad()
        {
            base.OnLoad();
            entry = Config.Bind(new("Language","Language"),Language.简体中文);
            entry.SettingChanged += (_,_) => lang = entry.Value;
            lang = entry.Value;
        }
    }

    public enum Language
    {
        English,
        简体中文,
        Français,
        Español,
        عربي,
        Pilipino,
        Deutsch,
        Indonesia,
        Italiano,
        日本語,
        [Description("Wong Jawa")]
        WongJawa,
        한국인,
        Polski,
        Português,
        Română,
        Русский,
        Türkçe,
        Українська,
        [Description("Tiếng Việt")]
        TiếngViệt,
    }

    public class MyPluginInfo
    {
        public const string PluginGuid = "CustomPlantClass.Localization.Bepinex";
        public const string PluginName = "CustomPlantClass.Localization";
        public const string PluginVersion = CustomPlantClass.MyPluginInfo.TargetVersion;
    }
}
