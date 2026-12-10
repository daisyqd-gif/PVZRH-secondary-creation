using System.Text;
using CustomPlantClass.Runtime.Core;
using CustomPlantClass.Runtime.Tasks;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace MoreCherryChomper
{
    public class UltimateCherrySniperGatling : MonoBehaviour, IPlantGetTextStringHandler, ICustomPF, IPlantDieRedirector, IOverrideDamagePipeline
    {
        public UltimateSniperGatling plant => GetComponent<UltimateSniperGatling>();
        public bool IsImmune => IsImmuneDie || IsPF;
        public bool CanSuper {
            get
            {
                if(plant.attributeCount >= 6 || Random.Range(0,100) < 2)
                {
                    plant.attributeCount = 0;
                    return true;
                }
                return false;
            }
        }
        public virtual float ChompRange => 2f;

        public bool CanBeCrashed => false;

        public bool CanDie
        {
            get
            {
                if(IsAllowImmuneDie) ImmuneDieTimer = 5f;
                return true;
            }
        }

        public bool CanBeFrozen => false;

        public bool IsImmuneDie => ImmuneDieTimer > 0f;
        public bool IsImmuneCD => ImmuneDieCD > 0f;
        public bool IsAllowImmuneDie => !IsImmuneCD && !IsImmuneDie;
        public bool IsPF = false;

        public float ImmuneDieCD = 0f;
        public float ImmuneDieTimer = 0f;


        public Zombie target_shoot;

        public void Awake()
        {
            plant.shoot = transform.FindChild("head/gun_lower/Shoot");
            plant.shoot2 = transform.FindChild("leftWeapon/paokou3_mid");
            plant.shoot3 = transform.FindChild("rightWeapon/paokou3_mid2");
        }

        public void Start()
        {
            if (plant.plantTag.IsNotNull())
                plant.plantTag = new Plant.PlantTag();

            var tag = plant.plantTag;
            tag.nutPlant = true;
            tag.tallNutPlant = true;
            plant.plantTag = tag;
        }

        public void FixedUpdate()
        {
            if(plant == null || plant.IsDestroyed()) return;
            ImmuneDieUpdate();
            ChomperSearchZombie();
            if (IsPF)
            {
                plant.thePlantHealth = plant.thePlantMaxHealth;
                plant.UpdateText();
            }

            if(plant.Ladder != null)
            {
                plant.Ladder.Die();
            }
        }

        public void ImmuneDieUpdate()
        {
            if(IsAllowImmuneDie) return;
            if (IsImmuneDie)
            {
                plant.thePlantHealth = Math.Clamp(plant.thePlantHealth,1,int.MaxValue);
                ImmuneDieTimer -= Time.deltaTime;
            }
            if(!IsImmuneCD && ImmuneDieTimer < 0)
            {
                ImmuneDieCD = 10f;
            }
            if (IsImmuneCD)
            {
                ImmuneDieCD -= Time.deltaTime;
            }
            plant.UpdateText();
        }

        public string GetTextString()
        {
            StringBuilder sb = new();
            if(plant.attributeCount >= 6)
            {
                sb.AppendLine("就绪");
            }
            else
            {
                sb.Append(plant.attributeCount);
                sb.Append("/");
                sb.AppendLine(6.ToString());
            }
            if (IsImmuneDie)
            {
                sb.Append("不死：");
                sb.AppendLine(((int)ImmuneDieTimer).ToString());
            }
            else if (IsImmuneCD)
            {
                sb.Append("冷却：");
                sb.AppendLine(((int)ImmuneDieCD).ToString());
            }
            else
            {
                sb.AppendLine("不死");
            }
            return sb.ToString();
        }
        public void ChomperSearchZombie()
        {
            if (plant.axis != null)
            {
                float minDistance = float.MaxValue;
                foreach (var component in Physics2D.OverlapCircleAll(plant.shoot.position,ChompRange,plant.zombieLayer) )
                {
                    if (component.TryGetComponent<Zombie>(out var zombie))
                    {
                        if (
                            zombie.theStatus == ZombieStatus.Legion_fall ||
                            zombie.theStatus == ZombieStatus.Bungi_awake ||
                            zombie.theStatus == ZombieStatus.Dying ||
                            zombie.theStatus == ZombieStatus.Snokle_inWater ||
                            zombie.theZombieRow != plant.thePlantRow
                        )
                        {
                            continue;
                        }
                        if (zombie.Team != plant.Team && zombie.Alive)
                        {
                            var distance = MathHelper.DistanceSq(zombie.axis.position,plant.axis.position);
                            if (distance < minDistance)
                            {
                                plant.targetZombie = zombie;
                                minDistance = distance;
                            }
                        }
                    }
                }
                if (minDistance != float.MaxValue)
                {
                    plant.anim.SetTrigger("bite");
                    plant.theStatus = PlantStatus.Chomper_bite;
                }
            }
        }
        public void BiteEvent()
        {
            if(plant.targetZombie != null)
            {
                Bite(plant.targetZombie);
                plant.targetZombie = null;
            }
            plant.theStatus = PlantStatus.Default;
		    GameAPP.PlaySound(SoundType.BigChomp, 0.5f, 1f);
        }
        public virtual void Bite(Zombie zombie)
        {
            if (!TypeMgr.IsBossZombie(zombie.theZombieType))
            {
                zombie.Die(2);
            }
            else
            {
                zombie.TakeDamage(1000000, plant.ToIDamageMaker(), DamageType.MaxDamage, plant.thePlantType, false);
            }
            plant.Recover(plant.attackDamage, DamageType.Normal, true, false);
        }

        public void StartPF()
        {
            IsPF = true;
        }

        public void SuperEnd()
        {
            IsPF = false;
        }
        public void AnimShoot_Custom()
        {
            Zombie nearestZombie = Lawnf.GetNearestZombie(plant.board, plant.shoot.position, new Func<Zombie, bool>(plant.CheckZombie));
            if (nearestZombie == null)
            {
                return;
            }
            else
            {
                target_shoot = nearestZombie;
                if (nearestZombie == null || nearestZombie.col == null)
                {
                    return;
                }
                else
                {
                    PlantMgr.CreateLine
                    (
                        plant.board.transform,
                        plant.shoot.position,
                        nearestZombie.col.bounds.center,
                        Color.red,Color.red,
                        (plant.thePlantRow <= nearestZombie.theZombieRow) ? nearestZombie.theZombieRow : plant.thePlantRow,
                        plant.board.CreateCancellationToken()
                    );
                    int num2 = plant.attributeCount + 1;
                    int num3 = 6 - plant.shootingLevel;
                    plant.attributeCount = num2;
                    if (num2 >= num3)
                    {
                        plant.attributeCount = 0;
                        plant.superShoot = true;
                        plant.Recover(plant.thePlantMaxHealth, DamageType.NormalAll, false, false);
                        if (!TypeMgr.IsBossZombie(nearestZombie.theZombieType) || Random.Range(0, 8) >= 1)
                        {
                            nearestZombie.Die(2);
                        }
                        else
                        {
                            nearestZombie.TakeDamage(1000000, plant.ToIDamageMaker(), DamageType.MaxDamage, plant.thePlantType, false);
                        }
                        StartPF();
                    }
                    else
                    {
                        int num4 = (int)(1800f + 0.3f * plant.attributeCount * 0.01f * nearestZombie.theMaxHealth);
                        plant.board.boardAction.CreateCherryExplode(nearestZombie.col.bounds.center, nearestZombie.theZombieRow, CherryBombType.Normal, num4, PlantType.Nothing, null, true);
                        nearestZombie.TakeDamage(plant.attackDamage * 4, plant.ToIDamageMaker(), DamageType.Shieldless, plant.thePlantType, false);
                        plant.superShoot = false;
                    }
                    GameAPP.PlaySound(SoundType.CherryBomb, 0.2f, 1f);
                    plant.anim.SetTrigger("shoot2");
                }
            }
        }
        public Bullet AnimShoot2_Custom()
        {
            if (!IsPF)
            {
                int dmg = plant.attackDamage;
                var bullet = PlantMgr.SetBullet(
                    plant, plant.shoot2.position,
                    GetBulletType(), BulletMoveWay.Track,
                    (int)((dmg + ((dmg >> 31) & 3U)) >> 2)
                );
                bullet.targetZombie = target_shoot;
                var bullet2 = PlantMgr.SetBullet(
                    plant, plant.shoot3.position,
                    GetBulletType(), BulletMoveWay.Track,
                    (int)((dmg + ((dmg >> 31) & 3U)) >> 2)
                );
                bullet2.targetZombie = target_shoot;
                return bullet;
            }
            else
            {
                SuperShoot_Custom();
                return null;
            }
        }
        public BulletType GetBulletType() => Bullet_superCherry_chomper;
        public async void SuperShoot_Custom()
        {
            try
            {
                List<Transform> shoots = new() { plant.shoot2, plant.shoot3 };
                for (int i = 0; i < 8; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        var loc = shoots.GetRandomItem().position;
                        int dmg = plant.attackDamage;
                        PlantMgr.SetBullet(plant, loc, GetBulletType(), BulletMoveWay.SuperGatling, (int)((dmg + ((dmg >> 31) & 3U)) >> 2), Vector2.zero, Random.Range(-15f, 15f)).normalSpeed = Random.Range(12f, 14f);
                    }
                    await DelayTask.DelayScaled(0.05f,()=>plant.attributeSpeed,plant.CreateCancellationToken());
                }
                for (int i = 0; i < 8; i++)
                {
                    var nut = CreatePlant.Instance.SetPlant(plant.thePlantColumn, plant.thePlantRow, PlantType.BigWallNut,isFreeSet:true);
                    if (nut != null)
                    {
                        var renderer = nut.GetComponentInChildren<SpriteRenderer>();
                        if (renderer != null)
                        {
                            renderer.sprite = WallnutSprite;
                        }
                        if (nut is BigWallNut)
                        {
                            var a = (Zombie z) => 
                            {
                                z.KnockBack(1,Zombie.KnockBackReason.Normal);
                                z.board.boardAction.CreateCherryExplode(z.axis.position,z.theZombieRow);
                            };
                            (nut as BigWallNut).onCrash = a;
                        }
                    }
                    await DelayTask.DelayScaled(0.05f,()=>plant.attributeSpeed,plant.CreateCancellationToken());
                }
            }
            catch(Exception e)
            {
                ModLogger.LogError(e);
            }
            SuperEnd();
        }

        public int GetDamage(int damage, IDamageMaker damageFrom, DamageType theDamageType)
        {
            if(theDamageType == DamageType.CherryExplode)
            {
                plant.Recover((plant.thePlantMaxHealth - plant.thePlantHealth) * (Lawnf.TravelUltimate(0) ? 3 : 1) * Mathf.Min(4f, 0.02f + plant.board.zombieArray.Count * 0.01f), DamageType.Normal, true, false);
                return 0;
            }
            if (IsImmuneDie)
            {
                return 0;
            }
            else if (plant.thePlantHealth - Math.Clamp(damage, int.MinValue, plant.thePlantMaxHealth / 8) <= 0)
            {
                ImmuneDieTimer = 5f;
                return 0;
            }
            return Math.Clamp(damage, int.MinValue, plant.thePlantMaxHealth / 8);
        }
    }
    [HarmonyPatch(typeof(UltimateSniperGatling))]
    public static class UltimateSniperGatling_Patch
    {
        [HarmonyPatch(nameof(UltimateSniperGatling.SearchZombie))]
        [HarmonyPostfix]
        public static void SearchZombie_Prefix(UltimateSniperGatling __instance, ref GameObject __result)
        {
            if(__instance == null || !__instance.TryGetComponent<UltimateCherrySniperGatling>(out _)) return;
            Func<Zombie,bool> check = __instance.CheckZombie;
            var g = Lawnf.GetNearestZombie(__instance.board, __instance.shoot.position, check);
            if(__result == null && g != null)
            {
                __result = g.gameObject;
            }
        }
        [HarmonyPatch(nameof(UltimateSniperGatling.CheckZombie))]
        [HarmonyPostfix]
        public static void CheckZombie_Prefix(UltimateSniperGatling __instance, Zombie zombie, ref bool __result)
        {
            if(__instance == null || !__instance.TryGetComponent<UltimateCherrySniperGatling>(out _)) return;
            if (zombie != null && zombie.axis != null && zombie.col != null && zombie.Alive)
            {
                if (Lawnf.InLandStatus(zombie.theStatus) || zombie.theStatus == ZombieStatus.Flying)
                {
                    __result = zombie.Team != __instance.Team;
                }
            }
        }
    }
    [HarmonyPatch(typeof(TypeMgr))]
    public class TypeMgr_Patch
    {
        [HarmonyPatch(nameof(TypeMgr.IsTallNut))]
        [HarmonyPostfix]
        public static void IsTallNut_Postfix(ref PlantType theSeedType, ref bool __result)
        {
            if (theSeedType == PlantId_UltimateCherrySniperGatling)
            {
                __result = true;
            }
        }
        [HarmonyPatch(nameof(TypeMgr.IsNut))]
        [HarmonyPostfix]
        public static void IsNut_Postfix(ref PlantType theSeedType, ref bool __result)
        {
            if (theSeedType == PlantId_UltimateCherrySniperGatling)
            {
                __result = true;
            }
        }
        [HarmonyPatch(nameof(TypeMgr.UncrashablePlant))]
        [HarmonyPostfix]
        public static void UncrashablePlant_Postfix(Plant plant, ref bool __result)
        {
            if (plant != null && plant.thePlantType == PlantId_UltimateCherrySniperGatling)
            {
                __result = true;
            }
        }
    }
    [HarmonyPatch(typeof(BoardAction))]
    public class BoardAction_Patch
    {
        [HarmonyPatch(nameof(BoardAction.CreateCherryExplode))]
        [HarmonyPostfix]
        public static void CreateCherryExplode_Postfix(BoardAction __instance, ref int theRow)
        {
            var plantsByRow = Lawnf.GetPlantsByRow(__instance.board, theRow);
            foreach (Plant plant in plantsByRow)
            {
                if (plant != null && plant.thePlantType == PlantId_UltimateCherrySniperGatling)
                {
                    plant.Recover((plant.thePlantMaxHealth - plant.thePlantHealth) * (Lawnf.TravelUltimate(0) ? 3 : 1) * Mathf.Min(4f, 0.02f + plant.board.zombieArray.Count * 0.01f), DamageType.Normal, true, false);
                }
            }
        }
    }
    [HarmonyPatch(typeof(BombCherry))]
    public class BombCherryPatch
    {
        [HarmonyPatch(nameof(BombCherry.Explode), [typeof(float)])]
        [HarmonyPostfix]
        public static void Explode_Postfix(BombCherry __instance, ref float range)
        {
            Collider2D[] array = Physics2D.OverlapCircleAll(__instance.bombPosition, range);
            foreach (Collider2D collider2D in array)
            {
                if (collider2D.enabled && collider2D.TryGetComponent<Plant>(out var plant) && collider2D.contactCaptureLayers != 0 && Mathf.Abs(plant.thePlantRow - __instance.bombRow) <= __instance.maxRow && plant.thePlantType == PlantId_UltimateCherrySniperGatling)
                {
                    plant.Recover((plant.thePlantMaxHealth - plant.thePlantHealth) * (Lawnf.TravelUltimate(0) ? 3 : 1) * Mathf.Min(4f, 0.02f + plant.board.zombieArray.Count * 0.01f), DamageType.Normal, true, false);
                }
            }
        }

        [HarmonyPatch(nameof(BombCherry.PlantTakeDamage))]
        [HarmonyPostfix]
        public static void PlantTakeDamage_Postfix(BombCherry __instance, ref Plant plant)
        {
            if (plant.thePlantType == PlantId_UltimateCherrySniperGatling)
            {
                plant.Recover((plant.thePlantMaxHealth - plant.thePlantHealth) * (Lawnf.TravelUltimate(0) ? 3 : 1) * Mathf.Min(4f, 0.02f + plant.board.zombieArray.Count * 0.01f), DamageType.Normal, true, false);
            }
        }
    }
}