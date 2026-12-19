global using BepInEx;
global using CustomPlantClass.CustomizeLib;
global using HarmonyLib;
global using System;
global using System.Reflection;
global using UnityEngine;
global using CustomPlantClass;
global using Unity.VisualScripting;
global using Random = UnityEngine.Random;
global using CustomPlantClass.Main;
using CustomPlantClass.Level;
using Core;
using CustomPlantClass.RogueShootingManager;
using GameLevel.RogueShooting;
using System.Runtime.CompilerServices;
[assembly: CustomPlantClass.Runtime.Core.CustomMod("UltimateDoomSniper")]
namespace UltimateDoomSniper
{
    [BepInPlugin(MyPluginInfo.PluginGuid, MyPluginInfo.PluginName, MyPluginInfo.PluginVersion)]
    public class Plugin : ModPlugin
    {
        private AssetBundle assetBundle;
        public static ID PlantID = -1;
        public static ID PlantID_Sniper1 = -1;
        public static ID PlantID_Sniper2 = -1;
        public static ID ParticleID = -1;
        public static BuffID Buff1 = -1;
        public static BuffID Buff2 = -1;
        public static AdvBuff SPUpgradeBuff = (AdvBuff)(-1);
        public override void InitializeMod()
        {
            //AttributeMgr.LoadAllAttributes(Assembly.GetExecutingAssembly());
            // Load the AssetBundle containing your plant prefab(s)
            // Replace "abname" with your actual bundle name
            assetBundle = CustomCore.GetAssetBundle(Assembly.GetExecutingAssembly(), "ultimatedoomsniper");
            PlantID = DataMgr.AllocateID();
            PlantID_Sniper1 = DataMgr.AllocateID();
            PlantID_Sniper2 = DataMgr.AllocateID();
            ParticleID = DataMgr.AllocateID();
            CustomCore.RegisterCustomParticle(ParticleID, assetBundle.GetAsset<GameObject>("ShootFire"));
        }
        public override void InitializePlants()
        {
            // Fill out the plant metadata
            BaseCustomPlantData Data2 = new BaseCustomPlantData(
                PlantID_Sniper1,
                assetBundle.GetAsset<GameObject>("ExplodeDoomSniperPrefab"),
                assetBundle.GetAsset<GameObject>("ExplodeDoomSniperPreview"),new())
            {
                Fusions = ListHelper.MirrorList(new()
                {
                    (PlantType.DoomSniper,PlantType.Peashooter)
                }), // Optional fusion recipes

                AttackInterval = 3f,   // Time between attacks (shooters only)
                ProduceInterval = 0f,  // Time between sun/production cycles
                AttackDamage = 1800,      // Damage per attack
                MaxHealth = 300,       // Plant HP
                Cd = 1.5f,               // Card cooldown
                Sun = 725,               // Sun cost

                DefaultBullet = BulletType.Bullet_pea, // Shooter bullet type, this is never used for now so just leave it as is.

                CanPF = false,     // Enable PF ability if the plant has one
                CanStarUp = false, // Enable Star-Up ability if the plant has one

                CardColor = CardLevel.Purple, // Determines card rarity and UI color
                /*
                    White  = Normal plants
                    Green  = Fusion plants
                    Blue   = Super plants
                    Purple = Weak ultimate plants
                    Gold   = Strong ultimate plants
                    Red    = Special/Treasure mode plants
                */

                IsRainbowCard = false,  // Appears in the Rainbow Card menu
                IsUltimatePlant = false, // Travel-locked ultimate plant
                CardRepeatAmt = 1,       // How many copies appear in Rainbow Card menu

                Name = "毁灭狙击射手",           // Plant name (shown in UI)
                AlmanacEntry = StringFormatter.CreateAlmanacEntry("全自动毁灭菇投送器，如果遇到炸不死的敌人就用枪托砸死它！",
                recipe: ("狙击射手", "毁灭菇+豌豆射手"),
                attackinterval: (1800, 3f),
                specialeffects: new string[]
                {
                    "每3秒对目标释放一次毁灭菇效果，每两次攻击会对索敌主目标爆头一次。词条：枕戈待旦：攻速变为四秒 核能威慑：每次攻击会对主目标爆头"
                },
                usageconditions: "旅行模式")    // Almanac description (CN + EN recommended)
            };
            DataMgr.RegisterCustomPlant<FireSniper,DestroySniper>(Data2);
            // Fill out the plant metadata
            BaseCustomPlantData Data = new BaseCustomPlantData(
                PlantID,
                assetBundle.GetAsset<GameObject>("UltimateDoomSniperPrefab"),
                assetBundle.GetAsset<GameObject>("UltimateDoomSniperPreview"),new())
            {
                Fusions = ListHelper.MirrorList(new()
                {
                    (PlantType.DoomSniper,PlantType.DoomShroom),
                    (PlantID_Sniper1,PlantType.DoomPeashooter),
                    (PlantID_Sniper2,PlantType.Peashooter)
                }), // Optional fusion recipes

                AttackInterval = 0.3f,   // Time between attacks (shooters only)
                ProduceInterval = 0f,  // Time between sun/production cycles
                AttackDamage = 100,      // Damage per attack
                MaxHealth = 300,       // Plant HP
                Cd = 1.5f,               // Card cooldown
                Sun = 800,               // Sun cost

                DefaultBullet = BulletType.Bullet_pea, // Shooter bullet type, this is never used for now so just leave it as is.

                CanPF = false,     // Enable PF ability if the plant has one
                CanStarUp = true, // Enable Star-Up ability if the plant has one

                CardColor = CardLevel.Gold, // Determines card rarity and UI color
                /*
                    White  = Normal plants
                    Green  = Fusion plants
                    Blue   = Super plants
                    Purple = Weak ultimate plants
                    Gold   = Strong ultimate plants
                    Red    = Special/Treasure mode plants
                */

                IsRainbowCard = false,  // Appears in the Rainbow Card menu
                IsUltimatePlant = false, // Travel-locked ultimate plant
                CardRepeatAmt = 1,       // How many copies appear in Rainbow Card menu

                Name = "究极死神猎手",           // Plant name (shown in UI)
                AlmanacEntry = StringFormatter.CreateAlmanacEntry("强劲贯穿和狂热射速如死神呼啸，蓄能后更可造成大范围杀伤。",
                recipe: ("狙击射手", "毁灭菇*2"),
                attackinterval: (100, 0.3f),
                specialeffects: new string[]
                {
                    "攻击无限穿透且无视僵尸身位",
                    "每命中1个僵尸，获得1点大招充能和1点狂热能量",
                    "消耗300点大招充能，在命中的首个僵尸的位置释放毁灭菇效果，伤害为(72×自身攻击力)",
                    "消耗100点狂热能量，在8秒内攻速+100%",
                    "有10%概率击中弱点，造成6倍伤害。必定击中余烬状态的僵尸的弱点"
                },
                usageconditions: "旅行模式", flavor: "但是我们的死神狙大人还是不能锁空(除非他有词条)")    // Almanac description (CN + EN recommended)
            };

            // Register the plant and retrieve its ID
            CustomCore.RegisterCustomBanMix(DataMgr.RegisterCustomPlant<DoomSniper, UltimateDoomSniper>(Data), () => SPUpgradeBuff.IsActive() || Tools.EnableTravelPlant(), null, () => InGameText.Instance.ShowText("该配方需要抽取", 3f));
            DataMgr.AddGameStartAction(() =>
            {
                GameAPP.resourcesManager.plantPrefabs[PlantType.DoomSniper].AddComponent<DoomSniperComponent>();
            });
            // Fill out the plant metadata
            BaseCustomPlantData Data3 = new BaseCustomPlantData(
                PlantID_Sniper2,
                assetBundle.GetAsset<GameObject>("UltimateExplodeDoomSniperPrefab"),
                assetBundle.GetAsset<GameObject>("UltimateExplodeDoomSniperPreview"),new())
            {
                Fusions = ListHelper.MirrorList(new()
                {
                    (PlantID_Sniper1,PlantType.DoomShroom),
                    (PlantType.DoomSniper,PlantType.DoomPeashooter),
                    (PlantID,PlantType.Peashooter)
                }), // Optional fusion recipes

                AttackInterval = 3f,   // Time between attacks (shooters only)
                ProduceInterval = 0f,  // Time between sun/production cycles
                AttackDamage = 1800,      // Damage per attack
                MaxHealth = 300,       // Plant HP
                Cd = 1.5f,               // Card cooldown
                Sun = 725,               // Sun cost

                DefaultBullet = BulletType.Bullet_pea, // Shooter bullet type, this is never used for now so just leave it as is.

                CanPF = false,     // Enable PF ability if the plant has one
                CanStarUp = false, // Enable Star-Up ability if the plant has one

                CardColor = CardLevel.Gold, // Determines card rarity and UI color
                /*
                    White  = Normal plants
                    Green  = Fusion plants
                    Blue   = Super plants
                    Purple = Weak ultimate plants
                    Gold   = Strong ultimate plants
                    Red    = Special/Treasure mode plants
                */

                IsRainbowCard = false,  // Appears in the Rainbow Card menu
                IsUltimatePlant = false, // Travel-locked ultimate plant
                CardRepeatAmt = 1,       // How many copies appear in Rainbow Card menu

                Name = "究极毁灭狙击射手",           // Plant name (shown in UI)
                AlmanacEntry = StringFormatter.CreateAlmanacEntry("全自动毁灭菇投送器，如果遇到炸不死的敌人就用枪托砸死它！",
                recipe: ("狙击射手", "毁灭菇*2+豌豆射手"),
                attackinterval: (1800, 3f),
                specialeffects: new string[]
                {
                    "每3秒对目标释放一次毁灭菇效果，每两次攻击会对索敌主目标爆头一次。词条：枕戈待旦：攻速变为四秒 核能威慑：每次攻击会对主目标爆头"
                },
                usageconditions: "旅行模式")    // Almanac description (CN + EN recommended)
            };
            CustomCore.RegisterCustomBanMix(DataMgr.RegisterCustomPlant<SniperPea, UltimateDestroySniper>(Data3), () => (Lawnf.TravelAdvanced(Buff1) && Lawnf.TravelAdvanced(Buff2)) || Tools.EnableTravelPlant(), null, () => InGameText.Instance.ShowText("该配方需要抽取", 3f));

            DataMgr.AddCustomWeakUltimatePlant(PlantType.DoomSniper,true,PlantID_Sniper1,() => Lawnf.TravelAdvanced(Buff1) || Tools.EnableTravelPlant());
            DataMgr.AddCustomWeakUltimatePlant(PlantID,false);
            DataMgr.AddCustomWeakUltimatePlant(PlantID_Sniper2,true);

            BaseCustomLevelData challengeData = new()
            {
                LevelType = LevelType.CustomLevel,
                LevelID = CustomLevelMgr.AllocateLevelID(),
                LevelName = "二创植物：究极死神猎手",
                LevelNameEn = "ultimatedoomsniperlevel",
                SceneType = SceneType.Day,
                MusicType = MusicType.Day,
                MaxWave = 40,
                ZombieTypes = [ ZombieType.LegionSniperZombie, ZombieType.LegionZombie, ZombieType.IronGargantuar, ZombieType.BlackElephantZombie, ZombieType.UltimatePaperZombie, ZombieType.BlackFootball_c, ZombieType.BlackFootball_c2, ZombieType.UltimateGargantuar, ZombieType.UltimateFootballZombie ],
                MapRoadTypes = BaseCustomLevelData.CreateFullScreenLayout(BoxType_Short.G, 5, 10),
                selection = CustomLevelSelection.PreSelected,
                SelectTypes = [ PlantID, PlantID_Sniper1, PlantID_Sniper2, PlantType.DoomSniper, PlantType.Peashooter, PlantType.DoomShroom, PlantType.DoomPeashooter, PlantType.SuperMachineNut, PlantType.UltimateCabbage, PlantType.UltimateTallNut ],
                SunCounter = 2500,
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
        public override void InitializeBuffs()
        {
            Buff1 = CustomCore.RegisterCustomBuff(StringFormatter.FormatPlantBuff("防空炮",("死神猎手","解锁锁定空中目标的能力"),("毁灭狙击射手","攻击间隔缩短至4秒"),true,true), BuffType.AdvancedBuff, () => true, 5000, PlantType.DoomSniper, 1, BuffBgType.Day);
            Buff2 = CustomCore.RegisterCustomBuff(StringFormatter.FormatPlantBuff("死神之力",("死神猎手","狂热时间*2, 狂热能量需求/2, 大招需求/2"),("毁灭狙击射手","枪枪爆头"),false,true), BuffType.AdvancedBuff, () => true, 5000, PlantType.DoomSniper, 1, BuffBgType.Day);
            SPUpgradeBuff = (AdvBuff)CustomCore.RegisterCustomBuff(StringFormatter.FormatSPUpgradeBuff("究极死神猎手","死神猎手","毁灭菇","究极毁灭狙击射手","毁灭狙击射手"), BuffType.AdvancedBuff, () => TravelStore.Instance != null && Lawnf.TravelAdvanced(Buff1) && Lawnf.TravelAdvanced(Buff2), 5000, PlantType.DoomSniper, 1, BuffBgType.Day);
            
            (_,BaseBuff buffConfig) = CustomRogueShootingManager.RegisterCustomQualitativeChangeBuff("死神之力","获得词条：死神之力",PlantID_Sniper2);
            (_,BaseBuff buffConfig2) = CustomRogueShootingManager.RegisterCustomQualitativeChangeBuff("神射手","每一发子弹都会造成爆头伤害",PlantID,() => TravelMgr.Instance.GetNormalBuff((AdvBuff)12002));
            BaseBuff buffConfig3 = CustomRogueShootingManager.MakeBuffType(new()
            {
                CustomPlantType = PlantID,
                CustomTitle = "强化：死神之光",
                CustomDescription = "释放的毁灭菇伤害+100%",
                CustomBuffType = ShootingBuffType.UniqueUpgrade,
                CustomOnGet = () =>
                {
                    if( ShootingManager.Instance.TryGetPlant(PlantID, out var plant))
                        plant.shootingLevel ++;
                }
            });
            BaseConfig cfg1 = CustomRogueShootingManager.MakeConfigType(new()
            {
                CustomPlantType = PlantID,
                CustomBuffs = () => new(){ new DamageBuff(PlantID), new SpeedBuff(PlantID), buffConfig2, buffConfig3, new StarUpBuff(PlantID) },
                CustomReinforcePlant = (Plant plant) =>
                {
                    new GameLevel.RogueShooting.DoomSniper().ReinforcePlant(plant);
                    Buff1.ActivateAdv();
                },
                CustomRole = CustomRogueShootingManager.GetStringFromRole(Roles.Attacker)
            });
            BaseConfig cfg2 = CustomRogueShootingManager.MakeConfigType(new()
            {
                CustomPlantType = PlantID_Sniper2,
                CustomBuffs = () => new(){ new DamageBuff(PlantID_Sniper2), new SpeedBuff(PlantID_Sniper2), buffConfig },
                CustomReinforcePlant = (Plant plant) => plant.ModifyDamage(PlantDamageAdder.Shooting, 14.0f, false, new Il2CppSystem.Nullable<float>(float.MaxValue)),
                CustomRole = CustomRogueShootingManager.GetStringFromRole(Roles.Attacker)
            });
            CustomRogueShootingManager.AddCustomRogueShootingPlant(PlantID,cfg1);
            CustomRogueShootingManager.AddCustomExpertPlant(PlantID_Sniper2,cfg2);
            CustomRogueShootingManager.AddCustomEvolutionPathway(PlantType.Peashooter,PlantType.Peashooter,PlantType.SniperPea,PlantType.DoomSniper,PlantID);
        }
    }
    public class MyPluginInfo
    {
        public const string PluginGuid = "UltimateDoomSniper.Bepinex";
        public const string PluginName = "UltimateDoomSniper";
        public const string PluginVersion = CustomPlantClass.MyPluginInfo.TargetVersion;
    }
    [HarmonyPatch(typeof(GameLevel.RogueShooting.SniperPea))]
    public static class GameLevel_RogueShooting_SniperPeaPatch
    {
        [HarmonyPatch(nameof(GameLevel.RogueShooting.SniperPea.Buffs), MethodType.Getter)]
        [HarmonyPostfix]
        public static void GetBuffs_Postfix(ref Il2CppSystem.Collections.Generic.List<BaseBuff> __result)
        {
            foreach( var i in __result)
            {
                if(i is not null && i is UpgradeBuff u && u.targetType == PlantType.DoomSniper)
                {
                    __result.Remove(i);
                    break;
                }
            }
            __result.Add(new UpgradeBuff(PlantType.SniperPea,Plugin.PlantID));
        }
    }
}
