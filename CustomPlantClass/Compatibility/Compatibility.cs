namespace CustomPlantClass.Compatibility
{
#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member
    public static class Doom
    {
        /// <summary>
        /// Creates a doom particle, does not do damage
        /// </summary>
        /// <returns></returns>
        public static GameObject SetDoom(Board board, Vector2 position, DoomType doomType)
        {
            GameObject obj = ParticleManager.Instance.Spawn(doomType switch
            {
                //DoomType.Normal => ParticleType.Doom, // just use the default
                DoomType.Solar => ParticleType.Doom_solar,
                DoomType.Yellow => ParticleType.Doom_yellow,
                DoomType.Fire => ParticleType.Doom_fire,
                DoomType.Fire_big => ParticleType.Doom_fire_big,
                DoomType.Nuclear => ParticleType.Doom_nuclear,
                DoomType.Nuclear2 => ParticleType.Doom_nuclear2,
                DoomType.Portal => ParticleType.Doom_portal,
                DoomType.Portal_big => ParticleType.Doom_portal_big,
                DoomType.IceDoom => ParticleType.IceDoom,
                DoomType.IceDoom_big => ParticleType.IceDoom_big,
                DoomType.UltiHypno => ParticleType.Doom_ultiHypno,
                _ => ParticleType.Doom,
            },position,parent:board.transform);
            var particle = obj.GetOrAddComponent<Particle_doom>();
            if(particle != null && particle.sprit == null)
            {
                particle.sprit = particle.transform.FindChild("sprit").gameObject;
            }
            ScreenShake.TriggerShake();
            GameAPP.PlaySound(SoundType.DoomShroom);
            return obj;
        }
        /// <summary>
        /// Creates a doom particle, does not do damage
        /// </summary>
        /// <returns></returns>
        public static GameObject SetDoom(Board board, Vector2 position, DoomType doomType, Action action = null, bool sprit = true)
        {
            GameObject obj = ParticleManager.Instance.Spawn(doomType switch
            {
                //DoomType.Normal => ParticleType.Doom, // just use the default
                DoomType.Solar => ParticleType.Doom_solar,
                DoomType.Yellow => ParticleType.Doom_yellow,
                DoomType.Fire => ParticleType.Doom_fire,
                DoomType.Fire_big => ParticleType.Doom_fire_big,
                DoomType.Nuclear => ParticleType.Doom_nuclear,
                DoomType.Nuclear2 => ParticleType.Doom_nuclear2,
                DoomType.Portal => ParticleType.Doom_portal,
                DoomType.Portal_big => ParticleType.Doom_portal_big,
                DoomType.IceDoom => ParticleType.IceDoom,
                DoomType.IceDoom_big => ParticleType.IceDoom_big,
                DoomType.UltiHypno => ParticleType.Doom_ultiHypno,
                _ => ParticleType.Doom,
            },position,parent:board.transform);
            var particle = obj.GetOrAddComponent<Particle_doom>();
            if(particle != null && particle.sprit == null)
            {
                particle.sprit = particle.transform.FindChild("sprit").gameObject;
            }
            ScreenShake.TriggerShake();
            GameAPP.PlaySound(SoundType.DoomShroom);
            board.boardAction.ConfigureDoomParticle(obj,true,!sprit);
            return obj;
        }
        /// <summary>
        /// Creates a doom particle, does not do damage
        /// </summary>
        /// <returns></returns>
        public static GameObject SetDoom(Board board, Vector2 position, DoomType doomType, bool sprit = true, bool shake = true, bool sound = true)
        {
            GameObject obj = ParticleManager.Instance.Spawn(doomType switch
            {
                DoomType.Solar => ParticleType.Doom_solar,
                DoomType.Yellow => ParticleType.Doom_yellow,
                DoomType.Fire => ParticleType.Doom_fire,
                DoomType.Fire_big => ParticleType.Doom_fire_big,
                DoomType.Nuclear => ParticleType.Doom_nuclear,
                DoomType.Nuclear2 => ParticleType.Doom_nuclear2,
                DoomType.Portal => ParticleType.Doom_portal,
                DoomType.Portal_big => ParticleType.Doom_portal_big,
                DoomType.IceDoom => ParticleType.IceDoom,
                DoomType.IceDoom_big => ParticleType.IceDoom_big,
                DoomType.UltiHypno => ParticleType.Doom_ultiHypno,
                _ => ParticleType.Doom,
            },position,parent:board.transform);
            var particle = obj.GetOrAddComponent<Particle_doom>();
            if(particle != null && particle.sprit == null)
            {
                particle.sprit = particle.transform.FindChild("sprit").gameObject;
            }
            if(shake)
            {
                ScreenShake.TriggerShake();
            }
            if(sound)
            {
                GameAPP.PlaySound(SoundType.DoomShroom);
            }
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
        Normal,
        Solar,
        Yellow,
        Fire,
        Nuclear,
        Nuclear2,
        Fire_big,
        Portal,
        Portal_big,
        IceDoom,
        IceDoom_big,
        UltiHypno
    }
}