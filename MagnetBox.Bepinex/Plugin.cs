global using BepInEx;
global using BepInEx.Unity.IL2CPP;
global using CustomPlantClass.CustomizeLib;
//global using HarmonyLib;
global using System;
global using System.Collections.Generic;
global using System.Reflection;
global using UnityEngine;
global using CustomPlantClass.Main;
using CustomPlantClass.Level;

namespace MagnetBox_MagnetInterface
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Core : BasePlugin
    {
        public const string PluginGuid = "MagnetBox_MagnetInterface.Bepinex";
        public const string PluginName = "MagnetBox_MagnetInterface";
        public const string PluginVersion = "3.5";

        public override void Load()
        {
            try
            {
                // Apply all Harmony patches in this assembly
                //Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly());

                // Load the AssetBundle containing your plant prefab(s)
                // Replace "abname" with your actual bundle name
                AssetBundle assetBundle = CustomCore.GetAssetBundle(
                    Assembly.GetExecutingAssembly(),
                    "magnetbox"
                );
                ID boxID = DataMgr.AllocateID();
                CustomCore.RegisterCustomPlant<MagnetBox>(boxID, assetBundle.GetAsset<GameObject>("MagnetBoxPrefab"), assetBundle.GetAsset<GameObject>("MagnetBoxPreview"), new List<(int, int)>(), 0f, 0f, 0, 300, 7.5f, 100);
                CustomCore.TypeMgrExtra.LevelPlants.Add(boxID, CardLevel.White);
                CustomCore.RegisterCustomCardToColorfulCards(boxID);
                CustomCore.TypeMgrExtra.IsMagnetPlants.Add(boxID);

                ID interfaceID = DataMgr.AllocateID();
                CustomCore.RegisterCustomPlant<MagnetInterface>(interfaceID, assetBundle.GetAsset<GameObject>("MagnetInterfacePrefab"), assetBundle.GetAsset<GameObject>("MagnetInterfacePreview"), new List<(int, int)>() { ((int)PlantType.Magnetshroom, boxID), (boxID, (int)PlantType.Magnetshroom) }, 0f, 0f, 0, 300, 7.5f, 225);
                CustomCore.TypeMgrExtra.LevelPlants.Add(interfaceID, CardLevel.White);
                CustomCore.TypeMgrExtra.IsMagnetPlants.Add(interfaceID);

                BaseCustomLevelData challengeData = new()
                {
                    LevelType = LevelType.CustomLevel,
                    LevelID = CustomLevelMgr.AllocateLevelID(),
                    LevelName = "二创植物：磁力盒防线",
                    LevelNameEn = "magnetboxlevel",
                    SceneType = SceneType.Day,
                    MusicType = MusicType.Day,
                    MaxWave = 35,
                    ZombieTypes = [ ZombieType.GatlingPaper_c, ZombieType.LegionSniperZombie, ZombieType.LegionZombie, ZombieType.IronGargantuar, ZombieType.BlackElephantZombie, ZombieType.UltimatePaperZombie, ZombieType.BlackFootball_c2, ZombieType.UltimateGargantuar, ZombieType.UltimateFootballZombie ],
                    MapRoadTypes = BaseCustomLevelData.CreateFullScreenLayout(BoxType_Short.G, 5, 10),
                    selection = CustomLevelSelection.PreSelected,
                    SelectTypes = [ boxID, interfaceID, PlantType.Magnetshroom, PlantType.Plantern, PlantType.Peashooter, PlantType.UltimateCabbage, PlantType.SuperMachineNut, PlantType.UltimateTallNut ],
                    SunCounter = 1800,
                    BoardTag = new()
                    {
                        freeGloveZombie = true,
                        enableTravelPlant = true,
                        enableAllTravelPlant = true,
                        disableSelectCard = true
                    }
                };
                CustomLevelMgr.RegisterCustomLevel(challengeData);
            }
            catch (Exception e)
            {
                DataMgr.StartUpMessages.Add($"Magnet box mod load failed.\n{e.ToString}");
            }
            Log.LogInfo($"{PluginName} {PluginVersion} loaded.");
        }
    }
}
