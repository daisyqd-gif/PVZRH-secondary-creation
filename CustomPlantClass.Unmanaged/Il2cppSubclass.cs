using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using CustomPlantClass.Runtime.Core;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppInterop.Runtime.Runtime.VersionSpecific.Class;

namespace CustomPlantClass.Unmanaged
{
    /// <summary>
    /// Registers managed C# types as subclasses of native IL2CPP game types.
    /// </summary>
    /// <remarks>
    /// Newer Il2CppInterop releases initialize native base constructors automatically.
    /// Older releases require a Harmony callback that invokes the native constructor directly.
    /// </remarks>
    public static class Il2CppSubclassRegistration
    {
        /// <summary>
        /// Registers a derived managed type with IL2CPP, selecting modern or legacy
        /// constructor behavior based on the installed Il2CppInterop API.
        /// </summary>
        /// <typeparam name="TDerived">The managed derived type to register.</typeparam>
        /// <typeparam name="TBase">The native IL2CPP base type represented by an Il2CppObjectBase subclass.</typeparam>
        /// <param name="harmonyInstance">Harmony instance used to install legacy constructor compatibility patches.</param>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void RegisterSubclass<TDerived, TBase>(Harmony harmonyInstance = null)
            where TDerived : TBase
            where TBase : Il2CppObjectBase
        {
            if (harmonyInstance == null)
            {
                harmonyInstance = Plugin.harmony;
            }
            // RegisterTypeOptions gained native base-constructor support in newer releases.
            if (typeof(RegisterTypeOptions).GetProperty("CallNativeBaseConstructor") != null)
            {
                ClassInjector.RegisterTypeInIl2Cpp<TDerived>();
            }
            else
            {
                IntPtr baseNativeClassPointer = Il2CppClassPointerStore<TBase>.NativeClassPtr;
                IntPtr constructorPointer =
                    IL2CPP.il2cpp_class_get_method_from_name(baseNativeClassPointer, ".ctor", 0);

                // Confirm that this constructor belongs to TBase itself.
                if (constructorPointer != IntPtr.Zero &&
                    IL2CPP.il2cpp_method_get_class(constructorPointer) == baseNativeClassPointer)
                {
                    // Older Il2CppInterop needs Harmony to invoke the native constructor.
                    // Apply the compatibility patches once and map each derived type to
                    // the constructor for its native base type.
                    if (LegacyBaseConstructorPointers.IsEmpty)
                    {
                        HarmonyMethod initializeNativeBaseMethod = new HarmonyMethod(
                            typeof(Il2CppSubclassRegistration),
                            nameof(InitializeLegacyNativeBaseConstructor),
                            null);
                        HarmonyMethod initializeNativeBaseMethod_ = new HarmonyMethod(
                            typeof(Il2CppSubclassRegistration),
                            nameof(InitializeLegacyNativeBaseConstructor_),
                            null);

                        harmonyInstance.Patch(
                            AccessTools.Method(typeof(ClassInjector), nameof(ClassInjector.ProcessNewObject), null, null),
                            null,
                            initializeNativeBaseMethod_,
                            null,
                            null,
                            null);

                        harmonyInstance.Patch(
                            AccessTools.Method(typeof(ClassInjector), nameof(ClassInjector.DerivedConstructorBody), null, null),
                            null,
                            initializeNativeBaseMethod,
                            null,
                            null,
                            null);
                    }

                    LegacyBaseConstructorPointers[typeof(TDerived)] = constructorPointer;
                }

                RegisterSubclassAndPropagateReferences<TDerived, TBase>();
            }
        }

        /// <summary>
        /// Registers the subclass and propagates GC-reference metadata from the native base class.
        /// </summary>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public unsafe static void RegisterSubclassAndPropagateReferences<TDerived, TBase>()
            where TDerived : TBase
            where TBase : Il2CppObjectBase
        {
            ClassInjector.RegisterTypeInIl2Cpp<TDerived>();

            INativeClassStruct derivedNativeClass = UnityVersionHandler.Wrap(
                (Il2CppClass*)(void*)Il2CppClassPointerStore<TDerived>.NativeClassPtr);
            INativeClassStruct baseNativeClass = UnityVersionHandler.Wrap(
                (Il2CppClass*)(void*)Il2CppClassPointerStore<TBase>.NativeClassPtr);

            PropertyInfo hasReferencesProperty =
                derivedNativeClass.GetType().GetProperty("HasReferences");

            if (hasReferencesProperty == null)
            {
                throw new MissingMemberException(
                    derivedNativeClass.GetType().FullName,
                    "HasReferences");
            }

            // The derived native class must participate in IL2CPP GC tracking when
            // the base class contains or exposes managed references.
            if ((bool)hasReferencesProperty.GetValue(baseNativeClass) &&
                !(bool)hasReferencesProperty.GetValue(derivedNativeClass))
            {
                hasReferencesProperty.SetValue(derivedNativeClass, true);
            }
        }

        /// <summary>
        /// Harmony callback for legacy Il2CppInterop constructor compatibility.
        /// Invokes the native parameterless constructor associated with the managed derived type.
        /// </summary>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static unsafe void InitializeLegacyNativeBaseConstructor_(Il2CppObjectBase obj) => InitializeLegacyNativeBaseConstructor(obj);

        /// <summary>
        /// Harmony callback for legacy Il2CppInterop constructor compatibility.
        /// Invokes the native parameterless constructor associated with the managed derived type.
        /// </summary>
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static unsafe void InitializeLegacyNativeBaseConstructor(Il2CppObjectBase objectBase)
        {
            if (LegacyBaseConstructorPointers.TryGetValue(
                    objectBase.GetType(),
                    out IntPtr constructorPointer))
            {
                IntPtr exceptionPointer = IntPtr.Zero;
                IL2CPP.il2cpp_runtime_invoke(
                    constructorPointer,
                    objectBase.Pointer,
                    null,
                    ref exceptionPointer);
                Il2CppInterop.Runtime.Il2CppException.RaiseExceptionIfNecessary(exceptionPointer);
            }
        }

        // Each managed derived type may have a constructor on a different native base type.
        private static readonly ConcurrentDictionary<Type, IntPtr> LegacyBaseConstructorPointers =
            new ConcurrentDictionary<Type, IntPtr>();
    }
}