using HarmonyLib;
using System;
using System.Reflection;
using UnityEngine;
using CustomPlantClass.Main;
using CustomPlantClass.CustomizeLib;
using CustomPlantClass.Runtime.Core;
using System.Linq;
[assembly:CustomMod("UltimateCactusSkin",ModOptions.HarmonyPatchAll | ModOptions.RegisterAllToIl2cpp)]
namespace UltimateCactusSkin
{
    [HarmonyPatch(typeof(CreateBullet), nameof(CreateBullet.SetBullet))]
    [CustomPlantSkin(typeof(UltimateCactus))]
    [CustomBullet(typeof(Bullet_ultimateCactus))]
    public class UltiCactus_Skin : MonoBehaviour
    {
        private static readonly Lazy<AssetBundle> bundle = new(() => AssetMgr.LoadBundleFromResource(
                Assembly.GetExecutingAssembly(),
                "skin_933",
                false
            ));
        public static ID bt = DataMgr.AllocateID();
        [CustomData]
        public static BaseCustomBulletData bullet = new BaseCustomBulletData()
        {
            BulletId = bt,
            Prefab = bundle.Value.GetAsset<GameObject>("Bullet_ultimateCactus")
        };
        [CustomData]
        public static BaseCustomPlantSkinData skin = new BaseCustomPlantSkinData(PlantType.UltimateCactus, bundle.Value.GetAsset<GameObject>("Prefab"), bundle.Value.GetAsset<GameObject>("Preview"))
        {
            OnCreate = p =>
                {
                    p.shoot = p.transform.FindChild("Shoot");
                    p.shoot2 = p.transform.FindChild("Shoot2");
                }
        };
        public static void Prefix(float x, float y, ref BulletType theBulletType, out bool __state)
        {
            if (
                SkinMgr.IsPlantSkinEnable(PlantType.UltimateCactus) &&
                theBulletType == BulletType.Bullet_ultimateCactus &&
                Physics2D.OverlapCircleAll(new(x,y),0.5f)
                is not null and var n &&
                n.Any
                (
                    col => col != null &&
                    col.TryGetComponent<Plant>(out var p) &&
                    p.thePlantType == PlantType.UltimateCactus
                )
            )
            {
                theBulletType = bt;
                __state = true;
            }
            __state = false;
        }
        public static void Postfix(Bullet __result, bool __state)
        {
            if (__state)
            {
                __result.theBulletType = BulletType.Bullet_ultimateCactus;
            }
        }
    }
}