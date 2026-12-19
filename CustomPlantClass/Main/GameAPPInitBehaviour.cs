#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

using System.Linq;
using CustomPlantClass.Networking;
using CustomPlantClass.Runtime.Core;
using Il2CppInterop.Runtime.InteropTypes;
using Mono.Cecil;

namespace CustomPlantClass.Main
{
    public class GameAPPInitBehaviour : MonoBehaviour
    {
        internal static HashSet<Action> onstartpre = new();
        internal static HashSet<Action> onresources = new();
        internal static readonly HashSet<string> bannedNames = new()
        {
            "0Harmony", "AsmResolver", "BepInEx.Core", "BepInEx.Unity", "Cpp2IL", "IL2CppInterop", "Mono.Cecil", "MonoMod",
            "Il2CppSystem", "Il2Cppmscorlib", "Unity.", "Assembly-CSharp", "UnityEngine", "__Generated"
        };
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
                AttributeMgr.RegisterCustomDirectlySubclassedPlant(type);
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
        internal static void ScanForPlantSkins(Type type)
        {
            try
            {
                AttributeMgr.RegisterCustomPlantSkin(type);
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
                        ModLogger.LogWarn(
                            $"GameAPP init scan could not load a type from '{assembly.FullName}'. Continuing with available types.",
                            loaderException);
                    }
                }

                return e.Types.OfType<Type>();
            }
        }
        internal static void ScanAndRegisterAttributes()
        {
            var pluginsDirectory = Paths.PluginPath;
            if (Directory.Exists(pluginsDirectory))
            {
                foreach (var file in Directory.EnumerateFiles(pluginsDirectory, "*.dll", SearchOption.AllDirectories))
                    TryLoadDll(file);
                #if LOAD_EXE
                foreach (var file in Directory.EnumerateFiles(pluginsDirectory, "*.exe", SearchOption.AllDirectories))
                    TryLoadDll(file);
                #endif
            }
            else
            {
                ModLogger.LogWarn($"Custom mod discovery skipped because the plugin directory '{pluginsDirectory}' does not exist. Please check your BepInEx install as this should never happen.");
            }

            foreach( var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    var name = asm.FullName;
                    if (name != null && bannedNames.Any(name.Contains))
                    {
                        continue;
                    }

                    var version = asm.GetCustomAttribute<AssemblyVersionAttribute>();
                    if(version != null && version.Version == "0.0.0.0" )
                    {
                        continue;
                    }
                    var hash = asm.GetCustomAttribute<AssemblyAlgorithmIdAttribute>();
                    if(hash != null && hash.AlgorithmId == 0u )
                    {
                        continue;
                    }
                    var mod = asm.GetCustomAttribute<CustomModAttribute>();
                    if( mod == null )
                    {
                        continue;
                    }
                    if (mod.Options.HasFlag(ModOptions.HarmonyPatchAll))
                    {
                        Harmony.CreateAndPatchAll(asm);
                    }
                    foreach( var type in GetLoadableTypes(asm) )
                    {
                        if(mod.Options.HasFlag(ModOptions.RegisterAllToIl2cpp) && type != null && typeof(Il2CppObjectBase).IsAssignableFrom(type) && !ClassInjector.IsTypeRegisteredInIl2Cpp(type))
                        {
                            ClassInjector.RegisterTypeInIl2Cpp(type);
                        }
                        else
                        {
                            ScanForIl2cpp(type);
                        }
                        ScanForPlants(type);
                        ScanForPlantSkins(type);
                        ScanForBullets(type);
                        ScanForZombies(type);
                        ScanForGameInit(type);
                    }
                }
                catch(TypeLoadException e)
                {
                    ModLogger.LogWarn(
                        $"GameAPP init scan skipped assembly '{asm.FullName}' because its metadata could not be loaded.",
                        e);
                }
                catch(NotSupportedException){}
                catch(ArgumentNullException){}
                catch(Exception e)
                {
                    ModLogger.LogError($"GameAPP init scan failed for assembly '{asm.FullName}': {e}");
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
        internal static List<Assembly> loadedAssemblies = null;
        internal static void TryLoadDll(string path)
        {
            try
            {
                var asmName = AssemblyName.GetAssemblyName(path);

                if(loadedAssemblies == null)
                {
                    loadedAssemblies = [.. AppDomain.CurrentDomain.GetAssemblies()];
                }

                var existingAssembly = loadedAssemblies.FirstOrDefault(
                    asm => AssemblyName.ReferenceMatchesDefinition(asm.GetName(), asmName));
                if(existingAssembly != null)
                {
                    var existingMod = existingAssembly.GetCustomAttribute<CustomModAttribute>();
                    if (existingMod != null)
                    {
                        ModLogger.LogInfo($"Custom mod '{existingMod.Name}' is already loaded from '{path}'.");
                    }

                    return;
                }


                using var resolver = new DefaultAssemblyResolver();
                resolver.AddSearchDirectory(Path.GetDirectoryName(path));
                resolver.AddSearchDirectory(Paths.PluginPath);
                foreach (var loaded in AppDomain.CurrentDomain.GetAssemblies())
                {
                    if (loaded.IsDynamic) continue;

                    var location = loaded.Location;
                    if (!string.IsNullOrEmpty(location))
                    {
                        resolver.AddSearchDirectory(Path.GetDirectoryName(location));
                    }
                }

                using var assembly = AssemblyDefinition.ReadAssembly(path, new()
                {
                    ReadSymbols = false,
                    ReadingMode = ReadingMode.Deferred,
                    InMemory = true,
                    AssemblyResolver = resolver
                });

                var modAttribute = assembly.CustomAttributes.FirstOrDefault(
                    attr => attr.AttributeType.FullName == typeof(CustomModAttribute).FullName);
                if (modAttribute != null)
                {
                    var loadedAssembly = Assembly.LoadFrom(path);
                    loadedAssemblies.Add(loadedAssembly);

                    var modName = modAttribute.ConstructorArguments.Count > 0
                        ? modAttribute.ConstructorArguments[0].Value?.ToString()
                        : null;
                    ModLogger.LogInfo($"Loaded custom mod '{modName ?? asmName.Name}' from '{path}'.");
                }

            }
            catch (BadImageFormatException) { }
            catch (FileLoadException) { }
            catch (TypeLoadException e)
            {
                ModLogger.LogWarn($"Could not load custom mod assembly '{path}' because a type could not be resolved.", e);
            }
            catch (Exception e)
            {
                ModLogger.LogError($"Failed to inspect custom mod assembly '{path}': {e}");
            }
        }
    }
}