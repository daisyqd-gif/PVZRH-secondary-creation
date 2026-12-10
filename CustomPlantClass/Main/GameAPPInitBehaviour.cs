#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

using CustomPlantClass.Networking;
using CustomPlantClass.Runtime.Core;

namespace CustomPlantClass.Main
{

    public class GameAPPInitBehaviour : MonoBehaviour
    {
        public static void InitGame()
        {
            TCPManager.SendMessage("GameStart","");
            IPCManager.SendMessage("GameStart");
            foreach (Action a in DataMgr.GameStartActions)
            {
                try
                {
                    a.Invoke();
                }
                catch (Exception e)
                {
                    ModLogger.LogError("Startup exception!\n" + e.ToString());
                }
            }
        }
        public static void InitZombieWeights()
        {
            foreach (KeyValuePair<ZombieType, (int, int)> i in DataMgr.CustomZombieSpawns)
            {
                if (ZombieDataManager.zombieDataDic.ContainsKey(i.Key))
                {
                    ZombieDataManager.zombieDataDic[i.Key].summonLevel = i.Value.Item1;
                    ZombieDataManager.zombieDataDic[i.Key].summonWeight = i.Value.Item2;
                }
            }
        }
        public static void GameStart()
        {
            foreach (Action a in DataMgr.GameAppInitActions)
            {
                try
                {
                    a.Invoke();
                }
                catch (Exception e)
                {
                    ModLogger.LogError("GameAPP init exception!\n" + e.ToString());
                }
            }
        }
        public static void LogData()
        {
            Plugin.Logger.LogInfo("================================");
            Plugin.Logger.LogInfo($"     Registered {DataMgr.CustomPlantCount} custom plants, {DataMgr.CustomSkinCount} custom plant skins, {DataMgr.CustomBigStarCount} custom big stars, and {DataMgr.CustomBulletCount} custom bullets.");
            Plugin.Logger.LogInfo($"     In total, there are now {GameAPP.resourcesManager.allPlants.Count} plants");

            foreach (var msg in DataMgr.StartUpMessages)
                Plugin.Logger.LogInfo("     " + msg);

            foreach (var wrn in DataMgr.StartUpWarnings)
                Plugin.Logger.LogWarning("     " + wrn);

            foreach (var err in DataMgr.StartUpErrors)
                Plugin.Logger.LogError("     " + err);

            Plugin.Logger.LogInfo("================================");
        }
    }
}