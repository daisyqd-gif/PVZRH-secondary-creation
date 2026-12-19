global using BepInEx;
global using CustomPlantClass.CustomizeLib;
global using HarmonyLib;
global using System;
global using System.Reflection;
global using UnityEngine;
global using System.Collections.Generic;
global using CustomPlantClass;
global using CustomPlantClass.Main;
global using Unity.VisualScripting;
using UnityEngine.Rendering;
using CustomPlantClass.Runtime.Core;
using CustomPlantClass.Runtime.Tasks;
using System.Linq;
using CustomPlantClass.Level;
namespace LanternSniper
{
    [BepInPlugin(MyPluginInfo.PluginGuid, MyPluginInfo.PluginName, MyPluginInfo.PluginVersion)]
    public class Plugin : ModPlugin
    {
        private AssetBundle assetBundle;
        private class DataContainer
        {
            internal static ID PlantId = -1;
        }
        public override void InitializeMod()
        {
            // Load the AssetBundle containing your plant prefab(s)
            // Replace "abname" with your actual bundle name
            assetBundle = CustomCore.GetAssetBundle(
                Assembly.GetExecutingAssembly(),
                "lanternsniper"
            );
            DataContainer.PlantId = DataMgr.AllocateID();
        }
        public override void InitializePlants()
        {
            // Fill out the plant metadata
            BaseCustomPlantData Data = new BaseCustomPlantData
            (
                DataContainer.PlantId, // Automatically assigns a unique ID

                assetBundle.GetAsset<GameObject>("LanternSniperPrefab"),   // Main plant prefab, must copy an original prefab and delete the script component and then edit
                assetBundle.GetAsset<GameObject>("LanternSniperPreview"), // Card preview prefab
                new()
                {
                    
                }
            )
            {

                Fusions = ListHelper.MirrorList([(PlantType.SniperPea, PlantType.Plantern), (PlantType.SuperGatling, PlantType.LanternPea)]), // Optional fusion recipes

                AttackInterval = 3f,   // Time between attacks (shooters only)
                ProduceInterval = 0f,  // Time between sun/production cycles
                AttackDamage = 300,      // Damage per attack
                MaxHealth = 300,       // Plant HP
                Cd = 7.5f,               // Card cooldown
                Sun = 625,               // Sun cost

                DefaultBullet = BulletType.Bullet_pea, // Shooter bullet type, use GetBulletType to retrieve in the basecustomplant class

                CanPF = false,     // Enable PF ability if the plant has one: override the ienumerator for a pf with damage immunity or override StartPF for a instant pf
                CanStarUp = true, // Enable Star-Up ability if the plant has one, retrieve using _plant.starUp

                CardColor = CardLevel.Purple, // Determines card rarity and UI color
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

                Name = "路灯狙击射手",           // Plant name (shown in UI)
                AlmanacEntry = StringFormatter.CreateAlmanacEntry
                (
                    "用狙击造成范围伤害并在第二形态下造成极大的伤害。",
                    recipe:("狙击射手","路灯花"),attackinterval:(300,3f),
                    specialeffects:
                    [
                        "在第一种形式中，索敌范围、攻击范围、攻击方式同狙击射手。二形态下索敌全场，可对空",
                        "点击即可切换形态。第一种形态下，每次攻击可获得能量，进行常规攻击，并在攻击点造成范围伤害。第二种形态下，角色会持续进行攻击，并每 0.5 秒消耗 1 点能量。","攻击伤害等于光照等级乘以基础伤害。"
                    ],
                    usageconditions:"旅行模式",flavor:"被光能注入的狙击射手"
                )
                // Almanac description, use StringFormatter.CreateAlmanacEntry for automatic formatting
            };

            DataMgr.RegisterCustomPlant<FireSniper, LanternSniper>(Data);

            CustomCore.CustomPlantClicks.Add(DataContainer.PlantId,p => p.GetComponent<LanternSniper>().OnClicked(null));

            CustomCore.RegisterCustomClickCardOnPlantEvent(DataContainer.PlantId,PlantType.GatlingPea,p => Lawnf.SetDroppedCard(p.transform.position,PlantType.SniperPea),p => true, new()
            {
                Trigger=CustomClickCardOnPlant.TriggerType.All
            });

            BaseCustomLevelData challengeData = new()
            {
                LevelType = LevelType.CustomLevel,
                LevelID = CustomLevelMgr.AllocateLevelID(),
                LevelName = "二创植物：路灯狙",
                LevelNameEn = "lanternsniperlevel",
                SceneType = SceneType.Day,
                MusicType = MusicType.Day,
                MaxWave = 40,
                ZombieTypes = [ ZombieType.LegionSniperZombie, ZombieType.LegionZombie, ZombieType.IronGargantuar, ZombieType.BlackElephantZombie, ZombieType.UltimatePaperZombie, ZombieType.BlackFootball_c, ZombieType.BlackFootball_c2, ZombieType.UltimateGargantuar, ZombieType.UltimateFootballZombie],
                MapRoadTypes = BaseCustomLevelData.CreateFullScreenLayout(BoxType_Short.G,5,10),
                selection = CustomLevelSelection.PreSelected,
                SelectTypes = [ DataContainer.PlantId, PlantType.SniperPea, PlantType.Plantern, PlantType.SuperGatling, PlantType.LanternPea, PlantType.Peashooter, PlantType.IceShroom, PlantType.UltimateTallNut, PlantType.UltimateCabbage ],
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
        public override void InitializeBuffs()
        {
            //Rogue shooting stuff, not planned yet
        }
    }

    public class LanternSniper : MonoBehaviour, ICustomClick, IPlantGetTextStringHandler
    {
        private Animator anim => GetComponent<Animator>();
        private FireSniper plant => GetComponent<FireSniper>();
        private LineRenderer lr;
        private Transform shoot;
        private Transform shoot2;
        private CancellationToken mainToken = new();
        private int counter = 0;
        bool shooting = false;
        class Target
        {
            internal Zombie zombie { get; }
            internal LineRenderer line { get; }
            internal float counter = 0.5f;
            private bool removed;
            internal Target(Zombie z, LineRenderer l, Transform t)
            {
                zombie = z;
                line = Instantiate(l, t);
                line.SetWidth(0.25f,0.25f);
            }
            internal void Remove()
            {
                if (removed) return;
                removed = true;
                if (line != null) Destroy(line);
            }
        }
        private readonly Dictionary<int, Target> targets = new();
        private readonly List<(float distance, Zombie zombie)> nearestZombies = new(6);
        private enum Mode
        {
            Single,
            Contiguous
        }
        private Mode mode
        {
            get => field;
            set
            {
                switch (value)
                {
                    default:
                    case Mode.Single: anim.SetBoolString("isSingle", true); break;
                    case Mode.Contiguous: anim.SetBoolString("isSingle", false); break;
                }
                field = value;
            }
        } = Mode.Contiguous;
        public void InShoot()
        {
            shooting = true;
            mainToken?.Cancel();
            ClearTargets();
            mainToken = new();
        }
        public void NotShoot()
        {
            shooting = false;
        }
        public void Start() => OnClicked(null);
        internal void ActionOnZombie(Zombie z, int damage, DamageType theDamageType = DamageType.NormalAll)
        {
            damage *= plant.currentLightLevel;
            z.TakeDamage(damage, plant, theDamageType, plant.thePlantType);
            if (mode == Mode.Single && z.col != null)
            {
                Vector2 pos = z.col != null ? z.col.bounds.center : z.axis.position;
                PlantMgr.CreateLine(Board.Instance.transform,shoot.position,pos,Color.white,Color.white,plant.thePlantRow,Board.Instance.CreateCancellationToken(),1,0.5f,0.5f,null);
                GameAPP.PlaySound(SoundType.Laser);
                int c = 10;
                Physics2D.OverlapCircleAll(pos,1.5f,plant.zombieLayer).Where(c => c != null && c.TryGetComponent<Zombie>(out _)).Select(c => c.GetComponent<Zombie>()).OrderBy(z => MathHelper.DistanceSq(pos,z.axis.position)).ActionPerItem(zombie =>
                {
                    if(zombie != null && c >=0)
                    {
                        Vector2 pos2 = zombie.col != null ? zombie.col.bounds.center : zombie.axis.position;
                        PlantMgr.CreateLine(Board.Instance.transform,pos,pos2,Color.white,Color.white,zombie.theZombieRow,Board.Instance.CreateCancellationToken(),1,0.25f,0.25f,null);
                        zombie.TakeDamage(damage/2, plant, theDamageType, plant.thePlantType);
                        c--;
                    }
                    if(!plant.starUp)counter ++;
                });
                if(!plant.starUp)counter ++;
            }
        }
        private bool ContiguousCheckZombie(Zombie z)
        {
            return !z.isMindControlled && z.Alive && (Lawnf.InLandStatus(z.theStatus) || z.theStatus == ZombieStatus.Flying);
        }
        internal bool IsSingleMode => mode == Mode.Single;
        void UpdateTarget(int key, Target target)
        {
            try
            {
                if (mode != Mode.Contiguous || mainToken == null || mainToken.IsCanceled || shoot2 == null)
                {
                    RemoveTarget(key, target);
                    EndShootIfNoTargets();
                    return;
                }

                if (target.zombie == null || target.zombie.col == null)
                {
                    RemoveTarget(key, target);
                    EndShootIfNoTargets();
                    return;
                }

                target.counter -= Time.deltaTime;
                if (target.counter > 0f) return;

                if (!ContiguousCheckZombie(target.zombie))
                {
                    RemoveTarget(key, target);
                    EndShootIfNoTargets();
                    return;
                }

                SetTarget(target.line, shoot2.position, target.zombie.col.bounds.center);
                ActionOnZombie(target.zombie, plant.attackDamage);
            }
            catch (Exception e)
            {
                ModLogger.LogError(e);
                RemoveTarget(key, target);
                EndShootIfNoTargets();
            }
        }
        private void EndShoot()
        {
            anim.SetBoolString("shooting", false);
            mainToken?.Cancel();
            ClearTargets();
        }
        private void EndShootIfNoTargets()
        {
            LineUpdate();
            if (targets.Count == 0)
            {
                EndShoot();
            }
        }
        void ClearTargets()
        {
            foreach (var target in targets.Values)
            {
                target.Remove();
            }
            targets.Clear();
            nearestZombies.Clear();
        }
        void RemoveTarget(int key, Target target)
        {
            if (targets.TryGetValue(key, out var current) && ReferenceEquals(current, target))
            {
                targets.Remove(key);
            }
            target.Remove();
        }
        void SetTarget(LineRenderer line, Vector2 from, Vector2 to)
        {
            if (line.positionCount != 2)
                line.positionCount = 2;

            line.SetPosition(0, from);
            line.SetPosition(1, to);
        }
        public void OnClicked(Mouse mouse)
        {
            anim.SetBoolString("shooting", false);
            switch (mode)
            {
                default:
                case Mode.Single: mode = Mode.Contiguous; break;
                case Mode.Contiguous:
                    mode = Mode.Single;
                    EndShootIfNoTargets();
                    break;
            }
        }
        public void FixedUpdate()
        {
            LineUpdate();
            if (shooting && !plant.starUp)
            {
                EnergyUpdate();
            }
            for (int key = 6; key >= 1; key--)
            {
                if (targets.TryGetValue(key, out var target))
                {
                    UpdateTarget(key, target);
                }
            }
        }
        private float cd = 0.25f;
        private float ecd = 0.5f;
        private void EnergyUpdate()
        {
            ecd -= Time.deltaTime;
            if (ecd > 0f)
            {
                return;
            }
            ecd = 0.5f;
            counter -= targets.Count;
            if(counter <= 0)
            {
                EndShoot();
                counter = 0;
                mode = Mode.Single;
            }
        }
        private void LineUpdate()
        {
            cd -= Time.deltaTime;
            if (cd > 0f)
            {
                return;
            }
            cd = 0.25f;
            if (targets.Count < 6 && mode == Mode.Contiguous)
            {
                if (mainToken == null || mainToken.IsCanceled)
                {
                    mainToken = new();
                }

                nearestZombies.Clear();
                Func<Zombie, bool> selector = ContiguousCheckZombie;
                foreach (var zombie in Lawnf.GetAllZombies(selector))
                {
                    if (zombie == null || !zombie.Alive)
                    {
                        continue;
                    }

                    float distance = MathHelper.Distance(zombie.axis.position, shoot2.position);
                    int index = 0;
                    while (index < nearestZombies.Count && nearestZombies[index].distance <= distance)
                    {
                        index++;
                    }
                    if (index >= 6) continue;
                    if (nearestZombies.Count == 6) nearestZombies.RemoveAt(5);
                    nearestZombies.Insert(index, (distance, zombie));
                }

                for (int i = 0; i < nearestZombies.Count; i++)
                {
                    int key = 6 - i;
                    if (!targets.ContainsKey(key))
                    {
                        Target target = new(nearestZombies[i].zombie, lr, transform);
                        targets.Add(key, target);
                    }
                }
            }
            if(targets.Count >= 1) anim.SetBoolString("shooting",true);
        }
        public void OnDestroy()
        {
            mainToken?.Cancel();
            ClearTargets();
        }
        public void AnimShoot_Custom() => plant.AnimShoot();
        public string GetTextString() => $"模式：{
            mode switch
            {
                Mode.Single => "单次",
                Mode.Contiguous => "连续",
                _ => ""
            }
        }{
            (
                plant.starUp ?
                $"\n能量：{(counter >= 0 ? counter : 0)}" :
                ""
            )
        }";
        internal void Initialize(LineRenderer line, Transform shoot, Transform shoot2)
        {
            lr = line;
            this.shoot = shoot;
            this.shoot2 = shoot2;
        }
    }

    [HarmonyPatch(typeof(SniperPea))]
    public static class SniperPea_Patch
    {
        [HarmonyPatch(nameof(SniperPea.PlantShootUpdate))]
        [HarmonyPrefix]
        public static bool PlantShootUpdate_Prefix(SniperPea __instance)
        {
            if (__instance != null && __instance.TryGetComponent<LanternSniper>(out var l))
            {
                return l.IsSingleMode;
            }
            return true;
        }
        [HarmonyPatch(nameof(SniperPea.Awake))]
        [HarmonyPrefix]
        public static void Awake_Prefix(SniperPea __instance)
        {
            if (__instance != null && __instance.TryGetComponent<LanternSniper>(out var l))
            {
                LineRenderer line = l.transform.FindChild("Line").GetComponent<LineRenderer>();
                GameObject accurateHeart = l.transform.FindChild("Accurate_Heart").gameObject;
                Transform shoot = l.transform.FindChild("PeaShooter_Head/gun_upper/Shoot");
                Transform shoot2 = l.transform.FindChild("PeaShooter_Head/gun_lower/Shoot2");
                l.Initialize(line, shoot, shoot2);
                accurateHeart.SetActive(false);
                __instance.ac = accurateHeart;
            }
        }
    }
    [HarmonyPatch(typeof(FireSniper))]
    public static class FireSniper_Patch
    {
        [HarmonyPatch(nameof(FireSniper.AttackZombie))]
        [HarmonyPrefix]
        public static bool AttackZombie_Prefix(SniperPea __instance, Zombie zombie, int damage, DamageType theDamageType = DamageType.Shieldless)
        {
            if (__instance != null && zombie != null && __instance.TryGetComponent<LanternSniper>(out var l))
            {
                l.ActionOnZombie(zombie, damage, theDamageType);
                return false;
            }
            return true;
        }
    }

    public class MyPluginInfo
    {
        public const string PluginGuid = "LanternSniper.Bepinex";
        public const string PluginName = "LanternSniper";
        public const string PluginVersion = CustomPlantClass.MyPluginInfo.TargetVersion;
    }
}
