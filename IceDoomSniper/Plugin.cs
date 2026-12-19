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
global using static IceDoomSniper.Plugin.DataContainer;
using CustomPlantClass.Runtime.Core;
using CustomPlantClass.Examples;
using CustomPlantClass.CustomizeLib.ExtensionData.Basic;
using System.Linq;
using Object = UnityEngine.Object;
using CustomPlantClass.Runtime.Tasks;
namespace IceDoomSniper
{
    [BepInPlugin(MyPluginInfo.PluginGuid, MyPluginInfo.PluginName, MyPluginInfo.PluginVersion)]
    public class Plugin : ModPlugin
    {
        private AssetBundle assetBundle1;
        private AssetBundle assetBundle2;
        public static GameObject IceDoomBomb = null;
        public class DataContainer
        {
            public static ID PlantId_Sniper=-1;
            public static ID PlantId_Gatling=-1;
            public static ID Bullet_small=-1;
            public static ID Bullet_big=-1;
            public static BuffID buff1 = -1;
            public static BuffID buff2 = -1;
        }
        public override void InitializeMod()
        {
            // Load the AssetBundle containing your plant prefab(s)
            // Replace "abname" with your actual bundle name
            assetBundle1 = CustomCore.GetAssetBundle(
                Assembly.GetExecutingAssembly(),
                "icedoomsniperpea"
            );
            assetBundle2 = CustomCore.GetAssetBundle(
                Assembly.GetExecutingAssembly(),
                "icedoomsupergatling"
            );
            PlantId_Sniper=DataMgr.AllocateID();
            PlantId_Gatling=DataMgr.AllocateID();
            Bullet_small=DataMgr.AllocateID();
            Bullet_big=DataMgr.AllocateID();
            IceDoomBomb = assetBundle1.GetAsset<GameObject>("IceDoomBomb");
            IceDoomBomb.gameObject.AddComponent<IceDoomBomb>();
        }
        public override void InitializePlants()
        {
            // Fill out the plant metadata
            BaseCustomPlantData Data1 = new BaseCustomPlantData
            (
                PlantId_Sniper, // Automatically assigns a unique ID

                assetBundle1.GetAsset<GameObject>("IceDoomSniperPeaPrefabSkin"),   // Main plant prefab, must copy an original prefab and delete the script component and then edit
                assetBundle1.GetAsset<GameObject>("IceDoomSniperPeaPreviewSkin"), // Card preview prefab, hirearchy must be this
                /*
                    root-> transform, spriterenderer
                    nothing else
                */
                new()
                {
                    icePlant = true
                }
            )
            {

                Fusions = 
                ListHelper.MirrorList([
                    (PlantType.SniperPea, PlantType.IceDoom),
                    (PlantType.DoomSniper, PlantType.IceShroom),
                    (PlantType.Peashooter, PlantId_Gatling)
                ]), // Optional fusion recipes

                AttackInterval = 3f,   // Time between attacks (shooters only)
                ProduceInterval = 0f,  // Time between sun/production cycles
                AttackDamage = 600,      // Damage per attack
                MaxHealth = 300,       // Plant HP
                Cd = 7.5f,               // Card cooldown
                Sun = 800,               // Sun cost

                DefaultBullet = BulletType.Bullet_pea, // Shooter bullet type, use GetBulletType to retrieve in the basecustomplant class

                CanPF = false,     // Enable PF ability if the plant has one: override the ienumerator for a pf with damage immunity or override StartPF for a instant pf
                CanStarUp = false, // Enable Star-Up ability if the plant has one, retrieve using _plant.starUp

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

                Name = "究极冷寂狙击射手",           // Plant name (shown in UI)
                AlmanacEntry = "静寂无声中发射附带炸药的狙击，同时第二发将其引爆，造成范围杀伤效果。\n\n" +
                "<color=#3D1400>贴图作者：@林秋-AutumnLin</color>\n" +
                "<color=#3D1400>伤害：</color><color=red>伤害：600x2/3秒</color>\n" +
                "<color=#3D1400>特点：</color>\n"+
                "<color=#3D1400>①</color><color=red>特点同狙击射手，每次攻击赋予100冻结值，对冻结的僵尸伤害x4</color>\n" +
                "<color=#3D1400>②</color><color=red>每轮发射中第1发安装冰毁炸弹，第2发命中拥有冰毁炸弹的僵尸会将其引爆，造成伤害为1800点的寒冰爆炸效果，若未引爆，3秒种后自动引爆并造成600点伤害</color>\n" +
                "<color=#3D1400>③</color><color=red>每11发安装超级冰毁炸弹，第12发引爆射击造成超级爆头造成1000万伤害（对于领袖将造成10000点伤害），随后释放7200点的寒冰毁灭菇爆炸</color>\n" +
                "<color=#3D1400>融合配方：</color><color=red>狙击射手+寒冰菇+毁灭菇</color>\n"
            };
            // Fill out the plant metadata
            BaseCustomPlantData Data2 = new BaseCustomPlantData
            (
                PlantId_Gatling, // Automatically assigns a unique ID

                assetBundle2.GetAsset<GameObject>("IcedoomSuperGatlingPrefab"),   // Main plant prefab, must copy an original prefab and delete the script component and then edit
                assetBundle2.GetAsset<GameObject>("IcedoomSuperGatlingPreview"), // Card preview prefab, hirearchy must be this
                /*
                    root-> transform, spriterenderer
                    nothing else
                */
                new()
                {
                    icePlant = true
                }
            )
            {

                Fusions = 
                ListHelper.MirrorList([
                    (PlantType.SuperGatling, PlantType.IceDoom),
                    (PlantType.Peashooter, PlantId_Sniper)
                ]), // Optional fusion recipes

                AttackInterval = 1.5f,   // Time between attacks (shooters only)
                ProduceInterval = 0f,  // Time between sun/production cycles
                AttackDamage = 300,      // Damage per attack
                MaxHealth = 300,       // Plant HP
                Cd = 7.5f,               // Card cooldown
                Sun = 800,               // Sun cost

                DefaultBullet = Bullet_small, // Shooter bullet type, use GetBulletType to retrieve in the basecustomplant class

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

                Name = "究极冷寂机枪射手",           // Plant name (shown in UI)
                AlmanacEntry = "但我的子弹，能冻结整个战场！\n"+
                "<color=#3D1400>画师：</color><color=red>@搞笑的小毛线</color>\n"+
                "<color=#3D1400>攻击：</color><color=red>200*6/2秒</color>\n"+
                "<color=#3D1400>特点：</color>\n"+
                "<color=#3D1400>①</color><color=red>每次发射6颗冰毁子弹<color=#3D1400>\n"+
                "<color=#3D1400>②</color><color=red>3%概率发射扇形子弹且子弹伤害翻倍<color=#3D1400>\n"+
                "<color=#3D1400>③</color><color=red>有1%概率在场上生成冰毁灭菇冻结全场僵尸并造成1800伤害</color>\n"+
                "<color=#3D1400>融合配方：</color><color=red>超级机枪射手+寒冰毁灭菇</color>"
            };

            DataMgr.RegisterCustomPlant<SniperPea, IceDoomSniper>(Data1);
            DataMgr.RegisterCustomPlant<Plant, IceDoomSuperGatling>(Data2);

            buff1 = CustomCore.RegisterCustomBuff(new BuffConfig
            {
                almanac = AlmanacBuffType.StrongUltimate,
                backGround = BuffBgType.Day,
                cost = 5000,
                desc = StringFormatter.FormatUpgradablePlantBuff(
                    "精装炸弹",
                    ("冷寂狙击射手","冰毁炸弹爆炸的伤害x3"),
                    "每次引爆都造成寒冰毁灭菇爆炸，引爆时有50%概率触发超级爆头，并附带10%韧性的伤害",
                    ("究极冷寂机枪射手","伤害x3"),
                    "引爆时有50%概率击中弱点，并附带10%韧性的伤害"),//"精装炸弹：冰毁炸弹爆炸的伤害x3，冰毁炸弹引爆后会为附近的僵尸挂上冰毁炸弹。2级时，每次引爆都造成寒冰毁灭菇爆炸，引爆时有50%概率触发超级爆头，并附带10%韧性的伤害",
                iconPlant = PlantId_Sniper,
                maxLevel = 2,
                type = BuffType.UltimateBuff,
                probably = true
            });
            buff2 = CustomCore.RegisterCustomBuff(new BuffConfig()
            {
                almanac = AlmanacBuffType.StrongUltimate,
                backGround = BuffBgType.Day,
                cost = 5000,
                desc = StringFormatter.FormatPlantBuff(
                    "夜影暗袭",
                    ("冷寂狙击射手","冰毁狙击射手每11发将锁定场上韧性上限最高的僵尸。每轮攻击有概率触发连狙"),
                    ("究极冷寂机枪射手","射扇形子弹概率x5")),//"夜影暗袭：冰毁狙击射手每11发将锁定场上韧性上限最高的僵尸。每轮攻击有概率触发连狙",
                iconPlant = PlantId_Sniper,
                type = BuffType.UltimateBuff,
                probably = true
            });

            DataMgr.AddCustomStrongUltimatePlant(PlantId_Sniper,StringFormatter.FormatStrongUltimateUnlockBuff("冷寂狙击射手","狙击射手","寒冰毁灭菇","究极冷寂机枪射手","豌豆射手","豌豆射手"),buff1,buff2,BuffBgType.Day,PlantId_Gatling);

            BaseCustomLevelData challengeData = new()
            {
                LevelType = LevelType.CustomLevel,
                LevelID = CustomLevelMgr.AllocateLevelID(),
                LevelName = "二创植物：究极冷寂狙击小队",
                LevelNameEn = "icedoomsniperlevel",
                SceneType = SceneType.Snow,
                MusicType = MusicType.Day,
                MaxWave = 40,
                ZombieTypes = [ ZombieType.LegionSniperZombie, ZombieType.LegionZombie, ZombieType.IronGargantuar, ZombieType.BlackElephantZombie, ZombieType.UltimatePaperZombie, ZombieType.BlackFootball_c, ZombieType.BlackFootball_c2, ZombieType.UltimateGargantuar, ZombieType.UltimateFootballZombie ],
                MapRoadTypes = BaseCustomLevelData.CreateFullScreenLayout(BoxType_Short.G, 5, 10),
                selection = CustomLevelSelection.PreSelected,
                SelectTypes = [ PlantId_Sniper, PlantId_Gatling, PlantType.SniperPea, PlantType.IceDoom, PlantType.DoomSniper, PlantType.IceShroom, PlantType.SuperGatling, PlantType.Peashooter, PlantType.UltimateCabbage, PlantType.UltimateTallNut ],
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
    public class IceDoomSniper : SniperPea_Example
    {
        public async void CreateBomb(int count, Zombie z)
        {
            try
            {
                if (!(Board.Instance != null && Board.Instance.boardTag.rogueShooting)) return; // 如果不是诸神
                var zombie = z;
                var visited = new HashSet<Zombie>() { z };
                for (int i = 0; i < count; ++i)
                {
                    await DelayTask.Delay(0.15f);
                    var list = Lawnf.GetAllZombies().ToArray().
                                Where(z => z.IsObjExist()).
                                Where(z => (z.GetData("HasIceDoomBomb") == null || !(bool)z.GetData("HasIceDoomBomb")) && z.Alive).
                                OrderBy(visited.Contains).
                                ThenBy(_ => Guid.NewGuid()).ToList();
                    if (list.Count > 0) zombie = list[0];
                    else continue;
                    if (plant == null) continue;
                    zombie.AddIceDoomBomb(plant,true);
                    visited.Add(zombie);
                }
            }
            catch(Exception e)
            {
                ModLogger.LogError(e);
            }
        }
    }
    public static class ZombieExt
    {
        extension(Zombie zombie)
        {
            public IceDoomBomb AddIceDoomBomb(Plant plant, bool immediateBomb = true)
            {
                var position = zombie.axis.position;
                position.y += 0.9f;
                var bomb = Object.Instantiate(Plugin.IceDoomBomb, position, Quaternion.identity).GetComponent<IceDoomBomb>();
                if (!bomb.IsObjExist()) return null;
                bomb.transform.SetParent(zombie.board.transform, true);
                bomb.zombie = zombie;
                bomb.parent = true;
                bomb.plant = plant;
                bomb.damage = plant.attackDamage / 10;
                zombie.HasIceDoomBomb = true;
                if(immediateBomb)bomb.Bomb();
                return bomb;
            }
            public bool HasIceDoomBomb
            {
                get => zombie.GetData<bool>("HasIceDoomBomb");
                set => zombie.SetData("HasIceDoomBomb", value);
            }

        }
    }
    public class IceDoomBomb : MonoBehaviour
    {
        public static bool isRogueShooting => Board.Instance != null ? Board.Instance.boardTag.rogueShooting : false;
        public static int bombCount
        {
            get
            {
                //if (!isRogueShooting) return 0;
                //if (ShootingManager.Instance.TryGetPlant(PlantId_Sniper, out var plant)) return plant.GetComponent<IceDoomSniperPea>().bomb;
                return 0;
            }
        }

        public int damage = 600;
        public bool parent = true;
        public Zombie zombie = null;
        public Plant plant = null;
        public bool destroy = false;

        public static int GetDamage(int origin) => origin * (1 + bombCount);

        public void Die()
        {
            try
            {
                if (zombie.IsObjExist())
                {
                    zombie.HasIceDoomBomb = false;
                    if (Board.Instance.IsObjExist())
                    {
                        int dmg = Lawnf.TravelAdvanced(buff1) ? damage * 3 : damage;
                        Action<Zombie> action = (z) =>
                        {
                            z.SetCold(10f);
                            z.AddfreezeLevel(50);
                            // 冰樱伤害
                            int inDmg = dmg;
                            if (z.GetAttrTimers().freezeTimer > 0f)
                                inDmg *= 4;
                            z.TakeDamage(DamageType.Normal, GetDamage(inDmg/* + Shooting_IceDoomSniperPea.ExtraDamage(zombie)*/), PlantId_Sniper);
                        };
                        var totalHealth = zombie.theHealth + zombie.theFirstArmorHealth + zombie.theSecondArmorHealth;
                        if (MultiLevelBuff.TravelCustomBuffLevel(BuffType.UltimateBuff, (int)buff1) == 2)
                        {
                            var damage = zombie.GetDamage((int)(totalHealth * 0.1f) + 1, DamageType.Normal, false);
                            if (zombie.theZombieType != ZombieType.TrainingDummy)
                            {
                                zombie.theHealth -= damage.SafeToInt();
                                zombie.theFirstArmorHealth -= damage.SafeToInt();
                                zombie.theSecondArmorHealth -= damage.SafeToInt();
                                UpdateHealth(zombie);
                            }
                            else // 假人造成伤害
                                zombie.TakeDamage(DamageType.IceAll, GetDamage(damage.SafeToInt()/* + Shooting_IceDoomSniperPea.ExtraDamage(zombie)*/).SafeToInt(), PlantId_Sniper);
                        }
                        else // 不拥有二级词条时造成伤害
                        {
                            IEnumerator MakeDamage()
                            {
                                yield return null;
                                if (zombie.IsObjExist())
                                {
                                    foreach (var child in zombie.transform.GetComponentsInChildren<Transform>(true))
                                        if (!child.IsObjExist()) yield break;
                                }
                                zombie.TakeDamage(DamageType.IceAll, GetDamage((int)(totalHealth * 0.05f) + 1/* + Shooting_IceDoomSniperPea.ExtraDamage(zombie)*/), PlantId_Sniper);
                                yield break;
                            }
                            if (zombie.IsObjExist() && zombie.isActiveAndEnabled && zombie.gameObject.active)
                                zombie.StartCoroutine(MakeDamage());
                        }
                        Board.Instance.boardAction.CreateCherryExplode(transform.position, zombie.theZombieRow, CherryBombType.IceCharry, dmg, action: action, fromType: PlantId_Sniper);
                    }
                    //if (Lawnf.TravelAdvanced(buff1)) Diffusion();
                }
                Destroy(gameObject);
            }
            catch (Exception) { }
        }

        public void Start()
        {
            try
            {
                if (!zombie.IsObjExist())
                    return;
                if (zombie.HasIceDoomBomb)
                {
                    Destroy(gameObject);
                    return;
                }
                zombie.HasIceDoomBomb = true;
            }
            catch (Exception) { }
        }

        public void Diffusion()
        {
            try
            {
                if (!parent)
                    return;

                foreach (var collider in Physics2D.OverlapCircleAll(transform.position, 1f, zombie.zombieLayer))
                {
                    if (!collider.IsObjExist() || !collider.gameObject.IsObjExist() || collider.gameObject.IsDestroyed()) continue;
                    if (!collider.gameObject.TryGetComponent<Zombie>(out var z)) continue;
                    if (!z.IsObjExist() || z.IsDestroyed()) continue;
                    if (z == zombie) continue;

                    //var position = z.axis.transform.position;
                    //position.y += 0.9f;
                    //var bomb = Instantiate(Plugin.IceDoomBomb, position, Quaternion.identity);
                    //bomb.transform.SetParent(z.transform, true);
                    //bomb.GetComponent<IceDoomBomb>().zombie = z;
                    //bomb.GetComponent<IceDoomBomb>().parent = false;
                    //bomb.GetComponent<IceDoomBomb>().plant = plant;
                    //bomb.GetComponent<IceDoomBomb>().damage = damage;
                    z.AddIceDoomBomb(plant,false);
                }
            }
            catch (Exception) { }
        }

        public void Bomb(int attackCount = 0)
        {
            try
            {
                int dmg = Lawnf.TravelAdvanced(buff1) ? damage * 9 : damage * 3;
                Action<Zombie> action = (z) =>
                {
                    z.SetCold(10f);
                    z.AddfreezeLevel(50 / (isRogueShooting ? 2 : 1)); // 诸神下冻结值/2
                    int inDmg = dmg;
                    if (z.GetAttrTimers().freezeTimer > 0f)
                        inDmg *= 4;
                    // 冰樱伤害
                    z.TakeDamage(DamageType.Normal, GetDamage(inDmg/* + Shooting_IceDoomSniperPea.ExtraDamage(z)*/), PlantId_Sniper);
                };
                if (!zombie.IsObjExist())
                {
                    Destroy(gameObject);
                    return;
                }
                var board = Board.Instance;
                if (!board.IsObjExist())
                {
                    Destroy(gameObject);
                    return;
                }
                board.boardAction.CreateCherryExplode(gameObject.transform.position, zombie.theZombieRow,
                    CherryBombType.IceCharry, dmg, action: action);
                var totalHealth = zombie.theHealth + zombie.theFirstArmorHealth + zombie.theSecondArmorHealth;
                if (MultiLevelBuff.TravelCustomBuffLevel(BuffType.UltimateBuff, (int)buff1) == 2)
                {
                    var damage = zombie.GetDamage((int)(totalHealth * 0.1f) + 1, DamageType.IceAll, false);
                    if (zombie.theZombieType != ZombieType.TrainingDummy)
                    {
                        zombie.theHealth -= damage;
                        zombie.theFirstArmorHealth -= damage.SafeToInt();
                        zombie.theSecondArmorHealth -= damage.SafeToInt();
                        UpdateHealth(zombie);
                    }
                    else // 二级词条 && 非木偶
                        zombie.TakeDamage(DamageType.IceAll, GetDamage((damage.SafeToInt()/* + Shooting_IceDoomSniperPea.ExtraDamage(zombie)*/)).SafeToInt(), PlantId_Sniper);
                }
                else // 不拥有二级词条
                    zombie.TakeDamage(DamageType.IceAll, GetDamage((int)(totalHealth * 0.05f) + 1/* + Shooting_IceDoomSniperPea.ExtraDamage(zombie)*/), PlantId_Sniper);

                bool iceDoom = false;

                #region 超级爆头
                // 12发的超级爆头
                /*
                var shoot = isRogueShooting ? 24 : 12;
                if (ShootingManager.Instance != null)
                    if (ShootingManager.Instance.TryGetPlant(PlantId_Sniper, out var sniper))
                        shoot -= sniper.GetComponent<IceDoomSniperPea>().bomb * 2;
                */
                var shoot = 12;
                if (attackCount % shoot == 0)
                {
                    if (!board.boardTag.rogueShooting)
                    {
                        if (TypeMgr.IsBossZombie(zombie.theZombieType))
                        {
                            zombie.theHealth -= 10000;
                            zombie.theFirstArmorHealth -= 10000;
                            zombie.theSecondArmorHealth -= 10000;
                            UpdateHealth(zombie);
                        }
                        else
                            zombie.TakeDamage(DamageType.MaxDamage, 10000000, PlantId_Sniper);
                    }
                    else
                    {
                        //Shooting_IceDoomSniperPea.RogueSuperShoot(zombie);
                    }
                    SetIceDoom(ref iceDoom);
                }

                // 2级词条的超级爆头
                if (MultiLevelBuff.TravelCustomBuffLevel(BuffType.UltimateBuff, (int)buff1) == 2)
                {
                    if (UnityEngine.Random.Range(0, 2) == 0)
                    {
                        if (!board.boardTag.rogueShooting)
                        {
                            if (TypeMgr.IsBossZombie(zombie.theZombieType))
                            {
                                zombie.theHealth -= 10000;
                                zombie.theFirstArmorHealth -= 10000;
                                zombie.theSecondArmorHealth -= 10000;
                                UpdateHealth(zombie);
                            }
                            else
                                zombie.TakeDamage(DamageType.MaxDamage, 10000000, PlantId_Sniper);
                        }
                        else
                        {
                            //Shooting_IceDoomSniperPea.RogueSuperShoot(zombie);
                        }
                    }
                    SetIceDoom(ref iceDoom);
                }

                // 诸神选词条的超级爆头
                /*
                if (ShootingManager.Instance != null && ShootingManager.Instance.TryGetPlant(PlantId_Sniper, out var p) &&
                    p.GetComponent<IceDoomSniperPea>().superShot) // 检查flag
                {
                    if (UnityEngine.Random.Range(0, 2) == 0)
                    {
                        Shooting_IceDoomSniperPea.RogueSuperShoot(zombie);
                    }
                    SetIceDoom(ref iceDoom);
                }
                */
                #endregion

                if (iceDoom && Lawnf.TravelAdvanced(buff1))
                {
                    foreach (var z in board.zombieArray)
                    {
                        if (!z.IsObjExist() || z.IsDestroyed()) continue;
                        if (z == zombie) continue;
                        var position = z.axis.transform.position;
                        position.y += 0.9f;
                        var bomb = Instantiate(Plugin.IceDoomBomb, position, Quaternion.identity);
                        bomb.transform.SetParent(z.transform, true);
                        bomb.GetComponent<IceDoomBomb>().zombie = z;
                        bomb.GetComponent<IceDoomBomb>().parent = false;
                        bomb.GetComponent<IceDoomBomb>().plant = plant;
                        bomb.GetComponent<IceDoomBomb>().damage = damage;
                    }
                }
                //if (Lawnf.TravelAdvanced(buff1) && !iceDoom) Diffusion();
                destroy = true;
                Destroy(gameObject);
            }
            catch (Exception) { }
        }

        public void OnDestroy()
        {
            try
            {
                if (!destroy)
                {
                    destroy = true;
                    Die();
                }
                if (gameObject != null)
                    Destroy(gameObject);
                if (zombie != null)
                    zombie.HasIceDoomBomb = false;
            }
            catch (Exception e)
            {
                ModLogger.LogError(e);
            }
        }

        public void SetIceDoom(ref bool iceDoom)
        {
            try
            {
                if (!Board.Instance.IsObjExist()) return;
                /*
                if (isRogueShooting)
                {
                    if (ShootingManager.Instance != null &&
                        ShootingManager.Instance.TryGetPlant(PlantId_Sniper, out var plant))
                        if (!plant.GetComponent<IceDoomSniperPea>().superShot)
                        {
                            int dmg = Lawnf.TravelAdvanced(buff1) ? 1800 : 600;
                            Action<Zombie> action = (z) =>
                            {
                                z.SetCold(10f);
                                z.AddfreezeLevel(50 / (isRogueShooting ? 2 : 1)); // 诸神下冻结值/2
                                int inDmg = dmg;
                                if (z.GetAttrTimers().freezeTimer > 0f)
                                    inDmg *= 4;
                                // 冰樱伤害
                                z.TakeDamage(DamageType.Normal, GetDamage(inDmg + Shooting_IceDoomSniperPea.ExtraDamage(z)), PlantId_Sniper);
                            };

                            var board = Board.Instance;
                            if (!board.IsObjExist())
                            {
                                Destroy(gameObject);
                                return;
                            }

                            board.boardAction.CreateCherryExplode(gameObject.transform.position,
                                !zombie.IsObjExist() ? Mouse.Instance.GetRowFromY(transform.position.x, transform.position.y) : zombie.theZombieRow,
                                CherryBombType.IceCharry, dmg, action: action);
                            return; // 没有质变就提前返回
                        }
                }
                */
                Board.Instance.boardAction.SetDoom(0, 0, false, zombie.axis.transform.position,
                    (Lawnf.TravelAdvanced(buff1) ? 21600 : 7200),
                    fromType: PlantId_Sniper);
                /*
                if (isRogueShooting && ShootingManager.Instance.TryGetPlant(PlantId_Sniper, out var p))
                {
                    var multi = (int)p.GetComponent<IceDoomSniperPea>().health * 0.005f;
                    foreach (var zombie in Lawnf.GetAllZombies())
                    {
                        zombie.TakeDamage(DamageType.IceAll, GetDamage((int)(zombie.GetTotalHealth() * multi)), PlantId_Sniper);
                    }
                }
                */
                iceDoom = true;
            }
            catch (Exception) { }
        }

        public static void UpdateHealth(Zombie z)
        {
            try
            {
                if (z.theFirstArmorHealth < 0)
                    z.theFirstArmorHealth = 0;
                if (z.theSecondArmorHealth < 0)
                    z.theSecondArmorHealth = 0;
                z.UpdateHealthText();
            }
            catch (Exception) { }
        }
    }

    public class IceDoomSuperGatling : SuperHypnoGatling_Example
    {
        public int shootTimes = 0;
        public override int AttackDamage => base.AttackDamage * (Lawnf.TravelUltimate(buff1) ? 3 : 1) * ((shootTimes > 6) ? 6 : 1);
        public void FanBullets()
        {
            for(float i = -90f ; i <= 90f ; i += 5f)
            {
                if(i != 0f)
                    PlantMgr.SetBullet(_plant, GetBulletType(), BulletMoveWay.Free, AttackDamage2,Vector2.zero,i);
            }
        }
        public override Bullet Shoot_Custom()
        {
            if(PlantMgr.GetPercent(3f * (Lawnf.TravelUltimate((UltiBuff)50) ? 3 : 1) * (Lawnf.TravelUltimate(buff2) ? 3 : 1)))
            {
                FanBullets();
            }
            if (PlantMgr.GetPercent(2f * (Lawnf.TravelUltimate((UltiBuff)50) ? 3 : 1)))
            {
                StartPF();
            }
            return PlantMgr.SetBullet(_plant, GetBulletType(), BulletMoveWay.MoveRight);
        }
        public override BulletType GetBulletType()
        {
            if(shootTimes > 7)
            {
                shootTimes = 0;
            }
            shootTimes ++;
            if(shootTimes > 6)
            {
                return Bullet_big;
            }
            return Bullet_big;
        }
    }

    public class MyPluginInfo
    {
        public const string PluginGuid = "IceDoomSniper.Bepinex";
        public const string PluginName = "IceDoomSniper";
        public const string PluginVersion = CustomPlantClass.MyPluginInfo.TargetVersion;
    }
}
