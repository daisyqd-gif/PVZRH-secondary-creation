using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace CustomPlantClass.Runtime.Core
{
    /// <summary>
    /// General tools for various purposes
    /// </summary>
    public static partial class GeneralTools
    {
        /// <summary>
        /// Gets the types in the specified assemblies that derive from the given base type.
        /// </summary>
        /// <param name="asms">The assemblies to search.</param>
        /// <param name="baseType">The base type to match.</param>
        /// <param name="containBase">Whether to include the base type itself when present.</param>
        /// <returns>The matching types.</returns>
        public static Type[] GetAllDerivedTypes(Assembly[] asms, Type baseType, bool containBase = true)
        {
            Type[] allTypes = GetAllTypes(asms);
            return allTypes.Where((Type t) => IsSubTypeOf(t, baseType, containBase)).ToArray();
        }
        /// <summary>
        /// Gets the types in the specified assemblies that derive from the given type.
        /// </summary>
        /// <typeparam name="T">The base type to match.</typeparam>
        /// <param name="asms">The assemblies to search.</param>
        /// <param name="containBase">Whether to include the base type itself when present.</param>
        /// <returns>The matching types.</returns>
        public static Type[] GetAllDerivedTypes<T>(Assembly[] asms, bool containBase = true)
        {
            Type[] allTypes = GetAllTypes(asms);
            return allTypes.Where((Type t) => IsSubTypeOf(t, typeof(T), containBase)).ToArray();
        }

        /// <summary>
        /// Gets all types from the assemblies loaded in the current application domain.
        /// </summary>
        /// <returns>All types from the loaded assemblies.</returns>
        public static Type[] GetAllTypes()
        {
            return GetAllTypes(AppDomain.CurrentDomain.GetAssemblies());
        }

        /// <summary>
        /// Gets all types from the specified assemblies.
        /// </summary>
        /// <param name="asms">The assemblies to search.</param>
        /// <returns>All types found in the specified assemblies.</returns>
        public static Type[] GetAllTypes(Assembly[] asms)
        {
            List<Type> list = new List<Type>();
            foreach (Assembly asm in asms)
            {
                list.AddRange(GetAllTypes(asm));
            }

            return list.ToArray();
        }

        /// <summary>
        /// Gets all types from the specified assembly.
        /// </summary>
        /// <param name="asm">The assembly to search.</param>
        /// <returns>All types found in the specified assembly.</returns>
        public static Type[] GetAllTypes(Assembly asm)
        {
            try
            {
                return asm.GetTypes();
            }
            catch (ReflectionTypeLoadException ex)
            {
                if (ex.Types != null)
                {
                    return (from t in ex.Types
                            where t != null
                            select (t)).ToArray();
                }

                return Array.Empty<Type>();
            }
        }
    }
}