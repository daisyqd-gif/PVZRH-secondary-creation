using System.Text;
using CustomPlantClass.Runtime.Tasks;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace MoreCherryChomper
{
    public class CherryChomperBullet : BaseCustomBullet
    {
        public override bool HitZombie(Zombie zombie)
        {
            Transform transform = base.transform;
            ParticleManager.Instance.SetParticle(BigCherry_particle, transform.position, zombie.theZombieRow);
            GameAPP.PlaySound(SoundType.BigChomp, 0.5f, 1f);
            if (TypeMgr.IsBossZombie(zombie.theZombieType) || Random.Range(0, 8) >= 1)
            {
                zombie.TakeDamage(_bullet._damage,_bullet.ToIDamageMaker(),DamageType.Normal,_bullet.fromType);
            }
            else
            {
                zombie.Die(2);
            }
            _bullet.Die();
            return false;
        }
    }
}