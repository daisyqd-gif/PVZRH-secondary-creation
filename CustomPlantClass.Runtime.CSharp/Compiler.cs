using Mono.Cecil;

namespace CustomPlantClass.Runtime.CSharp
{
    public static class Compiler
    {
        private static uint token = 0;
        private static readonly object CompilationLock = new();
        private static CSharpCompilation CompilationTemplate = null;
        public static List<MetadataReference> References { get; private set; } = null;
        public static List<ICompilableScript> CompilableScripts = new();
        #nullable enable
        private static List<string[]> DllPaths =
        [
            ["dotnet"],
            ["BepInEx", "core"],
            ["BepInEx", "interop"],
            ["BepInEx", "plugins"],
        ];
        static bool HasInvalidPublicKey(AssemblyNameDefinition assemblyName)
        {
            var publicKey = assemblyName.PublicKey;
            if (publicKey is null || publicKey.Length == 0) return false;
            if (!assemblyName.HasPublicKey || publicKey.Length < 32) return true;

            const uint RsaSignAlgorithm = 0x00002400;
            const uint Rsa1Magic = 0x31415352;
            var cspKeyLength = BitConverter.ToUInt32(publicKey, 8);
            var bitLength = BitConverter.ToUInt32(publicKey, 24);
            var publicExponent = BitConverter.ToUInt32(publicKey, 28);

            return BitConverter.ToUInt32(publicKey, 0) != RsaSignAlgorithm ||
                   cspKeyLength != (uint)(publicKey.Length - 12) ||
                   publicKey[12] != 0x06 ||
                   publicKey[13] != 0x02 ||
                   publicKey[14] != 0 ||
                   publicKey[15] != 0 ||
                   BitConverter.ToUInt32(publicKey, 16) != RsaSignAlgorithm ||
                   BitConverter.ToUInt32(publicKey, 20) != Rsa1Magic ||
                   bitLength == 0 ||
                   bitLength % 8 != 0 ||
                   bitLength / 8 != (uint)(publicKey.Length - 32) ||
                   publicExponent < 3 ||
                   publicExponent % 2 == 0;
        }

        static bool ShouldSkipAssemblyReference(string file)
        {
            try
            {
                using var asmDef = AssemblyDefinition.ReadAssembly(file);
                var attributes = asmDef.CustomAttributes;
                if (attributes.Any(attr =>
                        attr.AttributeType.Name == "ConfusedBy" ||
                        attr.AttributeType.Name == "ConfusedByAttribute"))
                {
                    return true;
                }

                var name = asmDef.Name.Name;
                if (name == "mscorlib" ||
                    name == "System" ||
                    name == "netstandard" ||
                    name.StartsWith("System.", StringComparison.Ordinal))
                {
                    return false;
                }

                return HasInvalidPublicKey(asmDef.Name);
            }
            catch (BadImageFormatException)
            {
                return true;
            }
        }

        private static bool RemoveInvalidMetadataReference(IEnumerable<Diagnostic> diagnostics)
        {
            foreach (var diagnostic in diagnostics)
            {
                if (diagnostic.Id != "CS0009") continue;

                var message = diagnostic.GetMessage();
                lock (CompilationLock)
                {
                    var invalidReference = References.FirstOrDefault(reference =>
                        !string.IsNullOrEmpty(reference.Display) &&
                        message.Contains(reference.Display, StringComparison.OrdinalIgnoreCase));

                    if (invalidReference is null)
                    {
                        if (CompilationTemplate is null) return true;
                        continue;
                    }

                    References.Remove(invalidReference);
                    CompilationTemplate = null;
                    Plugin.Instance.Logger.LogWarning($"Removing invalid metadata reference: {invalidReference.Display}");
                    return true;
                }
            }

            return false;
        }

        public static Assembly? RunCSharpScript(string content)
        {
            Plugin.Instance.Logger.LogInfo("Compiling script...");
            Console.Write("[");
            var syntaxTree = CSharpSyntaxTree.ParseText(content);
            Console.Write("*");

            lock (CompilationLock)
            {
                if (References == null)
                {
                    References = new List<MetadataReference>
                    {
                        MetadataReference.CreateFromFile(typeof(Console).Assembly.Location)
                    };
                    foreach (var arr in DllPaths)
                    {
                        var path = Path.Combine([Environment.CurrentDirectory, .. arr]);
                        foreach (var file in Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories))
                        {
                            if (!file.EndsWith(".dll", StringComparison.OrdinalIgnoreCase)) continue;
                            try
                            {
                                AssemblyName.GetAssemblyName(file);
                                if (ShouldSkipAssemblyReference(file))
                                {
                                    Plugin.Instance.Logger.LogWarning($"Skipping obfuscated or invalid assembly reference: {file}");
                                    continue;
                                }
                            }
                            catch (BadImageFormatException) { continue; }
                            catch (FileNotFoundException) { continue; }
                            catch (FileLoadException) { continue; }
                            References.Add(MetadataReference.CreateFromFile(file));
                        }
                    }
                    Console.Write("*");
                }
            }

            IEnumerable<Diagnostic> diagnostics;
            bool compilationSucceeded;
            byte[] assemblyBytes = Array.Empty<byte>();
            while (true)
            {
                CSharpCompilation compilation;
                lock (CompilationLock)
                {
                    if (CompilationTemplate == null)
                    {
                        CompilationTemplate = CSharpCompilation.Create(
                            "CustomPlantClassDynamicScriptTemplate",
                            Array.Empty<SyntaxTree>(),
                            References,
                            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, optimizationLevel: OptimizationLevel.Release)
                        );
                    }

                    compilation = CompilationTemplate
                        .WithAssemblyName($"CustomPlantClassDynamicScript{Interlocked.Increment(ref token)}")
                        .AddSyntaxTrees(syntaxTree);
                }

                using var ms = new MemoryStream();
                var result = compilation.Emit(ms);
                if (RemoveInvalidMetadataReference(result.Diagnostics)) continue;

                diagnostics = result.Diagnostics;
                compilationSucceeded = result.Success;
                if (compilationSucceeded) assemblyBytes = ms.ToArray();
                break;
            }

            Console.Write("*");
            Console.Write("*");
            Console.Write("]");

            Plugin.Instance.Logger.LogWarning("Compile warnings:");
            foreach (var diagnostic in diagnostics
                            .Where(d => d.Severity == DiagnosticSeverity.Warning))
            {
                Plugin.Instance.Logger.LogWarning($"  {diagnostic.Id}: {diagnostic.GetMessage()}");
            }
            if (!compilationSucceeded)
            {
                Plugin.Instance.Logger.LogError("Compile errors:");
                foreach (var diagnostic in diagnostics
                             .Where(d => d.Severity == DiagnosticSeverity.Error))
                {
                    Plugin.Instance.Logger.LogError($"  {diagnostic.Id}: {diagnostic.GetMessage()}");
                }
                return null;
            }
            Plugin.Instance.Logger.LogInfo("Compile information:");
            foreach (var diagnostic in diagnostics
                            .Where(d => d.Severity == DiagnosticSeverity.Info))
            {
                Plugin.Instance.Logger.LogInfo($"  {diagnostic.Id}: {diagnostic.GetMessage()}");
            }

            return Assembly.Load(assemblyBytes);
        }

        public static void CallMethod(Assembly assembly)
        {
            try
            {
                Type[] types;
                try
                {
                    types = assembly.GetTypes();
                }
                catch (ReflectionTypeLoadException ex)
                {
                    types = ex.Types.Where(t => t != null).ToArray()!;
                }

                bool found = false;
                foreach (var type in types)
                {
                    if  ( typeof(ICompilableScript).IsAssignableFrom(type) )
                    {
                        var instance = Activator.CreateInstance(type) as ICompilableScript;
                        CompilableScripts.Add(instance);
                        var method = type.GetMethod("Main",BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static);
                        if (method != null)
                        {
                            object? target = method.IsStatic ? null : instance;
                            method.Invoke(target, null);
                            found = true;
                            Plugin.Instance.Logger.LogInfo($"Called Main() method in script: {instance!.Name}");
                            break;
                        }
                    }
                }
                if (!found) Plugin.Instance.Logger.LogWarning($"Could not find method in script! (The signature of method Main should be public void Main() and the class should implement ICompilableScript)");
            }
            catch (Exception ex)
            {
                Plugin.Instance.Logger.LogError($"Failed to call Main() method: {ex.Message}");
            }
        }
        public static List<Assembly> LoadAllScripts()
        {
            CompilableScripts = new();
            var assemblies = new List<Assembly>();

            foreach (var file in EnumerateScripts())
            {
                try
                {
                    string content = File.ReadAllText(file);
                    var asm = RunCSharpScript(content);

                    if (asm != null)
                    {
                        assemblies.Add(asm);
                        Plugin.Instance.Logger.LogInfo($"Loaded script: {Path.GetFileName(file)}");
                    }
                    else
                    {
                        Plugin.Instance.Logger.LogError($"Failed to compile script: {file}");
                    }
                }
                catch (Exception ex)
                {
                    Plugin.Instance.Logger.LogError($"Exception while loading script {file}: {ex}");
                }
            }

            return assemblies;
        }
        public static IEnumerable<string> EnumerateScripts()
        {
            EnsureFolder();
            EnsureProject();
            return Directory.EnumerateFiles(Folder, "*.cs", SearchOption.AllDirectories)
                            .Where(f => !f.Contains("AssemblyInfo") &&
                                        !f.Contains("AssemblyAttributes") &&
                                        !f.Contains(".NET"));
        }
        public static void ExecuteAllScripts(List<Assembly> assemblies)
        {
            foreach (var asm in assemblies)
            {
                CallMethod(asm);
            }
        }
        public static readonly string Folder =
            Path.Combine(Paths.PluginPath, "ModScripts");
        public static void EnsureFolder()
        {
            if (!Directory.Exists(Folder))
                Directory.CreateDirectory(Folder);
        }
        public static void EnsureProject()
        {
            if(!File.Exists(Path.Combine(Paths.PluginPath,"ModScripts","Project.csproj")))
            {
                Plugin.Instance.Logger.LogWarning("Project.csproj not found, creating a new one.");
                var asm = Assembly.GetExecutingAssembly();
                using var stream = asm.GetManifestResourceStream("CustomPlantClass.Runtime.CSharp.Project.txt");
                using var reader = new StreamReader(stream!);
                string project = reader.ReadToEnd();
                File.WriteAllText(Path.Combine(Paths.PluginPath,"ModScripts","Project.csproj"), project);
                Plugin.Instance.Logger.LogInfo("Project.csproj created successfully.");
            }
        }
        public static void ReloadAllScripts()
        {
            foreach( var i in CompilableScripts)
            {
                i.Dispose();
            }
            var assemblies = LoadAllScripts();
            ExecuteAllScripts(assemblies);
        }
    }
    public interface ICompilableScript : IDisposable
    {
        public string Name { get; }
        public void Main();
    }
}
