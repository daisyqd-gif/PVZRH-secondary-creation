global using BepInEx;
global using CustomPlantClass.CustomizeLib;
global using HarmonyLib;
global using System.Reflection;
global using System.Collections;
global using UnityEngine;
global using UnityEngine.Rendering;
global using Unity.VisualScripting;
global using CustomPlantClass;
global using System.Collections.Generic;
global using CustomPlantClass.Main;
using CustomPlantClass.Level;
using CustomPlantClass.RogueShootingManager;
using GameLevel.RogueShooting;
using CustomPlantClass.Examples;
using AlmanacData;


namespace UltimateSniper
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : ModPlugin
    {
        public const string PluginGuid = "UltimateFlameGatling_Remade.Bepinex";
        public const string PluginName = "UltimateFlameGatling_Remade";
        public const string PluginVersion = CustomPlantClass.MyPluginInfo.TargetVersion;

        #region Custom GameObjects
        //public static GameObject FireMeteor2 = null;
        //public static GameObject ZombieBurn = null;
        public static GameObject FireStar = null;
        public static GameObject IceStar = null;
        //public static GameObject Doom1 = null;
        //public static GameObject Doom_Big = null;
        public static GameObject Doom_Big_Fire = null;
        #endregion

        #region Custom buffs
        public static BuffID Buff0 = -1;
        public static BuffID Buff1 = -1;
        public static BuffID Buff2 = -1;
        public static BuffID Buff_Curse = -1;
        public static BuffID Buff_Reverse = -1;
        #endregion
        public static AssetBundle assetBundle;
        #region ID getters
        public static ID UFlameGatling = DataMgr.AllocateID();
        public static ID UFlameSniper = DataMgr.AllocateID();
        public static ID BType_Flame = DataMgr.AllocateID();
        public static ID BType_FireFlame = DataMgr.AllocateID();
        public static ID BType_Explode = DataMgr.AllocateID();
        public static ID BType_Explode_Ice = DataMgr.AllocateID();
        public static ID Placeholder = DataMgr.AllocateID();
        public static ID Placeholder_2 = DataMgr.AllocateID();
        public static ID Doom_Big_Fire_ID = DataMgr.AllocateID();
        public static ID cherryType = DataMgr.AllocateID();
        public static ID ParticleID = DataMgr.AllocateID();
        public static ID Skin_Bullet_ultimateJalaPea = DataMgr.AllocateID();
        public static ID Skin_Bullet_dragonFlame = DataMgr.AllocateID();
        #endregion
        public override void InitializePlants()
        {

            #region Ultimate Sniper
            
            BaseCustomPlantData Data_Red = new BaseCustomPlantData(
                UltimateSniper.PLANT_ID,
                assetBundle.GetAsset<GameObject>("FireSniperPrefab"),
                assetBundle.GetAsset<GameObject>("FireSniperPreview"), new()
                    {
                        firePlant = true,
                        magnetPlant = true
                    })
            {
                Fusions = new(), // Optional fusion recipes

                AttackInterval = 3f,   // Time between attacks (shooters only)
                ProduceInterval = 0f,  // Time between sun/production cycles
                AttackDamage = 4000,      // Damage per attack
                MaxHealth = 300,       // Plant HP
                Cd = 1.5f,               // Card cooldown
                Sun = 2000,               // Sun cost

                DefaultBullet = BulletType.Bullet_pea, // Shooter bullet type, this is never used for now so just leave it as is.

                CanPF = false,     // Enable PF ability if the plant has one
                CanStarUp = true, // Enable Star-Up ability if the plant has one

                CardColor = CardLevel.Red, // Determines card rarity and UI color
                /*
                    White  = Normal plants
                    Green  = Fusion plants
                    Blue   = Super plants
                    Purple = Weak ultimate plants
                    Gold   = Strong ultimate plants
                    Red    = Special/Treasure mode plants
                */

                IsRainbowCard = false,  // Appears in the Rainbow Card menu
                IsUltimatePlant = true, // Travel-locked ultimate plant
                CardRepeatAmt = 1,       // How many copies appear in Rainbow Card menu

                Name = $"终极狙击射手",           // Plant name (shown in UI)
                AlmanacEntry = "精准狙杀型终极火力单位，每次射击都在积蓄能量。\n" +
                "<color=#3D1400>伤害：</color><color=red>高额单体伤害，具备处决能力</color>\n" +
                "<color=#3D1400>特性：</color><color=red>精准狙击 / 充能处决 / 星级强化后更快触发</color>\n" +
                "<color=#3D1400>特点：</color><color=red>①每次命中都会累积充能。\n" +
                "②达到阈值后可直接处决被狙击的僵尸（无视血量与伤害上限）。\n" +
                "③星级强化后处决所需命中数减少，爆发更频繁。</color>\n" +
                "<color=#3D1400>词条1：</color><color=red>终极瞄准：命中数达到上限后自动处决目标</color>\n" +
                "<color=#3D1400>词条2：</color><color=red>火线连锁：星级强化后触发小范围火焰爆炸</color>\n\n" +

                "<color=#3D1400>终极狙击豌豆说：</color><color=red>“我不需要扫射，也不需要乱枪。\n" +
                "只要一颗子弹，就能让战场安静下来。\n" +
                "僵尸们永远不知道下一发会落在谁的头上。”</color>\n\n"    // Almanac description (CN + EN recommended)
            };
            DataMgr.RegisterCustomPlant<SniperPea, UltimateSniper>(Data_Red);
            #endregion
            #region Skin
            CustomCore.RegisterCustomPlantSkin<UltimateJalaGatling>(
                PlantType.UltimateJalaGatling,
                assetBundle.GetAsset<GameObject>("SuperSnowGatlingPrefab"), // I forgot to rename the prefab. Evolution: super snow gatling -> its own plant -> now a skin
                assetBundle.GetAsset<GameObject>("SuperSnowGatlingPreview"),
                p =>
                {
                    p.shoot = p.transform.FindChild("GatlingPea_head/Shoot");
                    p.back =  p.transform.FindChild("Back/Back (1)").GetComponent<SpriteRenderer>();
                }
                //,new()
                //{
                //    (BulletType.Bullet_ultimateJalaPea, new() { assetBundle.GetAsset<GameObject>("Bullet_firePea_ultimate") }),
                //    (BulletType.Bullet_dragonFlame, new() { assetBundle.GetAsset<GameObject>("Bullet_cherryPea_ultimate_explosive") })
                //}
            );
            #endregion
            #region Ultimate Flame Gatling
            // Fill out the plant metadata
            BaseCustomPlantData Data = new(
                UFlameGatling,
                assetBundle.GetAsset<GameObject>("UltimateFlameGatlingPrefab"),
                assetBundle.GetAsset<GameObject>("UltimateFlameGatlingPreview"), new()
                    {
                        firePlant = true,
                        magnetPlant = true
                    })
            {
                Fusions = ListHelper.MirrorList(new([(PlantType.JalaGatling, PlantType.PortalDoom), (UFlameSniper, PlantType.Peashooter)])), // Optional fusion recipes

                AttackInterval = 1.5f,   // Time between attacks (shooters only)
                ProduceInterval = 0f,  // Time between sun/production cycles
                AttackDamage = 750,      // Damage per attack
                MaxHealth = 300,       // Plant HP
                Cd = 1.5f,               // Card cooldown
                Sun = 850,               // Sun cost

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
                IsUltimatePlant = true, // Travel-locked ultimate plant
                CardRepeatAmt = 1,       // How many copies appear in Rainbow Card menu

                Name = "究极炽焰机枪",           // Plant name (shown in UI)
                AlmanacEntry = "“燃尽，此身！”\n\n" +
                "<color=#3D1400>使用条件：</color><color=red>旅行模式</color>\n<color=#3D1400>融合配方：</color><color=red>火辣机枪射手+超时空毁灭菇</color>\n\n" +
                "<color=#3D1400>伤害:</color><color=red>450×4/1秒\n" +
                "<color=#3D1400>特点:</color>\n" +
                "<color=#3D1400>①</color><color=red>每次射击增加1点充能，充能达到50时点击召唤赤焰陨星；</color>\n" +
                "<color=#3D1400>②</color><color=red>子弹为僵尸附加灼烧状态，增加1点灼烧值，并使僵尸进入传送状态，增加5秒已等待时间,对进入传送状态的僵尸增加20×已等待时间的伤害,最多增加1500伤害，对不可进入传送状态的僵尸造成3倍伤害；\n" +
                "<color=#3D1400>③</color><color=red>灼烧状态:每1秒对僵尸所在格内的所有僵尸造成100×灼烧值（灼烧值最高18点）的灰烬伤害，若僵尸不处于红温状态，则受到的伤害×1.5倍（怒火攻心改为2.5倍）；</color>\n" +
                "<color=#3D1400>④</color><color=red>赤焰陨星:落地对全场僵尸造成3600点灰烬伤害，对进入传送状态的僵尸增加20×已等待时间的伤害,最多增加1500伤害，对不可进入传送状态的僵尸造成3倍伤害，并为僵尸附加灼烧和传送状态，增加1点灼烧值和10秒已等待时间，然后留下30个子弹；子弹同赤焰陨星，但伤害为1800。</color>\n" +
                "<color=#3D1400>词条1</color><color=red>:星火燎原:灼烧范围提升至3×3，灼烧值上限×3</color>\n<color=#3D1400>词条2:</color><color=red>飞沙走石:赤焰陨星的留下的子弹数量×3，所有子弹伤害×3</color>\n\n" +
                "<color=#3D1400>究极炽焰机枪原本只是个普通机枪射手，某天被僵尸踩了叶子后，气得把豌豆换成了火球，还拿了个全息底座让自己“飞”了起来。</color>"    // Almanac description (CN + EN recommended)
            };
            BaseCustomPlantData Data2 = new(
                UFlameSniper,
                assetBundle.GetAsset<GameObject>("UltimateFlameSniperPrefab"),
                assetBundle.GetAsset<GameObject>("UltimateFlameSniperPreview"), new()
                    {
                        firePlant = true,
                        magnetPlant = true
                    })
            {
                Fusions = ListHelper.MirrorTuple((UFlameGatling, PlantType.Peashooter)), // Optional fusion recipes

                AttackInterval = 1f,   // Time between attacks (shooters only)
                ProduceInterval = 0f,  // Time between sun/production cycles
                AttackDamage = 450,      // Damage per attack
                MaxHealth = 300,       // Plant HP
                Cd = 1.5f,               // Card cooldown
                Sun = 850,               // Sun cost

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
                IsUltimatePlant = true, // Travel-locked ultimate plant
                CardRepeatAmt = 1,       // How many copies appear in Rainbow Card menu

                Name = "究极炽焰狙击射手",           // Plant name (shown in UI)
                AlmanacEntry = "“燃尽，此身！”\n\n" +
                "尚未撰写\n<color=#3D1400>融合配方：</color><color=red>究极炽焰机枪+豌豆射手</color>"
            };

            // Register the plant and retrieve its ID
            DataMgr.RegisterCustomPlant<UltimateGatling, UltimateFlameGatling_Remade>(Data);
            CustomCore.TypeMgrExtra.IsFirePlant.Add(UFlameGatling);
            DataMgr.RegisterCustomPlant<FireSniper, UltimateFlameSniper>(Data2);
            CustomCore.TypeMgrExtra.IsFirePlant.Add(UFlameSniper);
            #endregion

            #region Bullets
            CustomCore.RegisterCustomBullet<Bullet_ultimateJalaPea>(Skin_Bullet_ultimateJalaPea, assetBundle.GetAsset<GameObject>("Bullet_firePea_ultimate"));
            CustomCore.RegisterCustomBullet<Bullet_dragonFlame>(Skin_Bullet_dragonFlame, assetBundle.GetAsset<GameObject>("Bullet_cherryPea_ultimate"));
            //CustomCore.RegisterCustomBullet<Bullet_superCherry, UltimateExplosivePea>(UltimateExplosivePea.BULLET_ID, assetBundle.GetAsset<GameObject>("Bullet_cherryPea_ultimate_explosive"));

            CustomCore.RegisterCustomBullet<Bullet_sword, FlamePea>(BType_Flame, assetBundle.GetAsset<GameObject>("Bullet_flamePea"));
            CustomCore.RegisterCustomBullet<Bullet_sword, FlamePea>(BType_FireFlame, assetBundle.GetAsset<GameObject>("Bullet_flamePea_fire"));
            CustomCore.RegisterCustomBullet<Bullet_sword, FlamePea_Explosive>(BType_Explode, assetBundle.GetAsset<GameObject>("Bullet_flamePea_Star"));
            #endregion

            #region misc
            DataMgr.RegisterCustomStarUp(UltimateSniper.PLANT_ID);

            /*
            CustomCore.RegisterSuperSkill(UltimateMegaGatlingPea.PLANT_ID, (Plant p) => 1000, (Plant p) =>
            {
                if (p.TryGetComponent<UltimateMegaGatlingPea>(out var comp))
                {
                    comp.plant.StartCoroutine(comp.SuperShoot_Custom());
                }
            });
            DataMgr.RegisterCustomStarUp(UltimateMegaGatlingPea.PLANT_ID); DataMgr.AddCustomStrongUltimatePlant
            (
                UFlameGatling,
                DataMgr.FormatStrongUltimateUnlockBuff("究极炽焰机枪", "火辣机枪射手", "超时空毁灭菇", "究极炽焰狙击射手", "豌豆射手", "豌豆射手"),
                Buff0, Buff1, BuffBgType.Day, UFlameSniper
            );
            */

            //DataMgr.AddCustomPlantUpgrade(PlantType.FireSniper, UltimateSniper.PLANT_ID, 5f);
            //DataMgr.AddCustomPlantUpgrade(UFlameGatling, UltimateMegaGatlingPea.PLANT_ID, 5f);
            #endregion

            BaseCustomLevelData challengeData = new()
            {
                LevelType = LevelType.CustomLevel,
                LevelID = CustomLevelMgr.AllocateLevelID(),
                LevelName = "二创植物：究极炽焰狙击小队",
                LevelNameEn = "ultimatesniperlevel",
                SceneType = SceneType.Day,
                MusicType = MusicType.Day,
                MaxWave = 40,
                ZombieTypes = [ ZombieType.LegionSniperZombie, ZombieType.LegionZombie, ZombieType.IronGargantuar, ZombieType.BlackElephantZombie, ZombieType.UltimatePaperZombie, ZombieType.BlackFootball_c, ZombieType.BlackFootball_c2, ZombieType.UltimateGargantuar, ZombieType.UltimateFootballZombie ],
                MapRoadTypes = BaseCustomLevelData.CreateFullScreenLayout(BoxType_Short.G, 5, 10),
                selection = CustomLevelSelection.PreSelected,
                SelectTypes = [ UltimateSniper.PLANT_ID, UFlameGatling, UFlameSniper, PlantType.JalaGatling, PlantType.PortalDoom, PlantType.Peashooter, PlantType.UltimateCabbage, PlantType.SuperMachineNut, PlantType.UltimateTallNut ],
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

            Log.LogInfo($"{PluginName} {PluginVersion} loaded.");
        }
        public override void InitializeBuffs()
        {
            Buff0 = CustomCore.RegisterCustomBuff(StringFormatter.FormatPlantBuff("星火燎原 II",("究极炽焰机枪","灼烧范围提升至3×3，灼烧值上限×3"),("究极炽焰狙击射手","同样效果")), BuffType.UltimateBuff, () => true, 3000, UFlameGatling, 1, BuffBgType.Day);
            Buff1 = CustomCore.RegisterCustomBuff(StringFormatter.FormatPlantBuff("飞沙走石",("究极炽焰机枪","赤焰陨星的留下的子弹数量×3，所有子弹伤害×3，当充能超过200时究极炽焰机枪将使用75充能召唤2个赤焰陨星"),("究极炽焰狙击射手","头像照要求 / 2")), BuffType.UltimateBuff, () => true, 3000, UFlameGatling, 1, BuffBgType.Day);
            (Buff_Curse, Buff2, BaseBuff wildfire1) = CustomRogueShootingManager.RegisterCustomCurseBuff("山火", "子弹失去传送效果。当灼烧造成100万伤害时， 反转诅咒。", "灼烧将传播", UFlameGatling, (p) => p.shootingCurse >= 1_000_000);
            (AdvBuff _, BaseBuff Buff1_2) = CustomRogueShootingManager.RegisterCustomQualitativeChangeBuff("飞沙走石", "究极炽焰机枪赤焰陨星的留下的子弹数量×3，所有子弹伤害×3，当充能超过200时究极炽焰机枪将使用75充能召唤2个赤焰陨星", UFlameGatling, () => TravelMgr.Instance.GetNormalBuff(Buff1));
            BaseBuff uBuff = CustomRogueShootingManager.MakeBuffType(new CustomRogueShootingBuff()
            {
                CustomPlantType = UFlameGatling,
                CustomTitle = "强化：灼烧",
                CustomDescription = "灼烧区域大小+1",
                CustomOnGet = delegate
                {
                    ZombieBurn_2.Radius += 1;
                },
                CustomBuffType = ShootingBuffType.UniqueUpgrade
            });
            BaseBuff uBuff2 = CustomRogueShootingManager.MakeBuffType(new CustomRogueShootingBuff()
            {
                CustomPlantType = UFlameGatling,
                CustomTitle = "强化：赤焰陨星",
                CustomDescription = "赤焰陨星所需子弹数量-10",
                CustomOnGet = delegate
                {
                    if (ShootingManager.Instance.TryGetPlant(UFlameGatling, out var plant) && plant != null && plant.TryGetComponent<UltimateFlameGatling_Remade>(out var p))
                    {
                        p.MeteorCD -= 10;
                    }
                },
                CustomBuffType = ShootingBuffType.UniqueUpgrade
            });
            BaseConfig config1 = CustomRogueShootingManager.MakeConfigType(new CustomRogueShootingConfig()
            {
                CustomPlantType = UFlameGatling,

                CustomBuffs = () => new() { new DamageBuff(UFlameGatling), new SpeedBuff(UFlameGatling), uBuff, uBuff2, Buff1_2, new StarUpBuff(UFlameGatling), wildfire1 },

                CustomReinforcePlant = (Plant plant) =>
                {
                    plant.ModifyDamage(PlantDamageAdder.Shooting, 14.0f, false, new Il2CppSystem.Nullable<float>(float.MaxValue));
                },

                CustomRole = CustomRogueShootingManager.GetStringFromRole(Roles.Attacker)
            });
            CustomRogueShootingManager.AddCustomRogueShootingPlant(UFlameGatling, config1);
            CustomRogueShootingManager.InjectUpgradeBuff(RSConfigType.JalaGatling, UFlameGatling);
            CustomRogueShootingManager.AddCustomEvolutionPathway(PlantType.Peashooter, PlantType.Peashooter, PlantType.JalaGatling, UFlameGatling);
        }
        public override void InitializeMod()
        {
            assetBundle = CustomCore.GetAssetBundle(Assembly.GetExecutingAssembly(), "ultimatesniper");
            UltimateSniper.PLANT_ID = DataMgr.AllocateID();
            //UltimateMegaGatlingPea.PLANT_ID = DataMgr.AllocateID();
            #region GameObject assignment
            //FireMeteor2 = assetBundle.GetAsset<GameObject>("BigStar");
            //FireMeteor2.AddComponent<FireMeteor>();
            //FireMeteor2.GetComponent<SortingGroup>().sortingLayerName = "fog";

            //ZombieBurn = assetBundle.GetAsset<GameObject>("ZombieBurn");
            //ZombieBurn.AddComponent<Burn>();
            //ZombieBurn.GetComponent<SortingGroup>().sortingLayerName = "fog";

            //Doom1 = assetBundle.GetAsset<GameObject>("Doom_bright");
            //Doom1.AddComponent<CustomParticle>();
            //CustomCore.RegisterCustomParticle(Doom1_ID, Doom1);

            //Doom_Big = assetBundle.GetAsset<GameObject>("Doom_bright_big");
            //Doom_Big.AddComponent<CustomParticle>();
            //CustomCore.RegisterCustomParticle(Doom_Big_ID, Doom_Big);

            Doom_Big_Fire = assetBundle.GetAsset<GameObject>("Doom_fire_big");
            Doom_Big_Fire.AddComponent<CustomParticle>();
            CustomCore.RegisterCustomParticle(Doom_Big_Fire_ID, Doom_Big_Fire);

            FireStar = assetBundle.GetAsset<GameObject>("BigFlameStar");
            FireStar.AddComponent<FireStar>();
            FireStar.GetComponent<SortingGroup>().sortingLayerName = "fog";

            CustomCore.RegisterCustomParticle(ParticleID, assetBundle.GetAsset<GameObject>("ShootFire"));

            CustomCore.RegisterCustomCherry(cherryType, assetBundle.GetAsset<GameObject>("BombCloud_bright"));
            #endregion

            UltimateTorchBehaviour.AddBulletToPool(BType_Flame, BType_FireFlame);
        }
    }
    [HarmonyPatch(typeof(Zombie), nameof(Zombie.GetDamage))]
    public class ZombieGetDamagePatch
    {
        [HarmonyPrefix]
        public static void Prefix(Zombie __instance, DamageType theDamageType, ref int theDamage)
        {
            if (__instance.TryGetComponent<ZombieBurn_2>(out var _) && !__instance.effects.ContainsKey(EffectType.Freeze))
            {
                if (Lawnf.TravelAdvanced((AdvBuff)15))
                {
                    theDamage = Mathf.CeilToInt(theDamage * 2.5f);
                    return;
                }
                theDamage = Mathf.CeilToInt(theDamage * 1.5f);
            }
        }
    }
    [HarmonyPatch(typeof(Lawnf), nameof(Lawnf.GetName), [typeof(PlantType)])]
    public class Lawnf_GetName_Patch
    {
        [HarmonyPrefix]
        public static bool Prefix(PlantType thePlantType, ref string __result)
        {
            if (thePlantType == PlantType.UltimateJalaGatling && SkinMgr.IsPlantSkinEnable(thePlantType))
            {
                __result = "终极炽焰机枪射手";
                return false;
            }
            return true;
        }
    }
    [HarmonyPatch(typeof(UltimateJalaGatling), nameof(UltimateJalaGatling.GetBulletType))]
    public class UltimateJalaGatling_GetBulletType_Patch
    {
        [HarmonyPrefix]
        public static bool Prefix(UltimateJalaGatling __instance, ref BulletType __result)
        {
            if (SkinMgr.IsPlantSkinEnable(__instance.thePlantType))
            {
                __result = __instance.dragonMode ? Plugin.Skin_Bullet_dragonFlame : Plugin.Skin_Bullet_ultimateJalaPea;
                return false;
            }
            return true;
        }
    }
    [HarmonyPatch(typeof(AlmanacDataLoader), nameof(AlmanacDataLoader.GetPlantData))]
    public class AlmanacDataLoader_GetPlantData_Patch
    {
        [HarmonyPrefix]
        public static void Postfix(PlantType type, ref PlantInfo __result)
        {
            if (__result != null && type == PlantType.UltimateJalaGatling && SkinMgr.IsPlantSkinEnable(type))
            {
                __result.name = "终极炽焰机枪射手";
                __result.introduce = "<color=#3D1400>获得真实火焰力量的究极炽焰机枪</color>";
                __result.info = "散射子弹凝聚明火，觉醒状态下发射炽焰子弹。\n\n"+
                "<color=#3D1400>使用条件：</color><color=red>神秘模式</color>\n"+
                "<color=#3D1400>伤害：</color><color=red>300×10/0.33秒\n"+
                "1500×5/0.66秒（炽焰子弹）</color>\n<color=#3D1400>特点：</color><color=red>点击可切换攻击模式。子弹均在±15°内散射</color>\n"+
                "<color=#A86A44>散射模式：</color><color=red>每轮获取1能量</color>\n"+
                "<color=#A86A44>炽焰模式：</color><color=red>每轮消耗3能量。子弹无限穿透，最多飞行5格</color>";
            }
        }
    }
}
