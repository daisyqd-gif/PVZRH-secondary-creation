using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace CustomPlantClass.Runtime.Core
{
    /// <summary>
    /// An attribute and the reflection location where it was found.
    /// </summary>
    /// <typeparam name="TAttribute">The attribute type.</typeparam>
    /// <param name="Attribute">The attribute instance.</param>
    /// <param name="Location">The assembly, module, member, or parameter carrying the attribute.</param>
    public readonly record struct LocatedAttribute<TAttribute>(TAttribute Attribute, ICustomAttributeProvider Location)
        where TAttribute : Attribute;

    /// <summary>
    /// General tools for various purposes
    /// </summary>
    public static partial class GeneralTools
    {
        /// <summary>
        /// Gets custom attributes of the specified type from assembly, module, or class level targets.
        /// </summary>
        /// <typeparam name="T">The type of attribute to retrieve.</typeparam>
        /// <param name="asms">The assemblies to inspect.</param>
        /// <param name="targets">The attribute targets to include.</param>
        /// <returns>The matching custom attributes found in the specified assemblies and targets.</returns>
        public static IEnumerable<T> GetAllTopLevelAttributes<T>(Assembly[] asms, AttributeTargets targets = AttributeTargets.All) where T : Attribute
        {
            var result = new List<Type>();
            foreach (var asm in asms)
                result.AddRange(GetAllTypes(asm));
            foreach (var asm in asms)
            {
                if (targets.HasFlag(AttributeTargets.Assembly))
                {
                    foreach (var attr in asm.GetCustomAttributes<T>())
                    {
                        yield return attr;
                    }
                }
                if (targets.HasFlag(AttributeTargets.Module))
                {
                    IEnumerable<Module> modules = [..asm.GetModules()];
                    foreach (var attr in asm.GetCustomAttributes<T>())
                    {
                        yield return attr;
                    }
                }
                Func<Type,bool> selector = t =>
                {
                    if (targets.HasFlag(AttributeTargets.Class) && t.IsClass)
                    {
                        return true;
                    }
                    if (targets.HasFlag(AttributeTargets.Struct) && t.IsValueType)
                    {
                        return true;
                    }
                    if (targets.HasFlag(AttributeTargets.Enum) && t.IsEnum)
                    {
                        return true;
                    }
                    if (targets.HasFlag(AttributeTargets.Interface) && t.IsInterface)
                    {
                        return true;
                    }
                    return false;
                };
                foreach (var type in result.Where(selector))
                {
                    foreach (var attr in type.GetCustomAttributes<T>())
                    {
                        yield return attr;
                    }
                }
            }
        }
        /// <summary>
        /// Gets custom attributes of the specified type from assembly, module, or class level targets.
        /// </summary>
        /// <typeparam name="T">The type of attribute to retrieve.</typeparam>
        /// <param name="targets">The attribute targets to include.</param>
        /// <returns>The matching custom attributes found in the specified assemblies and targets.</returns>
        public static IEnumerable<T> GetAllTopLevelAttributes<T>(AttributeTargets targets = AttributeTargets.All) where T : Attribute
        {
            return GetAllTopLevelAttributes<T>(AppDomain.CurrentDomain.GetAssemblies(),targets);
        }
        /// <summary>
        /// Gets custom attributes of the specified type from the properties, fields, and methods of the specified types.
        /// </summary>
        /// <typeparam name="T">The type of attribute to retrieve.</typeparam>
        /// <param name="types">The types whose members to search.</param>
        /// <param name="targets">The member targets to include.</param>
        /// <returns>The matching custom attributes found on the specified types' members.</returns>
        public static IEnumerable<T> GetAllMethodAttributes<T>(Type[] types, AttributeTargets targets = AttributeTargets.All) where T : Attribute
        {
            foreach (var type in types)
            {
                if (targets.HasFlag(AttributeTargets.Property))
                {
                    foreach (var prop in type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        foreach (var attr in prop.GetCustomAttributes<T>())
                        {
                            yield return attr;
                        }
                    }
                }
                if (targets.HasFlag(AttributeTargets.Field))
                {
                    foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        foreach (var attr in field.GetCustomAttributes<T>())
                        {
                            yield return attr;
                        }
                    }
                }
                if (targets.HasFlag(AttributeTargets.Method))
                {
                    foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        foreach (var attr in method.GetCustomAttributes<T>())
                        {
                            yield return attr;
                        }
                    }
                }
                if (targets.HasFlag(AttributeTargets.Constructor))
                {
                    foreach (var constructor in type.GetConstructors(BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        foreach (var attr in constructor.GetCustomAttributes<T>())
                        {
                            yield return attr;
                        }
                    }
                }
                if (targets.HasFlag(AttributeTargets.Event))
                {
                    foreach (var eventInfo in type.GetEvents(BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        foreach (var attr in eventInfo.GetCustomAttributes<T>())
                        {
                            yield return attr;
                        }
                    }
                }
            }
        }
        /// <summary>
        /// Gets custom attributes of the specified type from the properties, fields, and methods of the specified types.
        /// </summary>
        /// <typeparam name="T">The type of attribute to retrieve.</typeparam>
        /// <param name="asms">The assemblies whose members to search.</param>
        /// <param name="targets">The member targets to include.</param>
        /// <returns>The matching custom attributes found on the specified types' members.</returns>
        public static IEnumerable<T> GetAllMethodAttributes<T>(Assembly[] asms, AttributeTargets targets = AttributeTargets.All) where T : Attribute
        {
            foreach (var asm in asms)
            {
                foreach (var attribute in GetAllMethodAttributes<T>(asm.GetTypes(), targets))
                {
                    yield return attribute;
                }
            }
        }
        /// <summary>
        /// Gets custom attributes of the specified type from the properties, fields, and methods of the specified types.
        /// </summary>
        /// <typeparam name="T">The type of attribute to retrieve.</typeparam>
        /// <param name="targets">The member targets to include.</param>
        /// <returns>The matching custom attributes found on the specified types' members.</returns>
        public static IEnumerable<T> GetAllMethodAttributes<T>(AttributeTargets targets = AttributeTargets.All) where T : Attribute
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                foreach (var attribute in GetAllMethodAttributes<T>(asm.GetTypes(), targets))
                {
                    yield return attribute;
                }
            }
        }

        /// <summary>
        /// Gets custom attributes of the specified type from assembly, module, or class level targets.
        /// </summary>
        /// <param name="attributeType">The type of attribute to retrieve.</param>
        /// <param name="asms">The assemblies to inspect.</param>
        /// <param name="targets">The attribute targets to include.</param>
        /// <returns>The matching custom attributes found in the specified assemblies and targets.</returns>
        public static IEnumerable<Attribute> GetAllTopLevelAttributes(Type attributeType, Assembly[] asms, AttributeTargets targets = AttributeTargets.All)
        {
            ValidateAttributeType(attributeType);
            foreach (var asm in asms)
            {
                if (targets.HasFlag(AttributeTargets.Assembly))
                {
                    foreach (var attribute in Attribute.GetCustomAttributes(asm, attributeType))
                    {
                        yield return attribute;
                    }
                }
                if (targets.HasFlag(AttributeTargets.Module))
                {
                    foreach (var attribute in Attribute.GetCustomAttributes(asm, attributeType))
                    {
                        yield return attribute;
                    }
                }
                foreach (var type in GetAllTypes(asm))
                {
                    if ((targets.HasFlag(AttributeTargets.Class) && type.IsClass) ||
                        (targets.HasFlag(AttributeTargets.Struct) && type.IsValueType) ||
                        (targets.HasFlag(AttributeTargets.Enum) && type.IsEnum) ||
                        (targets.HasFlag(AttributeTargets.Interface) && type.IsInterface))
                    {
                        foreach (var attribute in Attribute.GetCustomAttributes(type, attributeType))
                        {
                            yield return attribute;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets custom attributes of the specified type from assembly, module, or class level targets.
        /// </summary>
        /// <param name="attributeType">The type of attribute to retrieve.</param>
        /// <param name="targets">The attribute targets to include.</param>
        /// <returns>The matching custom attributes found in the current application domain.</returns>
        public static IEnumerable<Attribute> GetAllTopLevelAttributes(Type attributeType, AttributeTargets targets = AttributeTargets.All)
        {
            return GetAllTopLevelAttributes(attributeType, AppDomain.CurrentDomain.GetAssemblies(), targets);
        }

        /// <summary>
        /// Gets custom attributes of the specified type from the properties, fields, and methods of the specified types.
        /// </summary>
        /// <param name="attributeType">The type of attribute to retrieve.</param>
        /// <param name="types">The types whose members to search.</param>
        /// <param name="targets">The member targets to include.</param>
        /// <returns>The matching custom attributes found on the specified types' members.</returns>
        public static IEnumerable<Attribute> GetAllMethodAttributes(Type attributeType, Type[] types, AttributeTargets targets = AttributeTargets.All)
        {
            ValidateAttributeType(attributeType);
            foreach (var type in types)
            {
                if (targets.HasFlag(AttributeTargets.Property))
                {
                    foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        foreach (var attribute in Attribute.GetCustomAttributes(property, attributeType))
                        {
                            yield return attribute;
                        }
                    }
                }
                if (targets.HasFlag(AttributeTargets.Field))
                {
                    foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        foreach (var attribute in Attribute.GetCustomAttributes(field, attributeType))
                        {
                            yield return attribute;
                        }
                    }
                }
                if (targets.HasFlag(AttributeTargets.Method))
                {
                    foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        foreach (var attribute in Attribute.GetCustomAttributes(method, attributeType))
                        {
                            yield return attribute;
                        }
                    }
                }
                if (targets.HasFlag(AttributeTargets.Constructor))
                {
                    foreach (var constructor in type.GetConstructors(BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        foreach (var attribute in Attribute.GetCustomAttributes(constructor, attributeType))
                        {
                            yield return attribute;
                        }
                    }
                }
                if (targets.HasFlag(AttributeTargets.Event))
                {
                    foreach (var eventInfo in type.GetEvents(BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        foreach (var attribute in Attribute.GetCustomAttributes(eventInfo, attributeType))
                        {
                            yield return attribute;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets custom attributes of the specified type from the properties, fields, and methods of the specified assemblies.
        /// </summary>
        /// <param name="attributeType">The type of attribute to retrieve.</param>
        /// <param name="asms">The assemblies whose members to search.</param>
        /// <param name="targets">The member targets to include.</param>
        /// <returns>The matching custom attributes found on the specified assemblies' members.</returns>
        public static IEnumerable<Attribute> GetAllMethodAttributes(Type attributeType, Assembly[] asms, AttributeTargets targets = AttributeTargets.All)
        {
            foreach (var asm in asms)
            {
                foreach (var attribute in GetAllMethodAttributes(attributeType, asm.GetTypes(), targets))
                {
                    yield return attribute;
                }
            }
        }

        /// <summary>
        /// Gets custom attributes of the specified type from the properties, fields, and methods of the current application domain.
        /// </summary>
        /// <param name="attributeType">The type of attribute to retrieve.</param>
        /// <param name="targets">The member targets to include.</param>
        /// <returns>The matching custom attributes found in the current application domain.</returns>
        public static IEnumerable<Attribute> GetAllMethodAttributes(Type attributeType, AttributeTargets targets = AttributeTargets.All)
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                foreach (var attribute in GetAllMethodAttributes(attributeType, asm.GetTypes(), targets))
                {
                    yield return attribute;
                }
            }
        }

        private static void ValidateAttributeType(Type attributeType)
        {
            ArgumentNullException.ThrowIfNull(attributeType);
            if (!typeof(Attribute).IsAssignableFrom(attributeType))
            {
                throw new ArgumentException("The specified type must derive from Attribute.", nameof(attributeType));
            }
        }

        /// <summary>
        /// Gets all custom attributes from the current application domain.
        /// </summary>
        /// <param name="targets">The member targets to include.</param>
        /// <returns>All matching custom attributes.</returns>
        public static IEnumerable<Attribute> GetAllAttributes(AttributeTargets targets = AttributeTargets.All)
        {
            return GetAllTopLevelAttributes<Attribute>(targets).Union(GetAllMethodAttributes<Attribute>(targets));
        }

        /// <summary>
        /// Gets all custom attributes of one type from the current application domain.
        /// </summary>
        /// <param name="targets">The member targets to include.</param>
        /// <returns>All matching custom attributes.</returns>
        public static IEnumerable<T> GetAllAttributes<T>(AttributeTargets targets = AttributeTargets.All) where T : Attribute
        {
            return GetAllTopLevelAttributes<T>(targets).Union(GetAllMethodAttributes<T>(targets));
        }

        /// <summary>
        /// Gets all custom attributes of one type from the current application domain.
        /// </summary>
        /// <param name="attributeType">The type of attribute to retrieve.</param>
        /// <param name="targets">The member targets to include.</param>
        /// <returns>All matching custom attributes.</returns>
        public static IEnumerable<Attribute> GetAllAttributes(Type attributeType, AttributeTargets targets = AttributeTargets.All)
        {
            return GetAllTopLevelAttributes(attributeType,targets).Union(GetAllMethodAttributes(attributeType,targets));
        }

        /// <summary>
        /// Gets top-level attributes and their locations from the specified assemblies.
        /// </summary>
        public static IEnumerable<LocatedAttribute<T>> GetAllTopLevelAttributesWithLocations<T>(Assembly[] asms, AttributeTargets targets = AttributeTargets.All)
            where T : Attribute
        {
            foreach (var result in GetAllTopLevelAttributesWithLocations(typeof(T), asms, targets))
            {
                yield return new LocatedAttribute<T>((T)result.Attribute, result.Location);
            }
        }

        /// <summary>
        /// Gets top-level attributes of the specified runtime type and their locations from the specified assemblies.
        /// </summary>
        public static IEnumerable<LocatedAttribute<Attribute>> GetAllTopLevelAttributesWithLocations(Type attributeType, Assembly[] asms, AttributeTargets targets = AttributeTargets.All)
        {
            ValidateAttributeType(attributeType);
            foreach (var asm in asms)
            {
                if (targets.HasFlag(AttributeTargets.Assembly))
                {
                    foreach (var result in GetLocatedAttributes(asm, attributeType))
                    {
                        yield return result;
                    }
                }
                if (targets.HasFlag(AttributeTargets.Module))
                {
                    foreach (var module in asm.GetModules())
                    {
                        foreach (var result in GetLocatedAttributes(module, attributeType))
                        {
                            yield return result;
                        }
                    }
                }
                foreach (var type in GetAllTypes(asm))
                {
                    if ((targets.HasFlag(AttributeTargets.Class) && type.IsClass) ||
                        (targets.HasFlag(AttributeTargets.Struct) && type.IsValueType) ||
                        (targets.HasFlag(AttributeTargets.Enum) && type.IsEnum) ||
                        (targets.HasFlag(AttributeTargets.Interface) && type.IsInterface))
                    {
                        foreach (var result in GetLocatedAttributes(type, attributeType))
                        {
                            yield return result;
                        }
                    }
                    if (targets.HasFlag(AttributeTargets.GenericParameter) && type.IsGenericTypeDefinition)
                    {
                        foreach (var genericParameter in type.GetGenericArguments())
                        {
                            foreach (var result in GetLocatedAttributes(genericParameter, attributeType))
                            {
                                yield return result;
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets top-level attributes and their locations from the current application domain.
        /// </summary>
        public static IEnumerable<LocatedAttribute<T>> GetAllTopLevelAttributesWithLocations<T>(AttributeTargets targets = AttributeTargets.All)
            where T : Attribute
        {
            return GetAllTopLevelAttributesWithLocations<T>(AppDomain.CurrentDomain.GetAssemblies(), targets);
        }

        /// <summary>
        /// Gets top-level attributes of the specified runtime type and their locations from the current application domain.
        /// </summary>
        public static IEnumerable<LocatedAttribute<Attribute>> GetAllTopLevelAttributesWithLocations(Type attributeType, AttributeTargets targets = AttributeTargets.All)
        {
            return GetAllTopLevelAttributesWithLocations(attributeType, AppDomain.CurrentDomain.GetAssemblies(), targets);
        }

        /// <summary>
        /// Gets attributes on members of the specified types and their locations.
        /// </summary>
        public static IEnumerable<LocatedAttribute<T>> GetAllMethodAttributesWithLocations<T>(Type[] types, AttributeTargets targets = AttributeTargets.All)
            where T : Attribute
        {
            foreach (var result in GetAllMethodAttributesWithLocations(typeof(T), types, targets))
            {
                yield return new LocatedAttribute<T>((T)result.Attribute, result.Location);
            }
        }

        /// <summary>
        /// Gets attributes of the specified runtime type on members of the specified types and their locations.
        /// </summary>
        public static IEnumerable<LocatedAttribute<Attribute>> GetAllMethodAttributesWithLocations(Type attributeType, Type[] types, AttributeTargets targets = AttributeTargets.All)
        {
            ValidateAttributeType(attributeType);
            foreach (var type in types)
            {
                if (targets.HasFlag(AttributeTargets.Property))
                {
                    foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        foreach (var result in GetLocatedAttributes(property, attributeType))
                        {
                            yield return result;
                        }
                    }
                }
                if (targets.HasFlag(AttributeTargets.Field))
                {
                    foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        foreach (var result in GetLocatedAttributes(field, attributeType))
                        {
                            yield return result;
                        }
                    }
                }
                if (targets.HasFlag(AttributeTargets.Method) ||
                    targets.HasFlag(AttributeTargets.Parameter) ||
                    targets.HasFlag(AttributeTargets.ReturnValue) ||
                    targets.HasFlag(AttributeTargets.GenericParameter))
                {
                    foreach (var method in type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        if (targets.HasFlag(AttributeTargets.Method))
                        {
                            foreach (var result in GetLocatedAttributes(method, attributeType))
                            {
                                yield return result;
                            }
                        }
                        if (targets.HasFlag(AttributeTargets.Parameter))
                        {
                            foreach (var parameter in method.GetParameters())
                            {
                                foreach (var result in GetLocatedAttributes(parameter, attributeType))
                                {
                                    yield return result;
                                }
                            }
                        }
                        if (targets.HasFlag(AttributeTargets.ReturnValue))
                        {
                            foreach (var result in GetLocatedAttributes(method.ReturnParameter, attributeType))
                            {
                                yield return result;
                            }
                        }
                        if (targets.HasFlag(AttributeTargets.GenericParameter) && method.IsGenericMethodDefinition)
                        {
                            foreach (var genericParameter in method.GetGenericArguments())
                            {
                                foreach (var result in GetLocatedAttributes(genericParameter, attributeType))
                                {
                                    yield return result;
                                }
                            }
                        }
                    }
                }
                if (targets.HasFlag(AttributeTargets.Constructor) || targets.HasFlag(AttributeTargets.Parameter))
                {
                    foreach (var constructor in type.GetConstructors(BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        if (targets.HasFlag(AttributeTargets.Constructor))
                        {
                            foreach (var result in GetLocatedAttributes(constructor, attributeType))
                            {
                                yield return result;
                            }
                        }
                        if (targets.HasFlag(AttributeTargets.Parameter))
                        {
                            foreach (var parameter in constructor.GetParameters())
                            {
                                foreach (var result in GetLocatedAttributes(parameter, attributeType))
                                {
                                    yield return result;
                                }
                            }
                        }
                    }
                }
                if (targets.HasFlag(AttributeTargets.Event))
                {
                    foreach (var eventInfo in type.GetEvents(BindingFlags.Public | BindingFlags.NonPublic))
                    {
                        foreach (var result in GetLocatedAttributes(eventInfo, attributeType))
                        {
                            yield return result;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets attributes on members of the specified assemblies and their locations.
        /// </summary>
        public static IEnumerable<LocatedAttribute<T>> GetAllMethodAttributesWithLocations<T>(Assembly[] asms, AttributeTargets targets = AttributeTargets.All)
            where T : Attribute
        {
            foreach (var asm in asms)
            {
                foreach (var result in GetAllMethodAttributesWithLocations<T>(asm.GetTypes(), targets))
                {
                    yield return result;
                }
            }
        }

        /// <summary>
        /// Gets attributes of the specified runtime type on members of the specified assemblies and their locations.
        /// </summary>
        public static IEnumerable<LocatedAttribute<Attribute>> GetAllMethodAttributesWithLocations(Type attributeType, Assembly[] asms, AttributeTargets targets = AttributeTargets.All)
        {
            foreach (var asm in asms)
            {
                foreach (var result in GetAllMethodAttributesWithLocations(attributeType, asm.GetTypes(), targets))
                {
                    yield return result;
                }
            }
        }

        /// <summary>
        /// Gets attributes on members of the current application domain and their locations.
        /// </summary>
        public static IEnumerable<LocatedAttribute<T>> GetAllMethodAttributesWithLocations<T>(AttributeTargets targets = AttributeTargets.All)
            where T : Attribute
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                foreach (var result in GetAllMethodAttributesWithLocations<T>(asm.GetTypes(), targets))
                {
                    yield return result;
                }
            }
        }

        /// <summary>
        /// Gets attributes of the specified runtime type on members of the current application domain and their locations.
        /// </summary>
        public static IEnumerable<LocatedAttribute<Attribute>> GetAllMethodAttributesWithLocations(Type attributeType, AttributeTargets targets = AttributeTargets.All)
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                foreach (var result in GetAllMethodAttributesWithLocations(attributeType, asm.GetTypes(), targets))
                {
                    yield return result;
                }
            }
        }

        /// <summary>
        /// Gets all attributes of one type and their locations from the current application domain.
        /// </summary>
        public static IEnumerable<LocatedAttribute<T>> GetAllAttributesWithLocations<T>(AttributeTargets targets = AttributeTargets.All)
            where T : Attribute
        {
            return GetAllTopLevelAttributesWithLocations<T>(targets).Concat(GetAllMethodAttributesWithLocations<T>(targets));
        }

        /// <summary>
        /// Gets all attributes of the specified runtime type and their locations from the current application domain.
        /// </summary>
        public static IEnumerable<LocatedAttribute<Attribute>> GetAllAttributesWithLocations(Type attributeType, AttributeTargets targets = AttributeTargets.All)
        {
            ValidateAttributeType(attributeType);
            return GetAllTopLevelAttributesWithLocations(attributeType, targets).Concat(GetAllMethodAttributesWithLocations(attributeType, targets));
        }

        private static IEnumerable<LocatedAttribute<Attribute>> GetLocatedAttributes(ICustomAttributeProvider location, Type attributeType)
        {
            foreach (var attribute in location.GetCustomAttributes(attributeType, true))
            {
                yield return new LocatedAttribute<Attribute>((Attribute)attribute, location);
            }
        }
    }
}