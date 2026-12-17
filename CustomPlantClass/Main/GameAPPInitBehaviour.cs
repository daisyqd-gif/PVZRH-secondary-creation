#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

using CustomPlantClass.Networking;
using CustomPlantClass.Runtime.Core;
using Il2CppInterop.Runtime.InteropTypes;

namespace CustomPlantClass.Main
{
    public class GameAPPInitBehaviour : MonoBehaviour
    {
        internal static HashSet<Action> onstartpre = new();
        internal static HashSet<Action> onresources = new();
        internal static void ScanForIl2cpp(Type type)
        {
            try
            {
                if (type.GetCustomAttribute<Il2CppSubclassAttribute>() != null &&
                    typeof(Il2CppObjectBase).IsAssignableFrom(type) &&
                    !ClassInjector.IsTypeRegisteredInIl2Cpp(type))
                {
                    ClassInjector.RegisterTypeInIl2Cpp(type);
                }
            }
            catch(NotSupportedException){}
            catch(ArgumentNullException){}
            catch(TypeLoadException){}
            catch (Exception e)
            {
                ModLogger.LogError(e);
            }
        }
        internal static void ScanForPlants(Type type)
        {
            try
            {
                AttributeMgr.RegisterCustomPlant(type);
            }
            catch(NotSupportedException){}
            catch(ArgumentNullException){}
            catch(TypeLoadException){}
            catch (Exception e)
            {
                ModLogger.LogError(e);
            }
        }
        internal static void ScanForBullets(Type type)
        {
            try
            {
                AttributeMgr.RegisterCustomBullet(type);
            }
            catch(NotSupportedException){}
            catch(ArgumentNullException){}
            catch(TypeLoadException){}
            catch (Exception e)
            {
                ModLogger.LogError(e);
            }
        }
        internal static void ScanForZombies(Type type)
        {
            try
            {
                AttributeMgr.RegisterCustomZombie(type);
            }
            catch(NotSupportedException){}
            catch(ArgumentNullException){}
            catch(TypeLoadException){}
            catch (Exception e)
            {
                ModLogger.LogError(e);
            }
        }
        internal static void ScanForGameInit(Type type)
        {
            try
            {
                foreach (var method in type.GetMethods(BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                {
                    var attr = method.GetCustomAttribute<OnGameInitAttribute>();
                    if (attr is not null)
                    {
                        try
                        {
                            if (!method.IsStatic ||
                                method.IsGenericMethodDefinition ||
                                method.ContainsGenericParameters ||
                                method.ReturnType != typeof(void) ||
                                method.GetParameters().Length != 0)
                            {
                                ModLogger.LogError($"OnGameInit method '{method.DeclaringType?.FullName}.{method.Name}' must be a non-generic static method with no parameters and a void return type.");
                                continue;
                            }

                            switch (attr.type)
                            {
                                case GameInitType.BeforeGameAwake:
                                {
                                    method.Invoke(null, null); break;
                                }
                                case GameInitType.AfterGameAwake:
                                {
                                    DataMgr.AddGameStartAction(() => method.Invoke(null, null)); break;
                                }
                                case GameInitType.BeforeGameStart:
                                {
                                    onstartpre.Add(() => method.Invoke(null, null)); break;
                                }
                                case GameInitType.AfterGameStart:
                                {
                                    DataMgr.AddGameAppInitAction(() => method.Invoke(null, null)); break;
                                }
                                case GameInitType.OnResourcesLoad:
                                {
                                    onresources.Add(() => method.Invoke(null, null)); break;
                                }
                                default:
                                {
                                    ModLogger.LogError($"OnGameInit method '{method.DeclaringType?.FullName}.{method.Name}' has an unsupported initialization phase '{attr.type}'.");
                                    break;
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            ModLogger.LogError(e);
                        }
                    }
                }
            }
            catch(NotSupportedException){}
            catch(ArgumentNullException){}
            catch(TypeLoadException){}
            catch (Exception e)
            {
                ModLogger.LogError(e);
            }
        }
        private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
        {
            try
            {
                return assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException e)
            {
                foreach (var loaderException in e.LoaderExceptions)
                {
                    if (loaderException is not null)
                    {
                        ModLogger.LogError(loaderException);
                    }
                }

                return e.Types.OfType<Type>();
            }
        }
        internal static void ScanAndRegisterAttributes()
        {
            foreach( var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                var version = asm.GetCustomAttribute<AssemblyVersionAttribute>();
                if(version != null && version.Version == "0.0.0.0" )
                {
                    continue;
                }
                var hash = asm.GetCustomAttribute<AssemblyAlgorithmIdAttribute>();
                if(hash != null && hash.AlgorithmId == (uint)AssemblyHashAlgorithm.None )
                {
                    continue;
                }
                try
                {
                    foreach( var type in GetLoadableTypes(asm) )
                    {
                        ScanForIl2cpp(type);
                        ScanForPlants(type);
                        ScanForBullets(type);
                        ScanForZombies(type);
                        ScanForGameInit(type);
                    }
                }
                catch(NotSupportedException){}
                catch(ArgumentNullException){}
                catch(TypeLoadException){}
                catch(Exception e)
                {
                    ModLogger.LogError(e);
                }
            }
        }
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
        internal static void InitZombieWeights()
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
        internal static void GameStart()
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
        internal static void LogData()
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
        public void Awake()
        {
            ScanAndRegisterAttributes();
        }
        internal static void OnGameStartPre()
        {
            foreach (Action a in onstartpre)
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
        internal static void OnResourcesLoad()
        {
            foreach (Action a in onresources)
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
    }
}