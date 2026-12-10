using System.Linq;
using UnityEngine;
using CustomPlantClass;
using CustomPlantClass.Runtime.Core;

namespace SniperBlover.BepInEx
{
	public class SniperBlover : MonoBehaviour, IPlantDieHandler
	{
		public SniperPea plant => GetComponent<SniperPea>();
		public void Awake()
		{
			plant.ac = plant.transform.GetChild(0).gameObject;
		}

		public void Start()
		{
			if (plant != null)
			{
                Destroy(this);
				return;
			}
		}

		public Bullet AnimShoot_Custom()
		{
			return plant.AnimShoot();
		}

		public void FixedUpdate()
		{
			if (GameAPP.theGameStatus != GameStatus.InGame) return;
			SniperPea plant = this.plant;
			if (prevCD == -114514f)
			{
				prevCD = plant.thePlantAttackInterval;
				return;
			}
			Plant otherplant = Lawnf.Get1x1Plants(plant.thePlantColumn, plant.thePlantRow).FirstOrDefault(plant => plant!=null);
			if (otherplant != null)
			{
				plant.thePlantAttackInterval = otherplant.thePlantAttackInterval;
				return;
			}
			plant.thePlantAttackInterval = prevCD;
		}

		void IPlantDieHandler.OnDie(Plant.DieReason reason)
		{
			if (reason == Plant.DieReason.ByShovel)
			{
				DroppedCard droppedCard = Lawnf.SetDroppedCard(transform.position, PlantType.SniperPea, 0);
				return;
			}
		}

		internal float prevCD = -114514f;
	}
}
