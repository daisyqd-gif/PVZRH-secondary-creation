global using BepInEx;
global using HarmonyLib;
global using System;
global using System.Reflection;
global using UnityEngine;
global using CustomPlantClass;
global using CustomPlantClass.CustomizeLib;
global using CustomPlantClass.Main;
global using CustomPlantClass.Runtime.Core;
global using CustomPlantClass.Runtime.Tasks;
global using CustomPlantClass.CustomizeLib.ExtensionData.Basic;
global using CustomPlantClass.RogueShootingManager;
global using GameLevel.RogueShooting;
global using Object = UnityEngine.Object;
global using static UltimateGarlicShooter.Plugin.DataContainer;
using CustomPlantClass.Level;
namespace UltimateGarlicShooter
{
    [BepInPlugin(MyPluginInfo.PluginGuid, MyPluginInfo.PluginName, MyPluginInfo.PluginVersion)]
    public class Plugin : ModPlugin
    {
        private AssetBundle assetBundle;
        public class DataContainer
        {
            public static ID Bullet1=-1;
            public static ID Bullet2=-1;
            public static ID Bullet_throw1=-1;
            public static ID Bullet_throw2=-1;
            public static ID Bullet3=-1;
            public static ID PlantId=-1;
            public static BuffID BulletBuff=-1;
            public static BuffID UnlockUpgradesBuff=-1;
            public static AdvBuff QBuff;
        }
        public override void InitializeMod()
        {
            // Load the AssetBundle containing your plant prefab(s)
            // Replace "abname" with your actual bundle name
            assetBundle = CustomCore.GetAssetBundle(
                Assembly.GetExecutingAssembly(),
                "UltimateGarlicShooter.bundle"
            );
            PlantId = DataMgr.AllocateID();
            Bullet1 = DataMgr.AllocateID();
            Bullet2 = DataMgr.AllocateID();
            Bullet_throw1 = DataMgr.AllocateID();
            Bullet_throw2 = DataMgr.AllocateID();
            Bullet3 = DataMgr.AllocateID();
        }
        public override void InitializePlants()
        {
            // Fill out the plant metadata
            BaseCustomPlantData Data = new BaseCustomPlantData
            (
                PlantId, // Automatically assigns a unique ID

                assetBundle.GetAsset<GameObject>("UltimateGarlicShooterPrefab"),   // Main plant prefab, must copy an original prefab and delete the script component and then edit
                assetBundle.GetAsset<GameObject>("UltimateGarlicShooterPreview"), new()
                    {
                    } // Card preview prefab, hirearchy must be this
                /*
                    root-> transform, spriterenderer
                    nothing else
                */
            )
            {

                Fusions = ListHelper.MirrorList([(PlantType.GarlicRepeater, PlantType.CherryThreePeater),(PlantType.DoubleCherry, PlantType.GarlicThreePeater)]), // Optional fusion recipes

                AttackInterval = 1f,   // Time between attacks (shooters only)
                ProduceInterval = 0f,  // Time between sun/production cycles
                AttackDamage = 300,      // Damage per attack
                MaxHealth = 300,       // Plant HP
                Cd = 30f,               // Card cooldown
                Sun = 675,               // Sun cost

                DefaultBullet = BulletType.Bullet_pea, // Shooter bullet type, use GetBulletType to retrieve in the basecustomplant class

                CanPF = true,     // Enable PF ability if the plant has one: override the ienumerator for a pf with damage immunity or override StartPF for a instant pf
                CanStarUp = true, // Enable Star-Up ability if the plant has one, retrieve using _plant.starUp

                CardColor = CardLevel.Gold, // Determines card rarity and UI color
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

                Name = "究极病毒双发射手",           // Plant name (shown in UI)
                AlmanacEntry = "临时描述无法反映当前属性"+StringFormatter.CreateAlmanacEntry("“病毒传染，生生不息”", null, ("樱桃三线射手", "蒜毒双发射手"), ("300x5x2", 1f), default, [
                    "每1秒向前方3行各发射2枚子弹，并投掷2枚子弹；",
                    "子弹击中后分裂10枚伤害为主子弹10%的子弹和1枚同主子弹伤害的半熟樱桃子弹，并留下毒瘴；",
                    "究极病毒双发射手在场时，所有毒瘴获得以下效果:\n"+
                    "·同时拥有病毒狙击手毒瘴和普通毒瘴的特性，并且每0.02秒释放1次伤害为300的小樱桃爆炸；\n"+
                    "·毒瘴伤害和存在时间×3；</color>\n",
                    "究极病毒双发射手初始等级为1级，每存在15秒进行1次升级，叠种豌豆射手则立即进行1次升级，等级最高为3级；"
                ],
                usageconditions:"旅行模式购买配方",
                flavor:"作为一个被所有植物避之唯恐不及的“零号传染源”，究极病毒双发射手总是自卑地缩在草坪的最角落，生怕自己的存在污染了这片净土。看着同伴们惊恐后退的身影，他难过地低下了头，小声嗫嚅道：“对不起……我只是想和大家在一起，没想到却成了挥之不去的瘟疫……”。但出乎意料的是，僵尸们还挺喜欢这种味道的……仅限小范围内")
                // Almanac description, use StringFormatter.CreateAlmanacEntry for automatic formatting
            };

            DataMgr.RegisterCustomPlant<Shooter, UltimateGarlicShooter>(Data);

            CustomCore.RegisterCustomBullet<Bullet_pea,Bullet_garlicCherryPea>
            (
                Bullet1,
                assetBundle.GetAsset<GameObject>("Bullet_garlicCherryPea")
            );

            CustomCore.RegisterCustomBullet<Bullet_pea,Bullet_garlicCherryPea_split>
            (
                Bullet2,
                assetBundle.GetAsset<GameObject>("Bullet_garlicCherryPea2")
            );

            CustomCore.RegisterCustomBullet<Bullet_cabbage,Bullet_garlicCherryPea_throw>
            (
                Bullet_throw1,
                assetBundle.GetAsset<GameObject>("Bullet_garlicCherryPea_throw")
            );

            CustomCore.RegisterCustomBullet<Bullet_cabbage,Bullet_garlicCherryPea_throw2>
            (
                Bullet_throw2,
                assetBundle.GetAsset<GameObject>("Bullet_garlicCherryPea_throw2")
            );

            CustomCore.RegisterCustomBullet<Bullet_cabbage,Bullet_garlicCherryPea_split_2>
            (
                Bullet3,
                assetBundle.GetAsset<GameObject>("Bullet_garlicCherryPea2_throw")
            );

            BaseCustomLevelData challengeData = new()
            {
                LevelType = LevelType.CustomLevel,
                LevelID = CustomLevelMgr.AllocateLevelID(),
                LevelName = "二创植物：究极病毒双发射手",
                LevelNameEn = "ultimategarlicshooterlevel",
                SceneType = SceneType.Day,
                MusicType = MusicType.Day,
                MaxWave = 40,
                ZombieTypes = [ ZombieType.GatlingPaper_c, ZombieType.LegionSniperZombie, ZombieType.LegionZombie, ZombieType.IronGargantuar, ZombieType.BlackElephantZombie, ZombieType.UltimatePaperZombie, ZombieType.BlackFootball_c2, ZombieType.UltimateGargantuar, ZombieType.UltimateFootballZombie ],
                MapRoadTypes = BaseCustomLevelData.CreateFullScreenLayout(BoxType_Short.G, 5, 10),
                selection = CustomLevelSelection.PreSelected,
                SelectTypes = [ PlantId, PlantType.GarlicRepeater, PlantType.CherryThreePeater, PlantType.DoubleCherry, PlantType.GarlicThreePeater, PlantType.Peashooter, PlantType.SuperMachineNut, PlantType.UltimateTallNut, PlantType.UltimateCabbage ],
                SunCounter = 2000,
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
            UnlockUpgradesBuff = CustomCore.RegisterCustomBuff
            (
                StringFormatter.FormatPlantBuff(
                    "平步青云",
                    ("究极病毒双发射手","解锁升级能力")
                ),BuffType.UltimateBuff,()=>true,5000,PlantId
            );

            BulletBuff = CustomCore.RegisterCustomBuff(
                StringFormatter.FormatPlantBuff(
                    "薪火相传",
                    ("究极病毒双发射手","母子弹可以分裂为2个同母子弹效果的子一代子弹，子一代可以分裂为2个子二代子弹，子二代子弹击中后释放1次樱桃爆炸")
                ),BuffType.UltimateBuff,()=>true,5000,PlantId
            );

            DataMgr.AddCustomStrongUltimatePlant(PlantId,StringFormatter.FormatStrongUltimateUnlockBuff("究极病毒双发射手", "樱桃三线射手", "蒜毒双发射手"),UnlockUpgradesBuff,BulletBuff);

            BaseBuff uBuff1 = CustomRogueShootingManager.MakeBuffType(new()
            {
                CustomPlantType = PlantId,
                CustomTitle = "强化：远程打击",
                CustomDescription = "锁定目标+1\n究极病毒双发射手将挑选僵尸并在其后方射出子弹",
                CustomBuffType = ShootingBuffType.UniqueUpgrade,
                CustomOnGet = () =>
                {
                    if (ShootingManager.Instance.TryGetPlant(PlantId, out var p))
                    {
                        p.shootingLevel ++;
                    }
                }
            });
            
            BaseBuff qBuff = CustomRogueShootingManager.MakeBuffType(new()
            {
                CustomPlantType = PlantId,
                CustomTitle = "质变：薪火相传",
                CustomDescription = "获得词条：薪火相传",
                CustomBuffType = ShootingBuffType.QualitativeChange,
                CustomOnGet = () =>
                {
                    BulletBuff.ActivateUlti();
                }
            });
            BaseConfig cfg = CustomRogueShootingManager.MakeConfigType(new()
            {
                CustomPlantType = PlantId,
                CustomBuffs = () => [new DamageBuff(PlantId), new SpeedBuff(PlantId), uBuff1, qBuff],
                CustomReinforcePlant = p =>
                {
                    p.ModifyDamage(PlantDamageAdder.Shooting,5f,false,new());
                    if (!UnlockUpgradesBuff.IsActiveUlti())
                    {
                        UnlockUpgradesBuff.ActivateUlti();
                    }
                },
                CustomRole = CustomRogueShootingManager.GetStringFromRole(Roles.Attacker)
            });
            BaseConfig cfg_base = CustomRogueShootingManager.MakeConfigType(new()
            {
                CustomPlantType = PlantType.GarlicRepeater,
                CustomBuffs = () => [new UpgradeBuff(PlantType.GarlicRepeater,PlantId)],
                CustomReinforcePlant = p =>
                {
                    p.AddSpeed(PlantSpeedAdder.Shooting,5f, new());
                    p.ModifyDamage(PlantDamageAdder.Shooting,14f,false,new());
                },
                CustomRole = CustomRogueShootingManager.GetStringFromRole(Roles.Attacker)
            });
            CustomRogueShootingManager.AddCustomRogueShootingPlant(PlantType.GarlicRepeater,cfg_base);
            CustomRogueShootingManager.AddCustomRogueShootingPlant(PlantId,cfg);
            CustomRogueShootingManager.InjectUpgradeBuff(RSConfigType.Peashooter,PlantType.GarlicRepeater);
            CustomRogueShootingManager.AddCustomEvolutionPathway(PlantType.Peashooter,PlantType.Peashooter,PlantType.GarlicRepeater,PlantId);
#nullable enable
            Action<Plant, Bullet,bool> a = (f,b,n) => 
                {
                    if(!n) return;
                    f.board.boardAction.SetDoom(0, 0, false, f.axis.transform.position, 3600, fromType: f.thePlantType);
                    Action<Zombie> action = (z) =>
                    {
                        z.AddPoisonLevel();
                        z.AddPoisonLevel();
                        z.AddPoisonLevel();
                        z.AddPoisonLevel();
                        z.AddPoisonLevel();
                        z.TakeDamage(f.attackDamage / 2, f.ToIDamageMaker(), DamageType.NormalAll, f.thePlantType);
                    };
                    f.board.boardAction.CreateCherryExplode(f.axis.transform.position, f.thePlantRow, CherryBombType.IceCharry, f.attackDamage, f.thePlantType, action);
                    var l = new[] { 0f, 60f, 120f, 180f, 240f, 300f };
                    foreach( var i in l )
                    {
                        PlantMgr.SetBullet(f,Bullet3,BulletMoveWay.Free,b.Damage,Vector2.zero,i);
                    }
                };
            ModRegistryManager.AddToRegistry<(BulletType, int, Action<Plant, Bullet,bool>?)>("CherryBullets", (Bullet1, 20, a));
            ModRegistryManager.AddToRegistry<(BulletType,int,Action<Plant, Bullet,bool>?)>("CherryBullets",(Bullet2,20,a));
            ModRegistryManager.AddToRegistry<(BulletType,int,Action<Plant, Bullet,bool>?)>("CherryBullets",(Bullet3,20,null));
            ModRegistryManager.AddToRegistry<(BulletType,int,Action<Plant, Bullet,bool>?)>("CherryBullets",(Bullet_throw1,20,a));
            ModRegistryManager.AddToRegistry<(BulletType,int,Action<Plant, Bullet,bool>?)>("CherryBullets",(Bullet_throw2,20,a));
        }
    }
    public class MyPluginInfo
    {
        public const string PluginGuid = "UltimateGarlicShooter.Bepinex";
        public const string PluginName = "UltimateGarlicShooter";
        public const string PluginVersion = CustomPlantClass.MyPluginInfo.TargetVersion;
    }
}
