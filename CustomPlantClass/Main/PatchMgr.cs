#nullable enable
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

using CustomPlantClass.Examples;
using CustomPlantClass.Runtime;
using CustomPlantClass.Runtime.Core;

namespace CustomPlantClass
{
    #region Boss sliders
    [HarmonyPatch(typeof(HealthSliderManager), nameof(HealthSliderManager.Awake))]
    public static class HealthSliderManagerAwakePatch
    {
        [HarmonyPostfix]
        public static void Postfix(HealthSliderManager __instance)
        {
            Transform layout = __instance.transform
                .Find("Scroll View/Viewport/Content/Layout");

            if (layout == null)
                return;

            foreach (ZombieType i in DataMgr.bossHealthSliders.Keys)
            {
                GameObject barObj = Object.Instantiate(DataMgr.bossHealthSliders[i], layout, false);

                var controller = barObj.AddComponent<BoardHealthSlider>();
                controller.zombieType = i;

                controller.slider = barObj.GetComponent<Slider>();
                if (controller.slider == null) controller.slider = barObj.GetComponentInChildren<Slider>();
                controller.backImage = barObj.transform
                    .Find("Fill Area/Back")
                    .GetComponent<Image>();

                controller.backImage.type = Image.Type.Filled;
                controller.backImage.fillMethod = Image.FillMethod.Horizontal;
                controller.backImage.fillOrigin = 0;

                __instance.sliders.Add(controller);
            }
        }
    }
    #endregion

    [HarmonyPatch(typeof(CreateZombie))]
    [HarmonyPriority(Priority.Last)]
    public static class CreateZombie_Patch
    {
        [HarmonyPatch(nameof(CreateZombie.SetZombie))]
        [HarmonyPostfix]
        public static void SetZombie_Postfix(CreateZombie __instance, ref Zombie __result, bool isMindControlled)
        {
            if (__result == null || !Tools.InGame()) return;
            if (!DataMgr.onZombieTypeSpawnActionList.ContainsKey(__result.theZombieType)) return;
            var a = DataMgr.onZombieTypeSpawnActionList[__result.theZombieType];
            if (a.Item2.Invoke(__result) && GameAPP.theGameStatus == GameStatus.InGame)
            {
                var row = __result.theZombieRow;
                var x = __result.transform.position.x;
                __result = __instance.SetZombie(row, a.Item1, x, isMindControlled);//;)
            }
            else if (__instance.board.TryGetComponent<CustomLevelComponent>(out var customLevelComponent))
            {
                customLevelComponent.OnZombieCreate(__result);
            }
        }
    }
    #region Plant initialization
    [HarmonyPatch(typeof(CreatePlant))]
    public static class CreatePlant_Patch
    {
        // -----------------------------
        // MIX REPLACEMENT
        // -----------------------------
        [HarmonyPatch(nameof(CreatePlant.CheckMix))]
        [HarmonyPostfix]
        [HarmonyPriority(Priority.Last)]
        public static void CheckMix_Postfix(CreatePlant __instance, ref Plant __result)
        {
            if (__result == null || !Tools.InGame()) return;

            if (!DataMgr.replaceList.TryGetValue(__result.thePlantType, out var entry))
                return;

            var (newType, condition) = entry;

            if (condition(__result) && GameAPP.theGameStatus == GameStatus.InGame)
            {
                int row = __result.thePlantRow;
                int col = __result.thePlantColumn;

                __result.Die(DieReason.ByMix);
                __result = __instance.SetPlant(col, row, newType, null, default, true);
            }
        }

        // -----------------------------
        // TRAVEL LIMITS FOR CUSTOM ULTIMATES
        // -----------------------------
        [HarmonyPatch(nameof(CreatePlant.LimTravel))]
        [HarmonyPostfix]
        public static void LimTravel_Postfix(CreatePlant __instance, PlantType theSeedType, ref bool __result)
        {
            // If already blocked by base game, don't override
            if (__result || !DataMgr.CustomStrongUltiPlants.ContainsKey((int)theSeedType)) return;

            Board board = __instance.board;
            if (board == null)
            {
                __result = false;
                return;
            }

            if (board.boardTag.enableAllTravelPlant || board.boardTag.isSuperRandom) return;
            if (!board.boardTag.enableTravelPlant)
            {
                __result = true;
                InGameText.Instance.ShowText("该配方仅旅行模式或深渊可用", 3f, false);
                return;
            }
            bool isStrong = DataMgr.CustomStrongUltiPlants.ContainsKey((int)theSeedType);
            if (isStrong)
            {
                if (!(
                    TravelDictionary.PlantToUnlock.TryGetValue(theSeedType, out var val) &&
                    DataMgr.CustomTravelUnlocks.Contains(val) && Lawnf.TravelUnlock(val)
                ))
                {
                    __result = true;
                    InGameText.Instance.ShowText("该配方需要抽取", 3f, false);
                    return;
                }
            }

            // All checks passed → allow planting
            __result = false;
        }//*/
    }
    [HarmonyPatch(typeof(TreasureData))]
    public static class TreasureDataPatch
    {
        public static bool IsInit = false;
        [HarmonyPatch(nameof(TreasureData.GetCardLevel))]
        [HarmonyPrefix]
        public static bool GetCardLevel(TreasureData __instance, ref PlantType thePlantType, ref CardLevel __result)
        {
            if (!IsInit)
            {
                foreach(var i in DataMgr.CustomCardLevel)
                {
                    if (!TypeMgr.RedPlant.Contains((PlantType)i.Key) && i.Value == CardLevel.Red)
                    {
                        TypeMgr.RedPlant.Add((PlantType)i.Key);
                    }
                }
                IsInit = true;
            }
            if (DataMgr.CustomCardLevel.ContainsKey((int)thePlantType))
            {
                __result = DataMgr.CustomCardLevel[(int)thePlantType];
                return false;
            }

            return true;
        }
    }
    [HarmonyPatch(typeof(TravelHelper))]
    public class TravelHelper_Patch
    {
        [HarmonyPatch(nameof(TravelHelper.GetAllUltimatePlantTypes))]
        [HarmonyPostfix]
        public static void GetAllUltimatePlantTypes_Postfix(
            bool isStrongUltimate,
            bool withSub,
            Il2CppSystem.Collections.Generic.List<PlantType> __result)
        {
            // -----------------------------------------
            // STRONG ULTIMATES
            // -----------------------------------------
            if (isStrongUltimate)
            {
                // DataMgr strong ultimates
                foreach (var kv in DataMgr.CustomStrongUltiPlants)
                {
                    PlantType plant = (PlantType)kv.Key;
                    __result.Add(plant);

                    // Add variant (subType)
                    if (withSub &&
                        DataMgr.CustomStrongUltimateInfo.TryGetValue(plant, out var info) &&
                        info.Item1.HasValue)
                    {
                        __result.Add(info.Item1.Value);
                    }
                }

                // CustomCore strong ultimates
                foreach (var plant in CustomCore.CustomStrongUltimatePlants.Keys)
                {
                    __result.Add(plant);

                    // Add variant (subType) if present
                    if (withSub &&
                        DataMgr.CustomStrongUltimateInfo.TryGetValue(plant, out var info) &&
                        info.Item1.HasValue)
                    {
                        __result.Add(info.Item1.Value);
                    }
                }
            }

            // -----------------------------------------
            // WEAK ULTIMATES
            // -----------------------------------------
            else
            {
                foreach (var kv in DataMgr.CustomWeakUltiPlants)
                {
                    PlantType plant = (PlantType)kv.Key;
                    bool isVariant = kv.Value;

                    __result.Add(plant);

                    // Weak ultimate variant (boolean only)
                    if (withSub && isVariant)
                        __result.Add(plant);
                }
            }

            // -----------------------------------------
            // DEDUPLICATE
            // -----------------------------------------
            var unique = new HashSet<PlantType>(__result.ToSystemList());
            __result.Clear();
            foreach (var p in unique)
                __result.Add(p);
        }
    }
    [HarmonyPatch(typeof(TravelLookMenu))]
    public static class TravelLookMenuPatch
    {
        [HarmonyPatch(nameof(TravelLookMenu.GetUnlocks))]
        [HarmonyPostfix]
        public static void PostGetUnlocks(TravelLookMenu __instance, ref Il2CppSystem.Collections.Generic.List<TravelUnlocks> __result)
        {
            if (DataMgr.CustomTravelUnlocks.Count <= 0)
                return;
            foreach (var id in DataMgr.CustomTravelUnlocks)
                if (__instance.showAll)
                    __result.Add(id);
        }
    }
    [HarmonyPatch(typeof(AlmanacPlantMenu))]
    public class AlmanacPlantAwakeMenuPatch
    {
        [HarmonyPatch(nameof(AlmanacPlantMenu.Awake))]
        [HarmonyPostfix]
        public static void Awake_Postfix(AlmanacPlantMenu __instance)
        {
            Transform obj = __instance.transform.Find("Scroll View/Viewport/Content").transform;
            if (PlantMgr.IsNotNull((obj != null) ? obj.Find("LookUlti_1").GetComponent<UIButton>() : null, out var button))
            {
                var a = () =>
                {
                    __instance.ShowPlants(TravelHelper.GetAllUltimatePlantTypes(false, true));
                };
                if (button?.clickEvent != null)
                    button.clickEvent.AddListener(a);
            }
            var btn = obj?.Find("LookUlti_2")?.GetComponent<UIButton>();
            if (btn == null) return;
            var action = () =>
            {
                var list = TravelHelper.GetAllUltimatePlantTypes(true, true);
                __instance.ShowPlants(list);
            };
            btn.clickEvent.AddListener(action);
        }
    }
    [HarmonyPatch(typeof(PlantDataManager))]
    public static class PlantDataManager_Patch
    {
        [HarmonyPatch(nameof(PlantDataManager.GetPlantData))]
        [HarmonyPrefix]
        public static bool GetPlantData_Prefix(PlantType plantType, ref PlantDataManager.PlantData __result)
        {
            if (!PlantDataManager.PlantData_Default.TryGetValue(plantType, out _) && DataMgr.CustomPlantDatas.TryGetValue(plantType, out var res))
            {
                __result = res;
                return false;
            }
            return true;
        }
        [HarmonyPatch(nameof(PlantDataManager.GetPlantOriginalData))]
        [HarmonyPrefix]
        public static bool GetPlantOriginalData_Prefix(PlantType plantType, ref PlantDataManager.PlantData __result)
        {
            if (!PlantDataManager.PlantData_Default.TryGetValue(plantType, out _) && DataMgr.CustomPlantDatas.TryGetValue(plantType, out var res))
            {
                __result = res;
                return false;
            }
            return true;
        }
    }
    #endregion
    #region GameAPP
    [HarmonyPatch(typeof(GameAPP))]
    public class GameAPP_Patch
    {
        // The alternate universe mode destroys gameapp and recreates it
        public static bool isInited = false;
        [HarmonyPatch(nameof(GameAPP.Awake))]
        [HarmonyPriority(Priority.First)]
        [HarmonyPrefix]
        public static void Awake_Prefix(GameAPP __instance)
        {
            if(isInited) return;
            __instance.GetOrAddComponent<GameAPPInitBehaviour>();
        }
        [HarmonyPatch(nameof(GameAPP.Awake))]
        [HarmonyPriority(Priority.First)]
        [HarmonyPostfix]
        public static void Awake_Postfix(GameAPP __instance)
        {
            if(isInited) return;
            ModLoader.OnGameStart();
            GameAPPInitBehaviour.InitGame();
            DataMgr.IsGameStarted = true;
        }
        [HarmonyPatch(nameof(GameAPP.LoadResources))]
        [HarmonyPriority(Priority.First)]
        [HarmonyPostfix]
        public static void LoadResources_Postfix(GameAPP __instance)
        {
            if(isInited) return;
            GameAPPInitBehaviour.OnResourcesLoad();
        }
        [HarmonyPatch(nameof(GameAPP.Start))]
        [HarmonyPriority(Priority.First)]
        [HarmonyPrefix]
        public static void Start_Prefix(GameAPP __instance)
        {
            if(isInited) return;
            GameAPPInitBehaviour.OnGameStartPre();
        }
        [HarmonyPatch(nameof(GameAPP.Start))]
        [HarmonyPriority(Priority.Last)]
        [HarmonyPostfix]
        public static void Start_Postfix(GameAPP __instance)
        {
            if(isInited) return;
            GameAPPInitBehaviour.InitZombieWeights();
            GameAPPInitBehaviour.LogData();
        }
        [HarmonyPatch(nameof(GameAPP.Start))]
        [HarmonyPriority(Priority.First)]
        [HarmonyPostfix]
        public static void Start_Postfix_2(GameAPP __instance)
        {
            if(isInited) return;
            GameAPPInitBehaviour.GameStart();
            isInited = true;
        }
    }
    #endregion
    #region Custom plant behaviour
    [HarmonyPatch(typeof(Plant))]
    public static class Plant_Patches
    {
        // -------------------------
        //  Die()
        // -------------------------
        [HarmonyPrefix]
        [HarmonyPatch(nameof(Plant.Die))]
        public static bool Die_Prefix(Plant __instance, DieReason reason)
        {
            if (__instance == null || !Tools.InGame()) return true;
            var p = __instance;
            if (/*__instance.TryGetComponent<BaseCustomPlant>(out var p)*/ true)
            {
                HashSet<DieReason> plantdiereasons = new()
                {
                    DieReason.ByBejeweled,
                    DieReason.ByDisMix,
                    DieReason.ByLevelUp,
                    DieReason.ByMix,
                    DieReason.BySelf,
                    DieReason.ByShovel,
                    DieReason.ByWheat
                };
                if (p.TryGetInterface<ICustomPF>(out var pf) && pf.IsImmune && reason == DieReason.BySteal)
                {
                    Plant newPlant = CreatePlant.Instance.SetPlant(
                        __instance.thePlantColumn,
                        __instance.thePlantRow,
                        __instance.thePlantType,
                        p,
                        default,
                        true,
                        false,
                        null
                    );
                    if (newPlant.TryGetInterface<ICustomPF>(out var pf2))
                    {
                        IEnumerator enumerator()
                        {
                            yield return new WaitForFixedUpdate();
                            pf2.StartPF();
                        }
                        GameAPP.Instance.StartCoroutine(enumerator());
                    }
                }
                else if (reason == DieReason.ByFreeze &&
                        p.TryGetInterface<IPlantDieRedirector>(out var r) &&
                        !r.CanBeFrozen)
                {
                    return false;
                }
                else if (p.TryGetInterface<IPlantDieRedirector>(out var r2) &&
                        !r2.CanDie)
                {
                    return false;
                }
                else if (p.TryGetInterface<ICustomPF>(out var pf3) && pf3.IsImmune && !plantdiereasons.Contains(reason))
                {
                    __instance.thePlantHealth = __instance.thePlantMaxHealth;
                    __instance.UpdateText();
                    return false;
                }
                else if (p.TryGetInterface<IPlantDieHandler>(out var h))
                {
                    h.OnDie(reason);
                }
            }
            return true;
        }

        // -------------------------
        //  Crashed()
        // -------------------------
        [HarmonyPrefix]
        [HarmonyPatch(nameof(Plant.Crashed))]
        public static bool Crashed_Prefix(Plant __instance)
        {
            if (true)
            {
                if (__instance.TryGetInterface<ICustomPF>(out var pf) && pf.IsImmune)
                {
                    __instance.thePlantHealth = __instance.thePlantMaxHealth;
                    return false;
                }
                else if (__instance.TryGetInterface<IPlantDieRedirector>(out var r) && !r.CanBeCrashed)
                {
                    return false;
                }
                else if (__instance.TryGetInterface<IPlantDieHandler>(out var h))
                {
                    h.OnDie(DieReason.Crash);
                }
            }
            return true;
        }
        [HarmonyPrefix]
        [HarmonyPatch(nameof(Plant.RealTakeDamage))]
        public static bool RealTakeDamage_Prefix(Plant __instance, ref int damage)
        {
            /*
            if (__instance.TryGetComponent<BaseCustomPlant>(out var p))
            {
                if (p.TryGetInterface<ICustomPF>(out var pf) && pf.IsImmune)
                {
                    __instance.thePlantHealth = __instance.thePlantMaxHealth;
                    return false;
                }
                else if (p is ICherryImmune)
                {
                    if (damageType == DamageType.CherryExplode) return false;
                }
                else
                {
                    if (p.ovr_dmg) damage = p.TakeDamage_Internal(damage, damageFrom, damageType);
                    else damage = p.OnTakeDamage(damage, damageFrom, damageType);
                }
            }
            else if (__instance.TryGetComponent<PlantSkinComponent>(out var comp))
            {
                if (p is ICherryImmune)
                {
                    if (damageType == DamageType.CherryExplode) return false;
                }
            }
            */

            foreach (var comp in __instance.GetComponents<MonoBehaviour>())
            {
                if (comp is IOverrideDamagePipeline)
                {
                    damage = (comp as IOverrideDamagePipeline)!.GetDamage(damage, null, DamageType.RealDamage);
                    return true;
                }
            }
            return true;
        }
        [HarmonyPrefix]
        [HarmonyPatch(nameof(Plant.TakeDamage))]
        public static bool TakeDamage_Prefix(Plant __instance, ref int damage, IDamageMaker damageFrom, DamageType damageType = DamageType.Normal)
        {
            /*
            if (__instance.TryGetComponent<BaseCustomPlant>(out var p))
            {
                if (p.TryGetInterface<ICustomPF>(out var pf) && pf.IsImmune)
                {
                    __instance.thePlantHealth = __instance.thePlantMaxHealth;
                    return false;
                }
                else if (p is ICherryImmune)
                {
                    if (damageType == DamageType.CherryExplode) return false;
                }
                else
                {
                    if (p.ovr_dmg) damage = p.TakeDamage_Internal(damage, damageFrom, damageType);
                    else damage = p.OnTakeDamage(damage, damageFrom, damageType);
                }
            }
            else if (__instance.TryGetComponent<PlantSkinComponent>(out var comp))
            {
                if (p is ICherryImmune)
                {
                    if (damageType == DamageType.CherryExplode) return false;
                }
            }
            */

            foreach (var comp in __instance.GetComponents<MonoBehaviour>())
            {
                if (comp is IOverrideDamagePipeline)
                {
                    damage = (comp as IOverrideDamagePipeline)!.GetDamage(damage, damageFrom, damageType);
                    return true;
                }
            }
            return true;
        }
        [HarmonyPatch(nameof(Plant.UseItem))]
        [HarmonyPrefix]
        public static void UseItem_Prefix(Plant __instance, BucketType type, Bucket bucket)
        {
            if (__instance.TryGetInterface<IPlantUseBucket>(out var outInterface))
            {
                outInterface.PreUseItem(type,bucket);
            }
        }

        // -------------------------
        //  StarUp()
        // -------------------------
        [HarmonyPrefix]
        [HarmonyPatch(nameof(Plant.StarUp))]
        public static bool StarUp_Prefix(Plant __instance)
        {
            if (DataMgr.CustomStarUps.Contains((int)__instance.thePlantType))
            {
                __instance.starUp = true;
                __instance.UpdateStarIcon();
                return false;
            }
            return true;
        }

        // -------------------------
        //  InitText()
        // -------------------------
        [HarmonyPatch(nameof(Plant.InitText))]
        [HarmonyPostfix]
        public static void InitText_Postfix(Plant __instance)
        {
            if (__instance.TryGetInterface<IPlantTextHandler>(out var text))
            {
                text.InitText();
            }
            if (__instance.TryGetInterface<IPlantGetTextStringHandler>(out var text2))
            {
                __instance.RegisterText(text2.SetTextColor(), text2.GetTextString, text2.GetTextSize());
            }
        }
    }
    [HarmonyPatch(typeof(FreezedPlant))]
    public static class FreezedPlant_Patch
    {
        [HarmonyPatch(nameof(FreezedPlant.InitFreezedPlant))]
        [HarmonyPrefix]
        public static bool InitFreezedPlant_Prefix(FreezedPlant __instance, PlantType thePlantType)
        {
            if (__instance == null) return true;

            if (
                PlantMgr.IsTypeIn1x1
                (
                    __instance.theItemColumn, __instance.theItemRow,
                    (Plant p) =>
                        __instance.TryGetInterface<ICustomPF>(out var pf) && pf.IsImmune && p.thePlantType == thePlantType ||
                        (p.TryGetInterface<IPlantDieRedirector>(out var r) && !r.CanBeFrozen && p.thePlantType == thePlantType)
                )
            )
            {
                __instance.Die();
                return false;
            }
            return true;
        }
        [HarmonyPatch(nameof(FreezedPlant.FreezePlant))]
        [HarmonyPrefix]
        public static bool FreezePlant_Prefix(Plant plant) =>
        !(plant.TryGetInterface<IPlantDieRedirector>(out var r) && !r.CanBeFrozen
                || plant.TryGetInterface<ICustomPF>(out var pf) && pf.IsImmune);
    }
    [HarmonyPatch(typeof(UltimateSwordZombie.__c))]
    public static class UltimateSwordZombie___c_Patch
    {
        [HarmonyPatch(nameof(UltimateSwordZombie.__c._UseShovel_b__11_0))]
        [HarmonyPrefix]
        public static bool AttackEffect_Prefix(Plant p, ref bool __result)
        {
            if (p == null) return true;
            if (p.TryGetInterface<IPlantDieRedirector>(out var r) && !r.CanDie)
            {
                p.thePlantHealth = p.thePlantMaxHealth;
                p.UpdateText();
                __result = false;
                return false;
            }
            else if (p.TryGetInterface<ICustomPF>(out var pf) && pf.IsImmune)
            {
                p.thePlantHealth = p.thePlantMaxHealth;
                p.UpdateText();
                __result = false;
                return false;
            }
            return true;
        }
    }
    [HarmonyPatch(typeof(FootballBoss))]
    public static class FootballBoss_Patch
    {
        [HarmonyPatch(nameof(FootballBoss.OnTriggerStay2D))]
        [HarmonyPrefix]
        public static bool OnTriggerStay2D_Prefix(FootballBoss __instance, Collider2D collision)
        {
            if(collision!= null && collision.TryGetComponent(out Plant p) && __instance != null && __instance.theStatus == ZombieStatus.Default && __instance.theZombieRow == p.thePlantRow)
            {
                if (p == null) return true;
                if (p.TryGetInterface<IPlantDieRedirector>(out var r) && r.CanDie)
                {
                    goto reset;
                }
                else if (p.TryGetInterface<ICustomPF>(out var pf) && pf.IsImmune)
                {
                    goto reset;
                }
                return true;
                reset:
                p.thePlantHealth = p.thePlantMaxHealth;
                p.UpdateText();
                if(__instance.Alive)
                {
                    __instance.attributeCountDown = 0;
                    __instance.RealKnockBack(0.5f);
                    ParticleManager.Instance.SetParticle(ParticleType.Pow,__instance.col.bounds.center).transform.localScale*=3;
                    GameAPP.PlaySound(SoundType.Bonk);
                    __instance.ChangeStatus(ZombieStatus.Raised);
			        __instance.anim.SetTrigger("jump");
                }
                return false;
            }
            return true;
        }
    }

    [HarmonyPatch(typeof(Shooter))]
    public class Shooter_Patch
    {
        [HarmonyPatch(nameof(Shooter.AnimShoot))]
        [HarmonyPrefix]
        public static bool AnimShoot_Prefix(Shooter __instance, ref Bullet __result)
        {
            if(__instance == null) return true;
            foreach (var comp in __instance.GetComponents<MonoBehaviour>())
            {
                if (comp is IRedirectAnimShoot)
                {
                    __result = (comp as IRedirectAnimShoot)!.Shoot1();
                    return false;
                }
            }
            return true;
        }
        /*
        [HarmonyPatch(nameof(Shooter.AnimShoot2))]
        [HarmonyPrefix]
        public static bool AnimShoot2_Prefix(Shooter __instance)
        {
            if(__instance == null) return true;
            foreach (var comp in __instance.GetComponents<MonoBehaviour>())
            {
                if (comp is IRedirectAnimShoot2)
                {
                    (comp as IRedirectAnimShoot2)!.Shoot2();
                    return false;
                }
            }
            return true;
        }
        */
    }
    [HarmonyPatch(typeof(PlantDataMenu))]
    public static class PlantDataMenuPatch
    {
        [HarmonyPatch(nameof(PlantDataMenu.GetPlantInfo))]
        [HarmonyPostfix]
        public static void Start_Postfix(PlantDataMenu __instance, ref string __result)
        {
            if (__instance == null || __instance.IsDestroyed() || __instance.plant == null || __instance.plant.IsDestroyed()) return;

            if (!__instance.plant.TryGetInterface<IGetPlantInfo>(out var basePlant)) return;

            var info = basePlant.GetLiveInfo();
            if (info.Count == 0) return;
            
            foreach (var pair in info)
                __result+=$"{pair.Key}：{pair.Value}\n";

            __result.TrimEnd();
        }
    }
    [HarmonyPatch(typeof(UltimateFootballZombie))]
    public static class UltimateFootballZombie_Patch
    {
        [HarmonyPatch(nameof(UltimateFootballZombie.AttackEffect))]
        [HarmonyPrefix]
        public static bool AttackEffect_Prefix(Plant plant)
        {
            if (plant.TryGetInterface<ICustomPF>(out var pf) && pf.IsImmune)
            {
                plant.thePlantHealth = plant.thePlantMaxHealth;
                plant.UpdateText();
                return false;
            }
            return true;
        }
    }
    #endregion
    #region Custom zombie behaviour
    [HarmonyPatch(typeof(Zombie))]
    public static class Zombie_Patch
    {
        [HarmonyPatch(nameof(Zombie.AttackEffect))]
        [HarmonyPrefix]
        public static bool AttackEffect_Prefix(Zombie __instance, Plant plant)
        {
            if (__instance == null || plant == null) return true;
            if (__instance.TryGetComponent<BaseCustomZombie>(out var z))
            {
                return z.AttackEffect(plant);
            }
            return true;
        }
        [HarmonyPatch(nameof(Zombie.Die))]
        [HarmonyPrefix]
        public static void Die_Prefix(Zombie __instance, ref int reason)
        {
            if (__instance == null || !Tools.InGame()) return;
            if (__instance.theStatus == ZombieStatus.Dying)
            {
                if (reason == __instance.dieReason)
                {
                    return;
                }
            }
            if (__instance.TryGetComponent<CustomLevelComponent>(out var customLevelComponent))
            {
                customLevelComponent.OnZombieDie(__instance, reason);
            }
        }
        [HarmonyPatch(nameof(Zombie.Awake))]
        [HarmonyPostfix]
        public static void Awake_Postfix(Zombie __instance)
        {
            if (__instance == null || !Tools.InGame())
                return;

            if (!DataMgr.zombieDatas.TryGetValue(__instance.theZombieType, out var data))
                return;

            // Attack damage
            __instance.theAttackDamage = data.theAtackDamage;

            // FIRST ARMOR
            if (!string.IsNullOrEmpty(data.theFirstArmorPath))
            {
                var firstObj = __instance.transform.FindChild(data.theFirstArmorPath);
                if (firstObj != null)
                {
                    __instance.theFirstArmor = firstObj.gameObject;
                    __instance.theFirstArmorType = data.theFirstArmorType;
                    __instance.theFirstArmorMaxHealth = data.theFirstArmorHealth;
                }
            }

            // SECOND ARMOR
            if (!string.IsNullOrEmpty(data.theSecondArmorPath))
            {
                var secondObj = __instance.transform.FindChild(data.theSecondArmorPath);
                if (secondObj != null)
                {
                    __instance.theSecondArmor = secondObj.gameObject;
                    __instance.theSecondArmorType = data.theSecondArmorType;
                    __instance.theSecondArmorMaxHealth = data.theSecondArmorHealth;
                }
            }

            __instance.UpdateHealthText();
        }
    }
    #endregion
    #region Custom bullet behaviour
    [HarmonyPatch(typeof(Bullet_pea))]
    public static class Bullet_pea_Patch
    {
        [HarmonyPatch(nameof(Bullet_pea.HitZombie))]
        [HarmonyPrefix]
        public static bool HitZombie_Prefix(Bullet_pea __instance, Zombie zombie)
        {
            if (__instance.TryGetComponent<BaseCustomBullet>(out var a))
            {
                return a.HitZombie(zombie);
            }
            return true;
        }
        [HarmonyPatch(nameof(Bullet_pea.HitPlant))]
        [HarmonyPrefix]
        public static bool HitPlant_Prefix(Bullet_pea __instance, Plant plant)
        {
            if (__instance.TryGetComponent<BaseCustomBullet>(out var a))
            {
                return a.HitPlant(plant);
            }
            return true;
        }
    }
    [HarmonyPatch(typeof(Bullet_sword))]
    public static class Bullet_sword_Patch
    {
        [HarmonyPatch(nameof(Bullet_sword.HitZombie))]
        [HarmonyPrefix]
        public static bool HitZombie_Prefix(Bullet_sword __instance, Zombie zombie)
        {
            if (__instance.TryGetComponent<BaseCustomBullet>(out var a))
            {
                return a.HitZombie(zombie);
            }
            return true;
        }
    }
    [HarmonyPatch(typeof(ItemManager))]
    public class ItemManager_Patch
    {
        [HarmonyPatch(nameof(ItemManager.SetBucket))]
        [HarmonyPrefix]
        public static void SetBucket_Prefix(ItemManager __instance)
        {
            foreach(var i in DataMgr.CustomBuckets)
                __instance.bucketPrefabs.TryAdd(i.Key,i.Value);
        }
    }
    [HarmonyPatch(typeof(Bullet))]
    public static class Bullet_Patch
    {
        [HarmonyPatch(nameof(Bullet.CheckZombie))]
        [HarmonyPrefix]
        public static bool CheckZombie_Prefix(Bullet __instance, Zombie zombie)
        {
            if (__instance.TryGetComponent<BaseCustomBullet>(out var a))
            {
                return a.HitZombieCondition(zombie);
            }
            return true;
        }
    }
    [HarmonyPatch(typeof(Bullet_cabbage))]
    public static class Bullet_cabbage_Patch
    {
        [HarmonyPatch(nameof(Bullet_cabbage.HitZombie))]
        [HarmonyPrefix]
        public static bool HitZombie_Prefix(Bullet_cabbage __instance, Zombie zombie)
        {
            if (__instance.TryGetComponent<BaseCustomBullet>(out var a))
            {
                return a.HitZombie(zombie);
            }
            return true;
        }
        [HarmonyPatch(nameof(Bullet_cabbage.HitLand))]
        [HarmonyPrefix]
        public static bool HitPlant_Prefix(Bullet_cabbage __instance)
        {
            if (__instance.TryGetComponent<BaseCustomBullet>(out var a))
            {
                return a.HitLand();
            }
            return true;
        }
    }
    #endregion
    #region Custom levels
    // =========================
    // UIMgr
    // =========================
    [HarmonyPatch(typeof(UIMgr))]
    public static class UIMgr_Patch
    {
        [HarmonyPatch(nameof(UIMgr.GetSceneType))]
        [HarmonyPrefix]
        public static bool GetSceneType_Prefix(
            LevelType theLevelType,
            int theLevelNumber,
            ref SceneType __result)
        {
            bool isCustom = DataMgr.LoadedCustomLevels
                .Any(x => x.LevelType == theLevelType && x.LevelID == theLevelNumber);

            if (!isCustom)
                return true;

            var entity = DataMgr.LoadedCustomLevels
                .First(x => x.LevelType == theLevelType && x.LevelID == theLevelNumber);

            __result = entity.SceneType;
            return false;
        }

        [HarmonyPatch(nameof(UIMgr.EnterGame))]
        [HarmonyPostfix]
        public static void EnterGame_Postfix(
            LevelType levelType,
            int levelNumber)
        {
            bool isCustom = DataMgr.LoadedCustomLevels
                .Any(x => x.LevelType == levelType && x.LevelID == levelNumber);

            if (!isCustom)
            {
                GlobalTracker.IsCustomLevel = false;
                GlobalTracker.CustomLevelID = -1;
                return;
            }

            var entity = DataMgr.LoadedCustomLevels
                .First(x => x.LevelType == levelType && x.LevelID == levelNumber);

            GlobalTracker.IsCustomLevel = true;
            GlobalTracker.CustomLevelID = entity.LevelID;

            var map = entity.MapRoadTypes;
            if (map == null)
                return;

            int rows = map.GetLength(0);
            int cols = map.GetLength(1);

            var board = InstanceManager.Board;
            board.rowNum = rows;

            var gs = board.gridSystem;

            for (int row = 0; row < rows; row++)
            {
                var grid = gs.GetGrid(0, row);
                board.roadType[row] = grid.boxType;
            }

            for (int col = 0; col < cols; col++)
            {
                for (int row = 0; row < rows; row++)
                {
                    var grid = gs.GetGrid(col, row);
                    grid.boxType = (BoxType)map[row, col];
                }
            }

            if (DataMgr.CustomLevelComponents.TryGetValue(entity.LevelID, out var type))
                board.gameObject.AddComponent(type.ToIl2CppType());

            if (entity.SceneBackground != null)
            {
                board.background.transform
                    .FindChild("bg")
                    .FindChild("bg")
                    .GetComponent<SpriteRenderer>()
                    .sprite = entity.SceneBackground;
            }

            board.boardTag = entity.BoardTag;
            board.theSun = entity.SunCounter;

            if (TravelMgr.Instance != null)
            {
                TravelMgr.Instance.data.advBuffs = (entity.AdvBuffs ?? new()).ToIl2CppList();
                TravelMgr.Instance.data.ultiBuffs = (entity.UltiBuffs ?? new()).ToIl2CppList();
                TravelMgr.Instance.data.travelDebuffs = (entity.TravelDebuffs ?? new()).ToIl2CppList();
                TravelMgr.Instance.data.unlockedPlants = (entity.TravelUnlocks ?? new()).ToIl2CppList();
            }

            entity.EnterAction?.Invoke();
        }

        [HarmonyPatch(nameof(UIMgr.EnterChallengeMenu))]
        [HarmonyPostfix]
        public static void EnterChallengeMenu_Postfix()
        {
            if (DataMgr.LoadedCustomLevels.Count == 0)
                return;

            ModLogger.LogInfo("Initializing custom level button.");
            GameAPP.Instance.StartCoroutine(init());

            static IEnumerator init()
            {
                yield return null;
                yield return null;

                var levels = GameAPP.canvas.GetChild(0).FindChild("Levels");
                var firstBtns = levels.FindChild("FirstBtns");

                if (firstBtns.FindChild("LoadedCustomLevels") != null)
                    yield break;

                GameObject custom = Object.Instantiate(firstBtns.GetChild(0).gameObject, firstBtns);
                custom.name = "LoadedCustomLevels";
                custom.transform.localPosition =
                    MathHelper.GetLevelButtonPosition((firstBtns.childCount - 1) % 6,
                                                    (firstBtns.childCount - 1) / 6);

                var window = custom.transform.FindChild("Window");
                window.FindChild("Name").GetComponent<TextMeshProUGUI>().text = "更多二创关卡";

                var adv = levels.FindChild("PageAdvantureLevel");
                var customLevels = Object.Instantiate(adv.gameObject, levels);
                customLevels.SetActive(false);
                customLevels.name = "PageMoreLevels";

                var pages = customLevels.transform.FindChild("Pages");
                var levelSample = Object.Instantiate(
                    pages.FindChild("Page1").FindChild("Lv1").gameObject);

                foreach (var t in pages.FindChild("Page1").GetComponentsInChildren<Transform>(true))
                    if (t != pages.FindChild("Page1"))
                        Object.Destroy(t.gameObject);

                var pageSample = Object.Instantiate(pages.FindChild("Page1").gameObject);
                var rt = pageSample.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = Vector2.zero;
                rt.localPosition = Vector3.zero;
                rt.localScale = Vector3.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;

                Object.Destroy(pages.FindChild("Page1").gameObject);
                Object.Destroy(pages.FindChild("Page2").gameObject);
                Object.Destroy(pages.FindChild("Page3").gameObject);

                int levelIndex = 0;
                ModLogger.LogInfo("Initialized custom level button.");

                yield return null;

                foreach (var level in DataMgr.LoadedCustomLevels)
                {
                    if (levelIndex % 18 == 0)
                    {
                        var newPage = Object.Instantiate(pageSample, pages);
                        newPage.name = $"Pages{(levelIndex / 18) + 1}";
                        var rt2 = newPage.GetComponent<RectTransform>();
                        rt2.anchorMin = new Vector2(0.5f, 0.5f);
                        rt2.anchorMax = new Vector2(0.5f, 0.5f);
                        rt2.pivot = new Vector2(0.5f, 0.5f);
                        rt2.anchoredPosition = Vector2.zero;
                        rt2.localPosition = Vector3.zero;
                        rt2.localScale = Vector3.one;
                        rt2.offsetMin = Vector2.zero;
                        rt2.offsetMax = Vector2.zero;

                    }

                    int col = levelIndex % 6;
                    int row = (levelIndex / 6) % 3;
                    int page = levelIndex / 18;

                    var pageObj = pages.FindChild($"Pages{page + 1}");

                    var item = Object.Instantiate(levelSample, pageObj);
                    item.name = $"Lv{level.LevelID}";
                    item.transform.localPosition =
                        MathHelper.GetLevelButtonPosition(col, row);

                    if (level.LevelSprite != null)
                        item.GetComponent<Image>().sprite = level.LevelSprite;

                    var win = item.transform.Find("Window");
                    win.Find("Name").GetComponent<TextMeshProUGUI>().text = level.LevelName;

                    var victory = item.transform.Find("Window/Trophy").gameObject;
                    victory.SetActive(LevelProgressionManager.IsCompleted(level.LevelID));

                    var btn = win.GetComponent<Advanture_Btn>();
                    btn.levelType = level.LevelType;
                    btn.buttonNumber = level.LevelID;
                    /*
                    if(item.TryGetComponent<CheckAdv>(out var c))
                    {
                        Object.DestroyImmediate(c);
                    }
                    */
                    if(CustomLevelMgr.CanUnlockLevel.TryGetValue(level.LevelID, out var func))
                    {
                        item.SetActive(func());
                    }
                    
                    //ModLogger.LogInfo("Created level " + level.LevelName + " ID " + level.LevelID + " in custom levels page.");

                    levelIndex++;
                }

                window.GetComponent<FirstBtns>().pageToOpen = customLevels;
                window.GetComponent<FirstBtns>().originPosition = custom.transform.localPosition;

                Object.Destroy(pageSample);
                Object.Destroy(levelSample);
            }
        }
    }
    [HarmonyPatch(typeof(CheckAdv))]
    public class CheckAdv_Patch
    {
        [HarmonyPatch(nameof(CheckAdv.Start))]
        [HarmonyPostfix]
        public static void Start_Postfix(CheckAdv __instance)
        {
            if (CustomLevelMgr.CanUnlockLevel.ContainsKey(__instance.transform.GetChild(1).GetComponent<Advanture_Btn>().buttonNumber))
            {
                __instance.gameObject.SetActive(true);
            }
        }
    }
    /*
    [HarmonyPatch(typeof(CardUI))]
    public class CardUI_Patch
    {
        [HarmonyPatch(nameof(CardUI.SetImage),[typeof(int)])]
        [HarmonyPostfix]
        public static void SetImage_int_Postfix(CardUI __instance)
        {
            Image image;
            if (__instance.TryGetComponent(out image) && __instance.TryGetComponent<SelectWorldPlants.CustomCardComponent>(out var comp))
            {
                image.sprite = comp.newBg;
            }
        }
        [HarmonyPatch(nameof(CardUI.SetImage),[typeof(CardBgType)])]
        [HarmonyPostfix]
        public static void SetImage_CardBgType_Postfix(CardUI __instance)
        {
            Image image;
            if (__instance.TryGetComponent(out image) && __instance.TryGetComponent<SelectWorldPlants.CustomCardComponent>(out var comp))
            {
                image.sprite = comp.newBg;
            }
        }
    }
    */

    // =========================
    // PrizeMgr
    // =========================

    [HarmonyPatch(typeof(PrizeMgr))]
    public static class Patch_PrizeMgr_EnterNextMenu
    {
        [HarmonyPatch(nameof(PrizeMgr.EnterNextMenu))]
        [HarmonyPrefix]
        public static void Prefix()
        {
            if (!GlobalTracker.IsCustomLevel)
                return;

            LevelProgressionManager.MarkCompleted(GlobalTracker.CustomLevelID);

            GlobalTracker.IsCustomLevel = false;
            GlobalTracker.CustomLevelID = -1;
        }
    }

    // =========================
    // WaveManager
    // =========================

    [HarmonyPatch(typeof(WaveManager))]
    public static class WaveManager_Patch
    {
        [HarmonyPatch(nameof(WaveManager.GetMaxWave))]
        [HarmonyPrefix]
        public static bool Prefix(LevelType levelType, int level, ref int __result)
        {
            bool isCustom = DataMgr.LoadedCustomLevels
                .Any(x => x.LevelType == levelType && x.LevelID == level);

            if (!isCustom)
                return true;

            var entity = DataMgr.LoadedCustomLevels
                .First(x => x.LevelType == levelType && x.LevelID == level);

            __result = entity.MaxWave;
            return false;
        }
    }
    public static class PatchData
    {
        public static bool TryGetCustomLevel(LevelType theLevelType, int theLevelNumber, out BaseCustomLevelData data)
        {
            bool isCustom = DataMgr.LoadedCustomLevels
                .Any(x => x.LevelType == theLevelType && x.LevelID == theLevelNumber);

            if (!isCustom)
            {
                data = default;
                return false;
            }

            data = DataMgr.LoadedCustomLevels
                .First(x => x.LevelType == theLevelType && x.LevelID == theLevelNumber);

            return true;
        }
    }

    // =========================
    // InitZombieList
    // =========================

    [HarmonyPatch(typeof(InitZombieList))]
    public static class InitZombieList_Patch
    {
        [HarmonyPatch(nameof(InitZombieList.PickZombie))]
        [HarmonyPrefix]
        public static void PickZombie_Prefix(SpawnZombieConfig config, int wave)
        {
            if (PatchData.TryGetCustomLevel(GameAPP.theBoardType, GameAPP.theBoardLevel, out var levelData))
            {
                foreach (var z in levelData.ZombieTypes)
                    InitZombieList.zombieToSpawns.Add(z);
            }
            var key = (GameAPP.theBoardType, GameAPP.theBoardLevel);
            if (DataMgr.AddedZombiesInLevel.TryGetValue(key, out var zombieTypes))
            {
                foreach (var z in zombieTypes)
                    InitZombieList.zombieToSpawns.Add(z);
            }

            if (wave % 10 == 0)
            {
                ZombieMgr.TrySetDTierZombies(
                    Instance,
                    wave,
                    Instance.theCurrentSurvivalRound,
                    [.. InitZombieList.zombieToSpawns]
                );
            }
        }
    }
    [HarmonyPatch(typeof(InitBoard))]
    public static class InitBoardPatch
    {
        [HarmonyPatch(nameof(InitBoard.PreSelectCard))]
        [HarmonyPostfix]
        public static void PreSelectCard_Postfix(InitBoard __instance)
        {
            bool isCustom = DataMgr.LoadedCustomLevels
                .Any(x => x.LevelType == GameAPP.theBoardType &&
                        x.LevelID == GameAPP.theBoardLevel);

            if (!isCustom)
                return;

            var entity = DataMgr.LoadedCustomLevels
                .First(x => x.LevelType == GameAPP.theBoardType &&
                            x.LevelID == GameAPP.theBoardLevel);
            if (entity.selection != CustomLevelSelection.PreSelected) return;
            foreach (var c in entity.SelectTypes)
            {
                __instance.PreSelect(c);
            }
        }
        /*
        [HarmonyPatch(nameof(InitBoard.MoveOverEvent))]
        [HarmonyPrefix]
        public static bool MoveOverEvent_Prefix(InitBoard __instance, ref string direction)
        {
            bool isCustom = DataMgr.LoadedCustomLevels
                .Any(x => x.LevelType == GameAPP.theBoardType &&
                        x.LevelID == GameAPP.theBoardLevel);

            if (!isCustom)
                return true;

            var levelData = DataMgr.LoadedCustomLevels
                .First(x => x.LevelType == GameAPP.theBoardType &&
                            x.LevelID == GameAPP.theBoardLevel);
            if (direction == "right")
            {
                if (__instance.board != null)
                {
                    if (!__instance.board.boardTag.disableSelectCard)
                    {
                        // 设置游戏状态
                        GameAPP.theGameStatus = GameStatus.Selecting;

                        // UI控制
                        InGameUI.Instance.ConveyorBelt.SetActive(false);
                        InGameUI.Instance.Bottom.SetActive(true);

                        // 启动协程移动UI元素
                        __instance.StartCoroutine(__instance.MoveDirection(InGameUI.Instance.SeedBank, 79f, 0));
                        __instance.StartCoroutine(__instance.MoveDirection(InGameUI.Instance.Bottom, 525f, 1));
                    }
                    else
                    {
                        // 延迟执行方法
                        __instance.Invoke("LeftMoveCamera", 1.5f);
                        InGameUI.Instance.Bottom.SetActive(false);
                    }
                }
            }
            else if (direction == "left")
            {
                if (__instance.board == null) return false;

                if (__instance.board.boardTag.disableSelectCard)
                {
                    if (__instance.board.cardBank)
                    {
                        __instance.StartCoroutine(__instance.MoveDirection(InGameUI.Instance.SeedBank, 79f, 0));
                        __instance.AddCard();
                    }
                    else
                    {
                        InGameUI.Instance.SeedBank.SetActive(false);
                    }
                    InGameUI.Instance.Bottom.SetActive(false);
                }

                // 音量渐变协程
                __instance.StartCoroutine(__instance.DecreaseVolume());

                // 降低UI位置
                InGameUI.Instance.LowerUI();

                // 初始化割草机（特定模式下）
                if (!__instance.board.boardTag.disableMower)
                {
                    __instance.InitMower();
                }

                // 雾效果移动
                if (__instance.board.fog != null)
                {
                    Vector3 fogPosition = __instance.board.fog.transform.position;
                    Vector3 boardPosition = __instance.board.background.transform.position;

                    FogMgr.Instance.MoveObject(
                        new(fogPosition.x,
                        fogPosition.y,
                        boardPosition.z),
                        10f  // 移动速度
                    );
                }
                float invokeDelay = 0.5f;
                __instance.Invoke("ReadySetPlant", invokeDelay);
            }
            return false;
        }
        */
    }

    // =========================
    // InGameUI (Level Name)
    // =========================

    [HarmonyPatch(typeof(InGameUI))]
    public static class InGameUI_Patch
    {
        [HarmonyPatch(nameof(InGameUI.SetUniqueText))]
        [HarmonyPostfix]
        public static void Postfix(InGameUI __instance)
        {
            bool isCustom = DataMgr.LoadedCustomLevels
                .Any(x => x.LevelType == GameAPP.theBoardType &&
                        x.LevelID == GameAPP.theBoardLevel);

            if (!isCustom)
                return;

            var entity = DataMgr.LoadedCustomLevels
                .First(x => x.LevelType == GameAPP.theBoardType &&
                            x.LevelID == GameAPP.theBoardLevel);

            __instance.SetLevelName(entity.LevelName);
        }
    }
    [HarmonyPatch(typeof(ConveyManager))]
    public static class ConveyManagerPatch
    {
        [HarmonyPatch(nameof(ConveyManager.Awake))]
        [HarmonyPostfix]
        public static void PostAwake(ConveyManager __instance)
        {
            bool isCustom = DataMgr.LoadedCustomLevels
                .Any(x => x.LevelType == GameAPP.theBoardType &&
                        x.LevelID == GameAPP.theBoardLevel);

            if (!isCustom)
                return;

            // Fetch the custom level entity
            var entity = DataMgr.LoadedCustomLevels
                .First(x => x.LevelType == GameAPP.theBoardType &&
                            x.LevelID == GameAPP.theBoardLevel);
            if (entity.selection != CustomLevelSelection.Convey) return;
            __instance.plants = entity.SelectTypes.ToList().ToIl2CppList();
        }

        [HarmonyPatch(nameof(ConveyManager.GetCardPool))]
        [HarmonyPostfix]
        public static void PostGetCardPool(ref Il2CppSystem.Collections.Generic.List<PlantType> __result)
        {
            bool isCustom = DataMgr.LoadedCustomLevels
                .Any(x => x.LevelType == GameAPP.theBoardType &&
                        x.LevelID == GameAPP.theBoardLevel);

            if (!isCustom)
                return;

            // Fetch the custom level entity
            var entity = DataMgr.LoadedCustomLevels
                .First(x => x.LevelType == GameAPP.theBoardType &&
                            x.LevelID == GameAPP.theBoardLevel);
            if (entity.selection != CustomLevelSelection.Convey) return;
            __result = entity.SelectTypes.ToList().ToIl2CppList();
        }
    }
    [HarmonyPatch(typeof(AnimUIOver))]
    public static class AnimUIOver_Patch
    {
        [HarmonyPatch(nameof(AnimUIOver.Die))]
        [HarmonyPostfix]
        public static void Die_Postfix()
        {
            if(PatchData.TryGetCustomLevel(GameAPP.theBoardType,GameAPP.theBoardLevel, out var data))
            {
                data.EnterGameAction(Instance);
            }
        }
    }

    // =========================
    // Lawnf (Music)
    // =========================

    [HarmonyPatch(typeof(Lawnf))]
    public static class Lawnf_Patch
    {
        [HarmonyPatch(nameof(Lawnf.SetMusic))]
        [HarmonyPostfix]
        public static void SetMusic_Postfix(ref Board board)
        {
            bool isCustom = DataMgr.LoadedCustomLevels
                .Any(x => x.LevelType == GameAPP.theBoardType &&
                        x.LevelID == GameAPP.theBoardLevel);

            if (!isCustom)
                return;

            var entity = DataMgr.LoadedCustomLevels
                .First(x => x.LevelType == GameAPP.theBoardType &&
                            x.LevelID == GameAPP.theBoardLevel);

            if (entity.MusicType != (MusicType)(-1))
                GameAPP.Instance.PlayMusic(entity.MusicType);
        }
        #endregion
    #region Lawnf
        [HarmonyPatch(nameof(Lawnf.TravelDebuff))]
        [HarmonyPostfix]
        public static void TravelDebuff_Postfix(TravelDebuff buff, ref bool __result)
        {
            if (buff == (TravelDebuff)1018 || buff == (TravelDebuff)1019)
            {
                __result = false;
            }
        }
        [HarmonyPatch(nameof(Lawnf.IsUltiPlant))]
        [HarmonyPostfix]
        public static void IsUltiPlant_Postfix(ref PlantType thePlantType, ref bool __result)
        {
            if (DataMgr.CustomUltiPlants.Contains(thePlantType))
            {
                __result = true;
            }
            else if (!Enum.IsDefined(thePlantType) && !DataMgr.CustomUltiPlants.Contains(thePlantType))
            {
                __result = false;
            }
        }
    }
    #endregion
    #region Runtime board behaviour
    [HarmonyPatch(typeof(Board))]
    public class Board_Patch
    {
        /*
        [HarmonyPatch(nameof(Board.OnPlantCreate))]
        [HarmonyPrefix]
        public static void OnPlantCreate_Prefix(Board __instance, Plant plant)
        {
            if (__instance == null) return;
            if (__instance.TryGetComponent<CustomLevelComponent>(out var customLevelComponent))
            {
                customLevelComponent.OnPlantCreate(plant);
            }
        }
        [HarmonyPatch(nameof(Board.OnPlantDie))]
        [HarmonyPrefix]
        public static void OnPlantDie_Prefix(Board __instance, Plant plant, ref DieReason plantDieReason)
        {
            if (__instance == null) return;
            if (__instance.TryGetComponent<CustomLevelComponent>(out var customLevelComponent))
            {
                customLevelComponent.OnPlantDie(plant, plantDieReason);
            }
        }
        */
        [HarmonyPatch(nameof(Board.Awake))]
        [HarmonyPrefix]
        public static void Awake_Prefix(Board __instance)
        {
            if (__instance == null) return;
            __instance.AddComponent<BoardBehaviour>();
        }
    }
    #endregion
    #region Custom buffs
    [HarmonyPatch(typeof(TravelMgr))]
    public static class TravelMgr_Patch
    {
        [HarmonyPatch(nameof(TravelMgr.GetUnlocksPool))]
        [HarmonyPriority(Priority.First)]
        [HarmonyPostfix]
        public static void PostGetUnlocksPool(TravelMgr __instance, ref Il2CppSystem.Collections.Generic.List<TravelUnlocks> __result)
        {
            foreach (var id in DataMgr.CustomTravelUnlocks)
            {
                var unlock = id;
                if (!__result.Contains(unlock))
                    __result.Add(unlock);
            }
        }
        [HarmonyPatch(nameof(TravelMgr.GetUltiBuffPool))]
        [HarmonyPriority(Priority.First)]
        [HarmonyPostfix]
        public static void GetUltiBuffPool_PostFix(TravelMgr __instance, ref Il2CppSystem.Collections.Generic.List<UltiBuff> __result)
        {
            foreach (var id in DataMgr.CustomStrongUltimateInfo)
            {
                if (TravelDictionary.PlantToUnlock.ContainsKey(id.Key) && Lawnf.TravelUnlock(TravelDictionary.PlantToUnlock[id.Key]))
                {
                    if (!__result.Contains(id.Value.Item2))
                        __result.Add(id.Value.Item2);

                    if (!__result.Contains(id.Value.Item3))
                        __result.Add(id.Value.Item3);
                }
            }
        }
    }/*
    
    [HarmonyPatch(typeof(TravelBuffOptionButton))]
    public static class TravelBuffOptionButtonPatch
    {
        [HarmonyPrefix]
        [HarmonyPatch(nameof(TravelBuffOptionButton.SetPlant), new Type[] { })]
        public static bool PreSetPlant(TravelBuffOptionButton __instance)
        {
            string text = __instance.buff.ToString();
            Match m = Regex.Match(text, @"EnumValue(\d+)");
            if (!m.Success)
                return true;

            if (!int.TryParse(m.Groups[1].Value, out int enumValue))
                return true;

            if (!DataMgr.UnlockValueToPlantType.TryGetValue(enumValue, out int plantType))
                return true;

            if (!DataMgr.CustomStrongUltiPlants.ContainsKey(plantType))
                return true;

            __instance.SetPlant((ID)plantType);
            return false;
        }
    }//*/
    #endregion
    [HarmonyPatch(typeof(ZombieDataManager), nameof(ZombieDataManager.GetZombieData))]
    public static class ZombieDataManager_GetZombieData_Patch
    {
        [HarmonyPostfix]
        public static void Postfix(ZombieType zombieType, ref ZombieDataManager.ZombieData __result)
        {
            if (DataMgr.CustomZombieSpawns.TryGetValue(zombieType, out var val))
            {
                __result.summonLevel = val.Item1;
                __result.summonWeight = val.Item2;
            }
        }
    }
    [HarmonyPatch(typeof(OptionBtn))]
    public static class OptionBtn_Patch
    {
        [HarmonyPatch(nameof(OptionBtn.PassAdvantureLevel))]
        [HarmonyPostfix]
        public static void PassAdvantureLevel_Postfix()
        {
            LevelProgressionManager.Load();
            foreach (var i in BranchAdventureManager.CustomAdventureLevels)
            {
                LevelProgressionManager.MarkCompleted(i);
            }
        }
        [HarmonyPatch(nameof(OptionBtn.PassAllLevel))]
        [HarmonyPostfix]
        public static void PassAllLevel_Postfix()
        {
            LevelProgressionManager.Load();
            foreach (var i in LevelProgressionManager.CompletedLevels.Keys)
            {
                LevelProgressionManager.MarkCompleted(i);
            }
        }
        [HarmonyPatch(nameof(OptionBtn.ResetAllLevel))]
        [HarmonyPostfix]
        public static void ResetAllLevel_Postfix()
        {
            LevelProgressionManager.Load();
            foreach (var i in LevelProgressionManager.CompletedLevels.Keys)
            {
                LevelProgressionManager.MarkNotCompleted(i);
            }
        }
    }
    #region Mouse
    [HarmonyPatch(typeof(Mouse))]
    public static class Mouse_Patch
    {
        [HarmonyPostfix]
        [HarmonyPatch(nameof(Mouse.LeftClickWithNothing))]
        public static void LeftClickWithNothing_Postfix(Mouse __instance)
        {
            foreach (GameObject gameObject in (IEnumerable<GameObject>)[..from RaycastHit2D raycastHit2D in
                                           Physics2D.RaycastAll(Camera.main.ScreenToWorldPoint(Input.mousePosition),
                                           Vector2.zero) select raycastHit2D.collider.gameObject])
                if (gameObject.TryGetComponent<Plant>(out var plant))
                    if (plant.TryGetInterface<ICustomClick>(out var click))
                        click.OnClicked(__instance);
        }
        [HarmonyPatch(nameof(Mouse.LeftClickWithSomeThing))]
        [HarmonyPostfix]
        public static void PostLeftClickWithSomeThing(Mouse __instance)
        {
            // must have a plant and an item
            if (__instance.cannonPlant == null || __instance.theItemOnMouse == null)
                return;

            // plant must have a handler
            if(!__instance.cannonPlant.TryGetInterface<IPlantCannonAimHandler>(out var handler)) return;

            // item name must match the handler's cannon name
            if (__instance.theItemOnMouse.name != handler.CannonName)
                return;

            // compute aim position ONCE here
            Vector2 pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            // call modder's aim logic
            handler.OnCannonAimed(pos);

            // clear the item
            __instance.ClearItemOnMouse(true);
        }
    }
    #endregion
    [HarmonyPatch(typeof(UltimateTorch))]
    public static class UltimateTorch_Patch
    {
        [HarmonyPatch(nameof(UltimateTorch.OnTriggerEnter2D))]
        [HarmonyPrefix]
        public static bool OnTriggerEnter2D_Prefix(UltimateTorch __instance, Collider2D collision)
        {
            if (collision == null) return true;

            if (!collision.TryGetComponent<Bullet>(out var bullet))
                return true;

            if (!__instance.CheckFire(bullet))
                return true;

            // Advanced buff: 0x1778 → 6008 → (AdvBuff)6008
            if (Lawnf.TravelAdvanced((AdvBuff)6008))
            {
                bullet.Damage = bullet.Damage + bullet.Damage / 2;
            }

            // Ultimate buff: 6 → (UltiBuff)6
            int attributeCount = __instance.attributeCount;
            int threshold = Lawnf.TravelUltimate((UltiBuff)6)
                ? attributeCount / 2
                : attributeCount;

            // Your managed dictionary
            if (!UltimateTorchBehaviour.FireTypes.TryGetValue(bullet.theBulletType, out var newType))
                return true;

            __instance.board.boardAction.FirePeas(bullet, __instance, bullet.Damage, newType);

            __instance.fireTimes++;

            if (__instance.fireTimes >= threshold)
            {
                __instance.fireTimes = 0;
                __instance.SummonPlant(300);
            }

            return false;
        }
    }
    [HarmonyPatch(typeof(UltimateStarTorch))]
    public static class UltimateStarTorch_Patch
    {
        [HarmonyPatch(nameof(UltimateStarTorch.OnTriggerEnter2D))]
        [HarmonyPrefix]
        public static bool OnTriggerEnter2D_Prefix(UltimateStarTorch __instance, Collider2D collision)
        {
            if (collision == null) return true;

            if (!collision.TryGetComponent<Bullet>(out var bullet))
                return true;

            if (!__instance.CheckFire(bullet))
                return true;

            // Advanced buff: 0x1778 → 6008 → (AdvBuff)6008
            if (Lawnf.TravelAdvanced((AdvBuff)6008))
            {
                bullet.Damage = bullet.Damage + bullet.Damage / 2;
            }

            // Ultimate buff: 6 → (UltiBuff)6
            int attributeCount = __instance.attributeCount;
            int threshold = Lawnf.TravelUltimate((UltiBuff)6)
                ? attributeCount / 2
                : attributeCount;

            // TorchDic equivalent
            if (!UltimateTorchBehaviour.FireTypes.TryGetValue(bullet.theBulletType, out var newType))
                return true;

            __instance.board.boardAction.FirePeas(bullet, __instance, bullet.Damage, newType);

            __instance.fireTimes++;

            if (__instance.fireTimes >= threshold)
            {
                __instance.fireTimes = 0;
                __instance.SummonPlant(300);
            }

            return false;
        }
    }
    [HarmonyPatch(typeof(SuperTorch))]
    public static class SuperTorch_Patch
    {
        [HarmonyPatch(nameof(SuperTorch.OnTriggerEnter2D))]
        [HarmonyPrefix]
        public static bool OnTriggerEnter2D_Prefix(SuperTorch __instance, Collider2D collision)
        {
            if (collision == null) return true;

            if (!collision.TryGetComponent<Bullet>(out var bullet))
                return true;

            // torchWood != this
            if (bullet.torchWood == __instance)
                return true;

            // same team
            if (bullet.Team != __instance.Team)
                return true;

            // moveWay == 5 OR same row
            if (bullet.MoveWay != BulletMoveWay.Free &&
                bullet.theBulletRow != __instance.thePlantRow)
                return true;

            // lookup in your managed dictionary
            if (!SuperTorchBehaviour.FireTypes.TryGetValue(bullet.theBulletType, out var entry))
                return true;

            BulletType newType = entry.Item1;
            int dmgMultiplier = entry.Item2;

            // board + boardAction
            var board = __instance.board;
            if (board == null) return true;

            var action = board.boardAction;
            if (action == null) return true;

            // FirePeas: damage = bullet.Damage * multiplier
            int newDamage = bullet.Damage * dmgMultiplier;

            action.FirePeas(
                bullet,
                __instance,
                newDamage,
                newType,
                true
            );

            return false; // block original IL2CPP logic
        }
    }
}