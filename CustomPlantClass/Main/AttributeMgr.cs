using CustomPlantClass.Runtime.Core;

namespace CustomPlantClass.Main
{
    /// <summary>
    /// Sets the class up for registration
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class Il2CppSubclassAttribute : Attribute { }
    /// <summary>
    /// Runs method on game init
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
    public sealed class OnGameInitAttribute : Attribute
    {
        /// <summary/>
        public OnGameInitAttribute(GameInitType type)
        {
            this.type=type;
        }
        /// <summary/>
        public OnGameInitAttribute()
        {
            type=GameInitType.AfterGameAwake;
        }
        /// <summary/>
        public GameInitType type { get; }
    }
    /// <summary/>
    public enum GameInitType
    {
        /// <summary/>
        BeforeGameAwake,
        /// <summary/>
        AfterGameAwake,
        /// <summary/>
        BeforeGameStart,
        /// <summary/>
        AfterGameStart,
        /// <summary/>
        OnResourcesLoad,
    }
    /// <summary>Associates a custom plant implementation with its base type and registration data.</summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public class CustomPlantAttribute : Attribute
    {
        /// <summary>Gets the base plant type used by the custom implementation.</summary>
        public Type BaseType { get; }

        /// <summary>Creates metadata for a custom plant whose data is declared on a static member.</summary>
        /// <param name="baseType">The plant base type to extend.</param>
        public CustomPlantAttribute(Type baseType)
        {
            BaseType = baseType;
        }
    }

    /// <summary>Marks a static field or property as registration data for a custom plant, bullet, or zombie.</summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
    public sealed class CustomDataAttribute : Attribute
    {
    }

    /// <summary>Associates a custom bullet implementation with its base type and registration data.</summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class CustomBulletAttribute : Attribute
    {
        /// <summary>Gets the base bullet type used by the custom implementation.</summary>
        public Type BaseType { get; }

        /// <summary>Creates metadata for a custom bullet whose data is declared on a static member.</summary>
        /// <param name="baseType">The bullet base type to extend.</param>
        public CustomBulletAttribute(Type baseType)
        {
            BaseType = baseType;
        }
    }

    /// <summary>Associates a custom zombie implementation with its base type and registration data.</summary>
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
    public sealed class CustomZombieAttribute : Attribute
    {
        /// <summary>Gets the base zombie type used by the custom implementation.</summary>
        public Type BaseType { get; }

        /// <summary>Creates metadata for a custom zombie whose data is declared on a static member.</summary>
        /// <param name="baseType">The zombie base type to extend.</param>
        public CustomZombieAttribute(Type baseType)
        {
            BaseType = baseType;
        }
    }

    /// <summary>Loads custom plant, bullet, and zombie attributes and resolves mod display names.</summary>
    public static class AttributeMgr
    {
        private static readonly MethodInfo RegisterCustomPlantMethod = typeof(DataMgr)
            .GetMethods()
            .Single(m =>
                m.Name == "RegisterCustomPlant" &&
                m.IsGenericMethodDefinition &&
                m.GetGenericArguments().Length == 2 &&
                m.GetParameters().Length == 1 &&
                m.GetParameters()[0].ParameterType == typeof(BaseCustomPlantData));
        private static readonly MethodInfo RegisterCustomBulletMethod = typeof(DataMgr)
            .GetMethods()
            .Single(m =>
                m.Name == "RegisterCustomBullet" &&
                m.IsGenericMethodDefinition &&
                m.GetGenericArguments().Length == 2 &&
                m.GetParameters().Length == 1 &&
                m.GetParameters()[0].ParameterType == typeof(BaseCustomBulletData));
        private static readonly MethodInfo RegisterCustomZombieMethod = typeof(DataMgr)
            .GetMethods()
            .Single(m =>
                m.Name == "RegisterCustomZombie" &&
                m.IsGenericMethodDefinition &&
                m.GetGenericArguments().Length == 2 &&
                m.GetParameters().Length == 1 &&
                m.GetParameters()[0].ParameterType == typeof(BaseCustomZombieData));

        /// <summary>Finds custom implementation attributes in an assembly and registers their data.</summary>
        /// <param name="asm">The assembly to scan for custom implementation attributes.</param>
        public static void LoadAllAttributes(Assembly asm)
        {
            foreach (Type t in asm.GetTypes())
            {
                RegisterCustomPlant(t);
                RegisterCustomBullet(t);
                RegisterCustomZombie(t);
            }
        }

        internal static void RegisterCustomBullet(Type bulletClass)
        {
            var bulletAttr = bulletClass.GetCustomAttribute<CustomBulletAttribute>(inherit: false);
            if (bulletAttr is null) return;

            var data = GetCustomData<BaseCustomBulletData>(bulletClass);
            RegisterCustomBulletMethod
                .MakeGenericMethod(bulletAttr.BaseType, bulletClass)
                .Invoke(null, [data]);
        }

        internal static void RegisterCustomZombie(Type zombieClass)
        {
            var zombieAttr = zombieClass.GetCustomAttribute<CustomZombieAttribute>(inherit: false);
            if (zombieAttr is null) return;

            var data = GetCustomData<BaseCustomZombieData>(zombieClass);
            RegisterCustomZombieMethod
                .MakeGenericMethod(zombieAttr.BaseType, zombieClass)
                .Invoke(null, [data]);
        }

        internal static void RegisterCustomPlant(Type plantClass)
        {
            var plantAttr = plantClass.GetCustomAttribute<CustomPlantAttribute>(inherit: false);
            if (plantAttr is null) return;

            var data = GetCustomData<BaseCustomPlantData>(plantClass);
            RegisterCustomPlantMethod
                .MakeGenericMethod(plantAttr.BaseType, plantClass)
                .Invoke(null, [data]);
        }

        private static TData GetCustomData<TData>(Type customClass) where TData : struct
        {
            MemberInfo member = null;
            int count = 0;

            foreach (var field in customClass.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.DeclaredOnly))
            {
                if (field.GetCustomAttribute<CustomDataAttribute>() != null)
                {
                    member = field;
                    count++;
                }
            }

            foreach (var property in customClass.GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.DeclaredOnly))
            {
                if (property.GetCustomAttribute<CustomDataAttribute>() != null)
                {
                    member = property;
                    count++;
                }
            }

            if (count != 1)
            {
                throw new InvalidOperationException(
                    $"{customClass.FullName} must declare exactly one static member marked with {nameof(CustomDataAttribute)}.");
            }

            object value;
            switch (member)
            {
                case FieldInfo field when field.FieldType == typeof(TData):
                    value = field.GetValue(null);
                    break;
                case PropertyInfo property
                    when property.PropertyType == typeof(TData) &&
                         property.GetIndexParameters().Length == 0 &&
                         property.GetGetMethod(true)?.IsStatic == true:
                    value = property.GetValue(null);
                    break;
                default:
                    throw new InvalidOperationException(
                        $"{nameof(CustomDataAttribute)} must mark a static field or readable static property of type {typeof(TData).Name} on {customClass.FullName}.");
            }

            return value is TData data
                ? data
                : throw new InvalidOperationException(
                    $"The {nameof(CustomDataAttribute)} member on {customClass.FullName} returned no registration data.");
        }

        /// <summary>Resolves a mod's display name from its metadata or assembly information.</summary>
        /// <param name="asm">The assembly whose mod name should be resolved.</param>
        /// <returns>The resolved mod name, or <c>Unknown</c> if no name can be found.</returns>
        public static string GetModName(Assembly asm)
        {
            // 1. CustomModAttribute (assembly-level)
            var modAttr = asm.GetCustomAttribute<CustomModAttribute>();
            if (modAttr != null && !string.IsNullOrWhiteSpace(modAttr.Name))
                return modAttr.Name;

            // 3. MyPluginInfo locator
            foreach (var type in asm.GetTypes())
            {
                // Look for a public static field named PluginName
                var field = type.GetField("PluginName",
                    BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);

                if (field != null && field.FieldType == typeof(string))
                {
                    // Must be const or static readonly
                    string name = field.GetValue(null) as string;
                    if (!string.IsNullOrWhiteSpace(name))
                        return name;
                }
            }


            // 4. BepInPlugin fallback
            var bep = asm.GetCustomAttribute<BepInPlugin>();
            if (bep != null && !string.IsNullOrWhiteSpace(bep.Name))
                return bep.Name;

            if (!asm.FullName.IsNullOrWhiteSpace()) return asm.FullName;

            // 5. Final fallback (no file name, per your request)
            return "Unknown";
        }
    }
}
