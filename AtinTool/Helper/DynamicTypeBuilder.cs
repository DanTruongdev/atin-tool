using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;

namespace AtinTool.Helper
{
    public class DynamicTypeBuilder
    {
        private static readonly Dictionary<string, Type> TypeMappings = new Dictionary<string, Type>
        {
            { "int", typeof(int) },
            { "int?", typeof(int?) },
            { "long", typeof(long) },
            { "long?", typeof(long?) },
            { "short", typeof(short) },
            { "short?", typeof(short?) },
            { "byte", typeof(byte) },
            { "byte?", typeof(byte?) },
            { "bool", typeof(bool) },
            { "bool?", typeof(bool?) },
            { "string", typeof(string) },
            { "string?", typeof(string) },
            { "decimal", typeof(decimal) },
            { "decimal?", typeof(decimal?) },
            { "double", typeof(double) },
            { "double?", typeof(double?) },
            { "float", typeof(float) },
            { "float?", typeof(float?) },
            { "DateTime", typeof(DateTime) },
            { "DateTime?", typeof(DateTime?) },
            { "DateTimeOffset", typeof(DateTimeOffset) },
            { "DateTimeOffset?", typeof(DateTimeOffset?) },
            { "TimeSpan", typeof(TimeSpan) },
            { "TimeSpan?", typeof(TimeSpan?) },
            { "Guid", typeof(Guid) },
            { "Guid?", typeof(Guid?) },
            { "byte[]", typeof(byte[]) },
        };

        public static Type CreateTypeFromClassInfo(CSharpFileParser.ClassInfo classInfo)
        {
            var assemblyName = new AssemblyName("DynamicAssembly");
            var assemblyBuilder = AssemblyBuilder.DefineDynamicAssembly(assemblyName, AssemblyBuilderAccess.Run);
            var moduleBuilder = assemblyBuilder.DefineDynamicModule("DynamicModule");

            var typeBuilder = moduleBuilder.DefineType(
                $"{classInfo.Namespace}.{classInfo.Name}",
                TypeAttributes.Public | TypeAttributes.Class);

            // Add properties
            foreach (var prop in classInfo.Properties)
            {
                var propertyType = GetTypeFromString(prop.Type);
                if (propertyType == null)
                    continue;

                var field = typeBuilder.DefineField($"_{prop.Name.ToLower()}", propertyType, FieldAttributes.Private);
                var property = typeBuilder.DefineProperty(prop.Name, PropertyAttributes.None, propertyType, null);

                // Add custom attributes
                AddCustomAttributes(property, prop.Attributes);

                // Define getter
                var getterBuilder = typeBuilder.DefineMethod(
                    $"get_{prop.Name}",
                    MethodAttributes.Public | MethodAttributes.SpecialName | MethodAttributes.HideBySig,
                    propertyType,
                    Type.EmptyTypes);

                var getterIL = getterBuilder.GetILGenerator();
                getterIL.Emit(OpCodes.Ldarg_0);
                getterIL.Emit(OpCodes.Ldfld, field);
                getterIL.Emit(OpCodes.Ret);

                // Define setter
                var setterBuilder = typeBuilder.DefineMethod(
                    $"set_{prop.Name}",
                    MethodAttributes.Public | MethodAttributes.SpecialName | MethodAttributes.HideBySig,
                    null,
                    new[] { propertyType });

                var setterIL = setterBuilder.GetILGenerator();
                setterIL.Emit(OpCodes.Ldarg_0);
                setterIL.Emit(OpCodes.Ldarg_1);
                setterIL.Emit(OpCodes.Stfld, field);
                setterIL.Emit(OpCodes.Ret);

                property.SetGetMethod(getterBuilder);
                property.SetSetMethod(setterBuilder);
            }

            return typeBuilder.CreateType();
        }

        private static Type? GetTypeFromString(string typeString)
        {
            if (TypeMappings.TryGetValue(typeString, out var type))
            {
                return type;
            }

            // Try to find the type in loaded assemblies
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    var foundType = assembly.GetType(typeString);
                    if (foundType != null)
                        return foundType;
                }
                catch
                {
                    continue;
                }
            }

            // Default to string if type not found
            return typeof(string);
        }

        private static void AddCustomAttributes(PropertyBuilder property, List<CSharpFileParser.AttributeInfo> attributes)
        {
            foreach (var attr in attributes)
            {
                try
                {
                    Type? attributeType = null;

                    // Map common attributes
                    switch (attr.Name)
                    {
                        case "PrimaryKey":
                            attributeType = typeof(PrimaryKeyAttribute);
                            break;
                        case "Required":
                            attributeType = typeof(RequiredAttribute);
                            break;
                        case "MaxLength":
                            attributeType = typeof(MaxLengthAttribute);
                            break;
                        case "StringLength":
                            attributeType = typeof(MaxLengthAttribute); // Map StringLength to MaxLength
                            break;
                        case "Key":
                            attributeType = typeof(PrimaryKeyAttribute); // Map Key to PrimaryKey
                            break;
                        case "DefaultValue":
                            attributeType = typeof(DefaultValueAttribute);
                            break;
                        case "PostgresType":
                            attributeType = typeof(PostgresTypeAttribute);
                            break;
                        case "Description":
                            attributeType = typeof(DescriptionAttribute);
                            break;
                    }

                    if (attributeType != null)
                    {
                        var constructors = attributeType.GetConstructors();
                        if (constructors.Length > 0)
                        {
                            var constructor = constructors[0];
                            var constructorArgs = new object[attr.Parameters.Count];

                            var paramTypes = constructor.GetParameters();
                            for (int i = 0; i < Math.Min(attr.Parameters.Count, paramTypes.Length); i++)
                            {
                                constructorArgs[i] = ConvertParameter(attr.Parameters[i], paramTypes[i].ParameterType);
                            }

                            var attributeBuilder = new CustomAttributeBuilder(constructor, constructorArgs);
                            property.SetCustomAttribute(attributeBuilder);
                        }
                        else
                        {
                            // Parameterless constructor
                            var parameterlessConstructor = attributeType.GetConstructor(Type.EmptyTypes);
                            if (parameterlessConstructor != null)
                            {
                                var attributeBuilder = new CustomAttributeBuilder(parameterlessConstructor, new object[0]);
                                property.SetCustomAttribute(attributeBuilder);
                            }
                        }
                    }
                }
                catch
                {
                    // Skip invalid attributes
                    continue;
                }
            }
        }

        private static object ConvertParameter(string value, Type targetType)
        {
            try
            {
                if (targetType == typeof(int))
                    return int.Parse(value);
                if (targetType == typeof(bool))
                    return bool.Parse(value);
                if (targetType == typeof(string))
                    return value;

                return Convert.ChangeType(value, targetType);
            }
            catch
            {
                return value;
            }
        }
    }
}