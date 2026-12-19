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
global using static MoreCherryChomper.Plugin.DataContainer;
namespace MoreCherryChomper
{
    [BepInPlugin(MyPluginInfo.PluginGuid, MyPluginInfo.PluginName, MyPluginInfo.PluginVersion)]
    public class Plugin : ModPlugin
    {
        private AssetBundle assetBundle;
        public class DataContainer
        {
            //Plant types
            public static ID PlantId_Gatling=-1;
            public static ID PlantId_Sniper=-1;
            public static ID PlantId_UltimateCherrySniperGatling=-1;
            //Bullets
            public static ID Bullet_superCherry_chomper=-1;
            public static ID BigCherry_particle=-1;
            public static Sprite WallnutSprite;
        }
        public override void InitializeMod()
        {
            // Load the AssetBundle containing your plant prefab(s)
            // Replace "abname" with your actual bundle name
            assetBundle = CustomCore.GetAssetBundle(
                Assembly.GetExecutingAssembly(),
                "morecherrychomper"
            );
            PlantId_Gatling=DataMgr.AllocateID();
            PlantId_Sniper=DataMgr.AllocateID();
            PlantId_UltimateCherrySniperGatling=DataMgr.AllocateID();
            Bullet_superCherry_chomper=DataMgr.AllocateID();
            BigCherry_particle=DataMgr.AllocateID();
        }
        public override void InitializePlants()
        {
            var almanac = new AlmanacEntryData("配置超级机枪与狙击枪，完美武装的战神。",$"【神秘红卡】\n这是我自己在2026年8月12日画的。它与{StringFormatter.LeftQuote}@白鱼余余{StringFormatter.RightQuote}的作品无关。");
            almanac.Append
            (
                new DefaultAlmanacBlock("融合配方：","究极樱桃战神 + 究极武装大嘴花"),
                new DefaultAlmanacBlock("韧性：","32000，限伤1/8倍韧性"),
                new DefaultAlmanacBlock("伤害：","狙击：1800 * 4/1.5秒\n机枪：1800/3×12/1.5秒"),
                new AbilityTitleBlock(),
                new AbilityAlmanacBlock(1u,"免疫碾压并击退"),
                new AbilityAlmanacBlock(2u,"免疫樱桃爆炸伤害，受到樱桃爆炸效果时回血200，受到樱桃炸弹效果时回血1000"),
                new AbilityAlmanacBlock(3u,"前方全场索敌。对最近目标处造成樱桃炸弹爆炸，附加僵尸韧性的(3+0.1×吞噬层数)%的伤害，每次狙击有4%的概率强制吞噬（即战神吞噬）"),
                new AbilityAlmanacBlock(4u,"大嘴子弹造成半径1格无衰减溅射，且有1/8概率造成吞食，可吞食巨型僵尸，并造成樱桃炸弹爆炸"),
                new AbilityAlmanacBlock(5u,"每狙击六次触发强制吞噬并增加0.2%正常狙击吞噬概率。若目标无法吞噬则造成100万伤害。"),
                new DefaultAlmanacBlock("·","回复1倍韧性的血量"),
                new DefaultAlmanacBlock("·","召唤12个巨型樱桃坚果，接触时每0.02秒额外造成一次樱桃炸弹爆炸"),
                new DefaultAlmanacBlock("·","1秒内以固定弹道持续散射子弹，不会追踪\n·重置不死冷却"),
                new AbilityAlmanacBlock(6u,"不死机制：受到致命伤害时触发，5秒内血量最多因受伤而降为1。该效果有10秒冷却，出场时进入冷却")
            );
            // Fill out the plant metadata
            BaseCustomPlantData Data = new BaseCustomPlantData
            (
                PlantId_UltimateCherrySniperGatling, // Automatically assigns a unique ID

                assetBundle.GetAsset<GameObject>("UltimateSniperGatlingPrefab"),   // Main plant prefab, must copy an original prefab and delete the script component and then edit
                assetBundle.GetAsset<GameObject>("UltimateSniperGatlingPreview"), // Card preview prefab, hirearchy must be this
                /*
                    root-> transform, spriterenderer
                    nothing else
                */
                new()
                {
                    nutPlant = true,
                    tallNutPlant = true
                }
            )
            {

                Fusions = ListHelper.MirrorTuple((PlantType.UltimateSniperGatling,PlantType.UltimateChomper)), // Optional fusion recipes

                AttackInterval = 1.5f,   // Time between attacks (shooters only)
                ProduceInterval = 0f,  // Time between sun/production cycles
                AttackDamage = 1800,      // Damage per attack
                MaxHealth = 32000,       // Plant HP
                Cd = 30f,               // Card cooldown
                Sun = 1000,               // Sun cost

                DefaultBullet = Bullet_superCherry_chomper, // Shooter bullet type, use GetBulletType to retrieve in the basecustomplant class

                CanPF = true,     // Enable PF ability if the plant has one: override the ienumerator for a pf with damage immunity or override StartPF for a instant pf
                CanStarUp = true, // Enable Star-Up ability if the plant has one, retrieve using _plant.starUp

                CardColor = CardLevel.Red, // Determines card rarity and UI color
                /*
                    White  = Normal plants
                    Green  = Fusion plants
                    Blue   = Super plants
                    Purple = Weak ultimate plants
                    Gold   = Strong / Final ultimate plants
                    Red    = Special/Treasure mode plants
                */

                IsRainbowCard = false,  // Appears in the Rainbow Card menu
                IsUltimatePlant = true, // Travel-locked ultimate plant
                CardRepeatAmt = 1,       // How many copies appear in Rainbow Card menu

                Name = "樱桃武装战神",           // Plant name (shown in UI)
                AlmanacEntry = almanac    // Almanac description, use DataMgr.CreateAlmanacEntry for automatic formatting
            };

            DataMgr.RegisterCustomPlant<UltimateSniperGatling, UltimateCherrySniperGatling>(Data);

            CustomCore.RegisterCustomBullet<Bullet_pea,CherryChomperBullet>(Bullet_superCherry_chomper,assetBundle.GetAsset<GameObject>("Bullet_superCherry_chomper"));

            CustomCore.RegisterCustomParticle(BigCherry_particle,assetBundle.GetAsset<GameObject>("BigChomp"));

            WallnutSprite = assetBundle.GetAsset<Sprite>("Nut");
            
            BaseCustomLevelData challengeData = new()
            {
                LevelType = LevelType.CustomLevel,
                LevelID = CustomLevelMgr.AllocateLevelID(),
                LevelName = "二创植物：樱桃武装战神",
                LevelNameEn = "armedcherrychomperlevel",
                SceneType = SceneType.Day,
                MusicType = MusicType.Day,
                MaxWave = 40,
                ZombieTypes = [ ZombieType.LegionSniperZombie, ZombieType.LegionZombie, ZombieType.IronGargantuar, ZombieType.BlackElephantZombie, ZombieType.UltimatePaperZombie, ZombieType.BlackFootball_c, ZombieType.BlackFootball_c2, ZombieType.UltimateGargantuar, ZombieType.UltimateFootballZombie],
                MapRoadTypes = BaseCustomLevelData.CreateFullScreenLayout(BoxType_Short.G,5,10),
                selection = CustomLevelSelection.PreSelected,
                SelectTypes = [ DataContainer.PlantId_UltimateCherrySniperGatling, PlantType.UltimateSniperGatling, PlantType.UltimateChomper, PlantType.UltimateCabbage, PlantType.SuperMachineNut, PlantType.UltimateTallNut, PlantType.Jalapeno, PlantType.CherryBomb ],
                SunCounter = 1500,
                AdvBuffs = [ (AdvBuff)1000, (AdvBuff)18 ],
                BoardTag = new()
                {
                    freeGloveZombie = true,
                    enableTravelPlant = true,
                    enableAllTravelPlant = true,
                    disableSelectCard = true
                }
            };

            CustomLevelMgr.RegisterCustomLevel(challengeData);

            Log.LogInfo($"{MyPluginInfo.PluginName} {MyPluginInfo.PluginVersion} loaded.");
        }
    }

    public class MyPluginInfo
    {
        public const string PluginGuid = "MoreCherryChomper.Bepinex";
        public const string PluginName = "MoreCherryChomper";
        public const string PluginVersion = CustomPlantClass.MyPluginInfo.TargetVersion;
    }
}
