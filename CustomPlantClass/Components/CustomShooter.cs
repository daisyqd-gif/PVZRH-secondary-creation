namespace CustomPlantClass
{
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public class CustomShooter : BaseCustomPlant
    {
        public virtual float thePlantAttackInterval => _plant.thePlantAttackInterval;
        public float thePlantAttackContDown = 0f;
        public override void Update()
        {
            if (InstanceManager.Board != null && GameAPP.theGameStatus == GameStatus.InGame)
            {
                if (_plant.Active && _plant.board != null && _plant.healthSlider != null)
                {
                    if (!_plant.board.boardTag.isScaredyDream || _plant.thePlantType == PlantType.ScaredyShroom)
                    {
                        PlantShootUpdate();
                    }
                }
            }
            base.Update();
        }
        public virtual void UpdateAttackCountDown() => _plant.UpdateAttackCountDown(1);
        public virtual GameObject SearchZombie() => _plant.SearchZombie();
        public virtual bool Shootable()
        {
            if (SearchZombie() != null)
            {
                return true;
            }
            else if (_plant.SearchBoss() != null)
            {
                return true;
            }
            else if (_plant.SearchGoldMagnet())
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public virtual void PlantShootUpdate()
        {
            UpdateAttackCountDown();
            if (_plant.thePlantAttackCountDown <= 0f)
            {
                _plant.thePlantAttackCountDown = thePlantAttackInterval * Random.Range(0.95f, 1.05f);
                if (Shootable())
                {
                    _plant.anim.SetTriggerString("shoot");
                }
            }
        }
    }
}