using BepInEx;
using System;
using System.Reflection;
using UnityEngine;
using System.Threading.Tasks;
using CustomPlantClass.Main;
using CustomPlantClass.CustomizeLib;
using CustomPlantClass.Runtime.Tasks;
using CustomPlantClass.Runtime.Core;
using CustomPlantClass;
using Random = UnityEngine.Random;
using static SuperUltimateGatling.Plugin.DataContainer;
using CustomPlantClass.Examples;
using CustomPlantClass.Level;
namespace SuperUltimateGatling
{
    [BepInPlugin(MyPluginInfo.PluginGuid, MyPluginInfo.PluginName, MyPluginInfo.PluginVersion)]
    public class Plugin : ModPlugin
    {
        private AssetBundle assetBundle;
        public class DataContainer
        {
            public static ID PlantId=-1;
        }
        public override void InitializeMod()
        {
            // Load the AssetBundle containing your plant prefab(s)
            // Replace "abname" with your actual bundle name
            assetBundle = CustomCore.GetAssetBundle(
                Assembly.GetExecutingAssembly(),
                "superultimategatling"
            );
            PlantId = DataMgr.AllocateID();
        }
        public override void InitializePlants()
        {
            // Fill out the plant metadata
            BaseCustomPlantData Data = new BaseCustomPlantData
            (
                PlantId, // Automatically assigns a unique ID

                assetBundle.GetAsset<GameObject>("UltimateSuperGatlingPrefab"),   // Main plant prefab, must copy an original prefab and delete the script component and then edit
                assetBundle.GetAsset<GameObject>("UltimateSuperGatlingPreview"),new() // Card preview prefab, hirearchy must be this
                /*
                    root-> transform, spriterenderer
                    nothing else
                */
            )
            {

                Fusions = ListHelper.MirrorTuple((PlantType.SuperCherryGatling,PlantType.UltimateGatling)), // Optional fusion recipes

                AttackInterval = 1.5f,   // Time between attacks (shooters only)
                ProduceInterval = 0f,  // Time between sun/production cycles
                AttackDamage = 300,      // Damage per attack
                MaxHealth = 300,       // Plant HP
                Cd = 7.5f,               // Card cooldown
                Sun = 1000,               // Sun cost

                DefaultBullet = BulletType.Bullet_superCherry, // Shooter bullet type, use GetBulletType to retrieve in the basecustomplant class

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

                Name = "xxx",           // Plant name (shown in UI)
                AlmanacEntry = "xxx"    // Almanac description, use DataMgr.CreateAlmanacEntry for automatic formatting
            };

            DataMgr.RegisterCustomPlant<Plant, SuperUltimateGatling>(Data);

            BaseCustomLevelData challengeData = new()
            {
                LevelType = LevelType.CustomLevel,
                LevelID = CustomLevelMgr.AllocateLevelID(),
                LevelName = "二创植物：超级究极机枪射手",
                LevelNameEn = "superultimategatlinglevel",
                SceneType = SceneType.Day,
                MusicType = MusicType.Day,
                MaxWave = 40,
                ZombieTypes = [ ZombieType.GatlingPaper_c, ZombieType.LegionSniperZombie, ZombieType.LegionZombie, ZombieType.IronGargantuar, ZombieType.BlackElephantZombie, ZombieType.UltimatePaperZombie, ZombieType.BlackFootball_c2, ZombieType.UltimateGargantuar, ZombieType.UltimateFootballZombie ],
                MapRoadTypes = BaseCustomLevelData.CreateFullScreenLayout(BoxType_Short.G, 5, 10),
                selection = CustomLevelSelection.PreSelected,
                SelectTypes = [ PlantId, PlantType.SuperCherryGatling, PlantType.UltimateGatling, PlantType.CherryBomb, PlantType.Peashooter, PlantType.UltimateCabbage, PlantType.SuperMachineNut, PlantType.UltimateTallNut ],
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
    }

    // Your custom plant class. Put this into its own file if it gets too big
    // You can leave it empty or override BaseCustomPlant methods for custom behavior.
    public class SuperUltimateGatling : SuperHypnoGatling_Example
    {
        public override BulletType GetBulletType() => BulletType.Bullet_superCherry;
        public override Transform FindShoot() => transform.FindChild("Shoot");
        public Transform shoot3;
        public override void Awake()
        {
            base.Awake();
            _plant.shoot2 = transform.FindChild("CherryBomb_leftstem/UltimateGatlingBloverPrefab/PeaShooter_Head/Shoot");
            shoot3 = transform.FindChild("CherryBomb_leftstem/UltimateGatlingBloverPrefab_1/PeaShooter_Head/Shoot");
            GetComponent<Animator>().enabled = true;
        }
        public override void OnSpawn()
        {
            if (Lawnf.TravelUltimate((UltiBuff)3))
            {
                _plant.AddSpeed(PlantSpeedAdder.CherryFastShoot,2,new());
            }
        }
        public override Bullet Shoot_Custom()
        {
            if (PlantMgr.GetPercent(2f) || (Lawnf.TravelUltimate((UltiBuff)50) && PlantMgr.GetPercent(6f)))
            {
                StartPF();
            }
            if (_plant.starUp)
            {
                StarShoot();
            }
            PlantMgr.SetBullet(_plant, _plant.shoot2.position, GetBulletType(), BulletMoveWay.MoveRight);
            PlantMgr.SetBullet(_plant, shoot3.position, GetBulletType(), BulletMoveWay.MoveRight);
            return PlantMgr.SetBullet(_plant, GetBulletType(), BulletMoveWay.MoveRight);
        }
        public void StarShoot()
        {
            PlantMgr.SetBullet(_plant, _plant.shoot2.position, GetBulletType(), BulletMoveWay.SuperGatling,rotation:45).normalSpeed /= 2;
            PlantMgr.SetBullet(_plant, shoot3.position, GetBulletType(), BulletMoveWay.SuperGatling,rotation:45).normalSpeed /= 2;
            PlantMgr.SetBullet(_plant, GetBulletType(), BulletMoveWay.SuperGatling,rotation:45).normalSpeed /= 2;
            PlantMgr.SetBullet(_plant, _plant.shoot2.position, GetBulletType(), BulletMoveWay.SuperGatling,rotation:35).normalSpeed /= 2;
            PlantMgr.SetBullet(_plant, shoot3.position, GetBulletType(), BulletMoveWay.SuperGatling,rotation:35).normalSpeed /= 2;
            PlantMgr.SetBullet(_plant, GetBulletType(), BulletMoveWay.SuperGatling,rotation:35).normalSpeed /= 2;
            PlantMgr.SetBullet(_plant, _plant.shoot2.position, GetBulletType(), BulletMoveWay.SuperGatling,rotation:-45).normalSpeed /= 2;
            PlantMgr.SetBullet(_plant, shoot3.position, GetBulletType(), BulletMoveWay.SuperGatling,rotation:-45).normalSpeed /= 2;
            PlantMgr.SetBullet(_plant, GetBulletType(), BulletMoveWay.SuperGatling,rotation:-45).normalSpeed /= 2;
            PlantMgr.SetBullet(_plant, _plant.shoot2.position, GetBulletType(), BulletMoveWay.SuperGatling,rotation:-35).normalSpeed /= 2;
            PlantMgr.SetBullet(_plant, shoot3.position, GetBulletType(), BulletMoveWay.SuperGatling,rotation:-35).normalSpeed /= 2;
            PlantMgr.SetBullet(_plant, GetBulletType(), BulletMoveWay.SuperGatling,rotation:-35).normalSpeed /= 2;
        }
        protected override async Task SuperShoot_Async()
        {
            try
            {
                _plant.anim.SetBoolString("shooting", true);
                for (int i = 0; i < 250; i++)
                {
                    for (int j = 0; j < 5; j++)
                    {
                        PlantMgr.SetBullet
                        (
                            _plant,
                            GetBulletType(),
                            GetBulletMoveWayPF_SuperGatling(),
                            AttackDamage,
                            new Vector2(0, Random.Range(-0.15f, 0.15f)), Random.Range(-15f, 15f)
                        ).normalSpeed = Random.Range(12f, 14f);
                        PlantMgr.SetBullet
                        (
                            _plant,
                            _plant.shoot2.position,
                            GetBulletType(),
                            GetBulletMoveWayPF_SuperGatling(),
                            AttackDamage,
                            new Vector2(0, Random.Range(-0.15f, 0.15f)), Random.Range(-15f, 15f)
                        ).normalSpeed = Random.Range(12f, 14f);
                        PlantMgr.SetBullet
                        (
                            _plant,
                            shoot3.position,
                            GetBulletType(),
                            GetBulletMoveWayPF_SuperGatling(),
                            AttackDamage,
                            new Vector2(0, Random.Range(-0.15f, 0.15f)), Random.Range(-15f, 15f)
                        ).normalSpeed = Random.Range(12f, 14f);
                    }
                    if (_plant.starUp)
                    {
                        StarShoot();
                    }
                    _plant.thePlantAttackCountDown = 10f;
                    await DelayTask.DelayScaled(0.02f,()=>_plant.attributeSpeed,token);
                }
                _plant.thePlantAttackCountDown = 0.05f;
                _plant.anim.SetBoolString("shooting", false);
            }
            catch( Exception e)
            {
                ModLogger.LogError(e);
            }
        }
    }

    public class MyPluginInfo
    {
        public const string PluginGuid = "SuperUltimateGatling.Bepinex";
        public const string PluginName = "SuperUltimateGatling";
        public const string PluginVersion = CustomPlantClass.MyPluginInfo.TargetVersion;
    }
}
