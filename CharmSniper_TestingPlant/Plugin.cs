using CustomPlantClass.CustomizeLib;
using CustomPlantClass.Runtime.Core;
using CustomPlantClass.Unmanaged;
using System;
using System.Reflection;
using UnityEngine;
using HarmonyLib;
using Il2CppInterop.Runtime.Injection;
using System.Runtime.CompilerServices;
[assembly:CustomMod("CharmSniperTest", ModOptions.HarmonyPatchAll)]
namespace CustomPlantClass.Main.Tests
{
    [DirectSubclassedPlant]
    public class CharmSniper : SniperPea
    {
        private static readonly Lazy<AssetBundle> bundle = new(() => AssetMgr.LoadBundleFromResource(
                Assembly.GetExecutingAssembly(),
                "charmsnipertest"
            ));
        [OnGameInit(GameInitType.BeforeGameAwake)]
        public static void OnInit()
        {
            Il2CppSubclassRegistration.RegisterSubclass<CharmSniper, SniperPea>();
        }
        [CustomData]
        public static BaseCustomPlantData data = new BaseCustomPlantData
        (
            DataMgr.AllocateID(), // Automatically assigns a unique ID

            bundle.Value.GetAsset<GameObject>("CharmSniperPrefab"),   // Main plant prefab
            bundle.Value.GetAsset<GameObject>("CharmSniperPreview"), // Card preview prefab
            new()
            {
                
            }
        )
        {

            Fusions = new(), // Optional fusion recipes

            AttackInterval = 1.5f,   // Time between attacks (shooters only)
            ProduceInterval = 0f,  // Time between sun/production cycles
            AttackDamage = 300,      // Damage per attack
            MaxHealth = 300,       // Plant HP
            Cd = 0f,               // Card cooldown
            Sun = 725,               // Sun cost : 600(Sniper pea) + 125(Hypno Shroom)

            DefaultBullet = BulletType.Bullet_pea, // Shooter bullet type

            CanPF = false,     // Enable PF ability if the plant has one
            CanStarUp = false, // Enable Star-Up ability if the plant has one

            CardColor = CardLevel.Red, // Determines card rarity and UI color
            /*
                White  = Normal plants
                Green  = Fusion plants
                Blue   = Super plants
                Purple = Weak ultimate plants
                Gold   = Strong ultimate plants
                Red    = Special/Treasure mode plants
            */

            IsRainbowCard = true,  // Appears in the Rainbow Card menu
            IsUltimatePlant = true, // Travel-locked ultimate plant
            CardRepeatAmt = 1,       // How many copies appear in Rainbow Card menu

            Name = "魅惑狙击豌豆 - 测试",           // Plant name (shown in UI)
            AlmanacEntry = "测试"// Almanac description (CN + EN recommended)
        };
        public override void OnAfterInitText()
        {
            var a = () => "测试";
            healthSlider.RegisterText(Color.red,a,new(new Vector2(100,100)));
        }
        public Bullet AnimShoot_Custom() => Shoot1();
        public virtual Zombie AttackEffect(Zombie zombie)
        {
            zombie.SetMindControl();
            return zombie;
        }
        public override void AttackZombie(Zombie zombie, int damage, DamageType theDamageType = DamageType.Shieldless)
        {
            zombie.SetMindControl();
            if(!zombie.isMindControlled) SniperPea_Patch.AttackZombie(this, zombie, damage, theDamageType);
        }
        public CharmSniper() : base(ClassInjector.DerivedConstructorPointer<CharmSniper>())
        {
            ClassInjector.DerivedConstructorBody(this);
        }
        public CharmSniper(IntPtr ptr) : base(ptr) { }
    }
    [HarmonyPatch(typeof(SniperPea))]
    public static class SniperPea_Patch
    {
        [HarmonyReversePatch(HarmonyReversePatchType.Original)]
        [MethodImpl(MethodImplOptions.NoInlining)]
        [HarmonyPatch(nameof(SniperPea.AttackZombie))]
        public static void AttackZombie(SniperPea __instance, Zombie zombie, int damage, DamageType theDamageType = DamageType.Shieldless)
        {
            throw new NotImplementedException("If this runs, the patch didn't apply");
        }
    }
}
