namespace CustomPlantClass.Compatibility
{
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public static class Doom
    {
        public static GameObject SetDoom(Board board, Vector2 position, DoomType doomType, Action action = null, bool sprit = true)
        {
            GameObject obj = ParticleManager.Instance.Spawn(doomType switch
            {
                DoomType.Fire => ParticleType.Doom_fire,
                DoomType.Fire_big => ParticleType.Doom_fire_big,
                DoomType.Nuclear => ParticleType.Doom_nuclear,
                DoomType.Nuclear2 => ParticleType.Doom_nuclear2,
                DoomType.Portal_big => ParticleType.Doom_portal_big,
                DoomType.IceDoom => ParticleType.IceDoom,
                DoomType.IceDoom_big => ParticleType.IceDoom_big,
                _ => ParticleType.Doom,
            },position,parent:board.transform);
            board.boardAction.ConfigureDoomParticle(obj,true,!sprit);
            return obj;
        }
    }
    public static class CreateParticle
    {
        public static GameObject SetParticle(ID theParticleType, Vector3 position, int row, bool setLayer = true)
        {
            var p = ParticleManager.Instance.SetParticle(theParticleType,position,setLayer ? row : 11);
            if(p == null || p.gameObject == null) return null;
            else return p.gameObject;
        }
    }
    public enum DoomType
    {
        Fire,
        Nuclear,
        Nuclear2,
        Fire_big,
        Portal_big,
        IceDoom,
        IceDoom_big
    }
}