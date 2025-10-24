using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AtinTool.Helper
{
    public class PostgresSqlGenerator
    {
        private static readonly Dictionary<Type, string> TypeMapping = new Dictionary<Type, string>
        {
            { typeof(int), "INTEGER" },
            { typeof(int?), "INTEGER" },
            { typeof(long), "BIGINT" },
            { typeof(long?), "BIGINT" },
            { typeof(short), "SMALLINT" },
            { typeof(short?), "SMALLINT" },
            { typeof(byte), "SMALLINT" },
            { typeof(byte?), "SMALLINT" },
            { typeof(bool), "BOOLEAN" },
            { typeof(bool?), "BOOLEAN" },
            { typeof(string), "TEXT" },
            { typeof(decimal), "NUMERIC" },
            { typeof(decimal?), "NUMERIC" },
            { typeof(double), "DOUBLE PRECISION" },
            { typeof(double?), "DOUBLE PRECISION" },
            { typeof(float), "REAL" },
            { typeof(float?), "REAL" },
            { typeof(DateTime), "TIMESTAMP" },
            { typeof(DateTime?), "TIMESTAMP" },
            { typeof(DateTimeOffset), "TIMESTAMPTZ" },
            { typeof(DateTimeOffset?), "TIMESTAMPTZ" },
            { typeof(TimeSpan), "INTERVAL" },
            { typeof(TimeSpan?), "INTERVAL" },
            { typeof(Guid), "UUID" },
            { typeof(Guid?), "UUID" },
            { typeof(byte[]), "BYTEA" },
        };

        /// <summary>
        /// Generate CREATE TABLE SQL statement from a C# class
        /// </summary>
        public static string GenerateCreateTableSql<T>(string tableName = null, string schemaName = "public", bool useSnakeCase = true)
        {
            return GenerateCreateTableSql(typeof(T), tableName, schemaName, useSnakeCase);
        }

        /// <summary>
        /// Generate CREATE TABLE SQL statement from a Type
        /// </summary>
        public static string GenerateCreateTableSql(Type type, string tableName = null, string schemaName = "public", bool useSnakeCase = true)
        {
            if (type == null)
                throw new ArgumentNullException(nameof(type));

            var rawTableName = tableName ?? (useSnakeCase ? ToSnakeCase(type.Name) : type.Name);
            var formattedTableName = FormatTableName(rawTableName, useSnakeCase);
            var fullTableName = string.IsNullOrEmpty(schemaName) ? formattedTableName : $"{schemaName}.{formattedTableName}";

            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .Where(p => p.CanRead && p.CanWrite)
                .ToList();

            if (!properties.Any())
                throw new InvalidOperationException($"Type {type.Name} has no public properties with getters and setters.");

            var sql = new StringBuilder();
            sql.AppendLine($"CREATE TABLE {fullTableName} (");

            var columnDefinitions = new List<string>();

            foreach (var property in properties)
            {
                var columnDefinition = GenerateColumnDefinition(property, useSnakeCase);
                if (!string.IsNullOrEmpty(columnDefinition))
                {
                    columnDefinitions.Add($"    {columnDefinition}");
                }
            }

            sql.AppendLine(string.Join(",\n", columnDefinitions));
            sql.AppendLine(");");

            // Add comments for columns
            var comments = GenerateColumnComments(properties, fullTableName, useSnakeCase);
            if (!string.IsNullOrEmpty(comments))
            {
                sql.AppendLine();
                sql.Append(comments);
            }

            return sql.ToString();
        }

        private static string GenerateColumnDefinition(PropertyInfo property, bool useSnakeCase = true)
        {
            var rawColumnName = useSnakeCase ? ToSnakeCase(property.Name) : property.Name;
            var columnName = FormatColumnName(rawColumnName, useSnakeCase);
            var postgresType = GetPostgresType(property);

            if (string.IsNullOrEmpty(postgresType))
                return null;

            // Check for custom attributes
            var isPrimaryKey = property.GetCustomAttribute<PrimaryKeyAttribute>() != null;
            var isRequired = property.GetCustomAttribute<RequiredAttribute>() != null;
            var maxLength = property.GetCustomAttribute<MaxLengthAttribute>();
            var defaultValue = property.GetCustomAttribute<DefaultValueAttribute>();

            // Check if this is likely an ID column (primary key with integer type)
            var isIdColumn = (property.Name.Equals("Id", StringComparison.OrdinalIgnoreCase) ||
                             property.Name.EndsWith("Id", StringComparison.OrdinalIgnoreCase)) &&
                            (property.PropertyType == typeof(int) || property.PropertyType == typeof(int?) ||
                             property.PropertyType == typeof(long) || property.PropertyType == typeof(long?));

            // Use SERIAL for ID columns that are integers
            if (isIdColumn && (postgresType == "INTEGER" || postgresType == "BIGINT"))
            {
                var serialType = postgresType == "BIGINT" ? "BIGSERIAL" : "SERIAL";
                var definition = new StringBuilder($"{columnName} {serialType}");

                // Primary key for ID columns
                if (isPrimaryKey || property.Name.Equals("Id", StringComparison.OrdinalIgnoreCase))
                {
                    definition.Append(" PRIMARY KEY");
                }

                return definition.ToString();
            }

            var normalDefinition = new StringBuilder($"{columnName} {postgresType}");

            // Handle VARCHAR with max length
            if (postgresType == "TEXT" && maxLength != null)
            {
                normalDefinition.Clear();
                normalDefinition.Append($"{columnName} VARCHAR({maxLength.Length})");
            }

            // Primary key
            if (isPrimaryKey)
            {
                normalDefinition.Append(" PRIMARY KEY");
            }

            // NOT NULL constraint
            var isNullable = Nullable.GetUnderlyingType(property.PropertyType) != null ||
                           property.PropertyType == typeof(string) ||
                           property.PropertyType == typeof(byte[]);

            if (!isNullable || isRequired || isPrimaryKey)
            {
                normalDefinition.Append(" NOT NULL");
            }

            // Default value
            if (defaultValue != null)
            {
                normalDefinition.Append($" DEFAULT {FormatDefaultValue(defaultValue.Value)}");
            }

            return normalDefinition.ToString();
        }

        private static string GetPostgresType(PropertyInfo property)
        {
            var propertyType = property.PropertyType;

            // Check for custom type mapping attribute
            var customType = property.GetCustomAttribute<PostgresTypeAttribute>();
            if (customType != null)
            {
                return customType.TypeName;
            }

            // Handle enums
            if (propertyType.IsEnum ||
                (Nullable.GetUnderlyingType(propertyType)?.IsEnum ?? false))
            {
                return "INTEGER";
            }

            // Handle arrays
            if (propertyType.IsArray && propertyType != typeof(byte[]))
            {
                var elementType = propertyType.GetElementType();
                if (TypeMapping.TryGetValue(elementType, out var baseType))
                {
                    return $"{baseType}[]";
                }
            }

            // Handle List<T>
            if (propertyType.IsGenericType &&
                propertyType.GetGenericTypeDefinition() == typeof(List<>))
            {
                var elementType = propertyType.GetGenericArguments()[0];
                if (TypeMapping.TryGetValue(elementType, out var baseType))
                {
                    return $"{baseType}[]";
                }
            }

            // Standard type mapping
            if (TypeMapping.TryGetValue(propertyType, out var postgresType))
            {
                return postgresType;
            }

            // Default to JSONB for complex types
            return "JSONB";
        }

        private static string GenerateColumnComments(List<PropertyInfo> properties, string tableName, bool useSnakeCase = true)
        {
            var comments = new StringBuilder();

            foreach (var property in properties)
            {
                var descriptionAttr = property.GetCustomAttribute<DescriptionAttribute>();
                if (descriptionAttr != null)
                {
                    var rawColumnName = useSnakeCase ? ToSnakeCase(property.Name) : property.Name;
                    var columnName = FormatColumnName(rawColumnName, useSnakeCase);
                    comments.AppendLine($"COMMENT ON COLUMN {tableName}.{columnName} IS '{EscapeSqlString(descriptionAttr.Description)}';");
                }
            }

            return comments.ToString();
        }

        private static string ToSnakeCase(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            var result = new StringBuilder();
            result.Append(char.ToLowerInvariant(input[0]));

            for (int i = 1; i < input.Length; i++)
            {
                if (char.IsUpper(input[i]))
                {
                    result.Append('_');
                    result.Append(char.ToLowerInvariant(input[i]));
                }
                else
                {
                    result.Append(input[i]);
                }
            }

            return result.ToString();
        }

        private static string FormatDefaultValue(object value)
        {
            if (value == null)
                return "NULL";

            if (value is string str)
                return $"'{EscapeSqlString(str)}'";

            if (value is bool b)
                return b ? "TRUE" : "FALSE";

            if (value is DateTime || value is DateTimeOffset)
                return "CURRENT_TIMESTAMP";

            return value.ToString();
        }

        private static string EscapeSqlString(string input)
        {
            return input?.Replace("'", "''");
        }

        private static string FormatColumnName(string columnName, bool useSnakeCase)
        {
            if (useSnakeCase)
            {
                // Snake case không cần dấu ngoặc kép
                return columnName;
            }
            else
            {
                // PascalCase cần dấu ngoặc kép để PostgreSQL hiểu đúng
                return $"\"{columnName}\"";
            }
        }

        private static string FormatTableName(string tableName, bool useSnakeCase)
        {
            if (useSnakeCase)
            {
                // Snake case không cần dấu ngoặc kép
                return tableName;
            }
            else
            {
                // PascalCase cần dấu ngoặc kép để PostgreSQL hiểu đúng
                return $"\"{tableName}\"";
            }
        }
    }

    #region Attributes

    [AttributeUsage(AttributeTargets.Property)]
    public class PrimaryKeyAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Property)]
    public class RequiredAttribute : Attribute { }

    [AttributeUsage(AttributeTargets.Property)]
    public class MaxLengthAttribute : Attribute
    {
        public int Length { get; }
        public MaxLengthAttribute(int length)
        {
            Length = length;
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class DefaultValueAttribute : Attribute
    {
        public object Value { get; }
        public DefaultValueAttribute(object value)
        {
            Value = value;
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class PostgresTypeAttribute : Attribute
    {
        public string TypeName { get; }
        public PostgresTypeAttribute(string typeName)
        {
            TypeName = typeName;
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class DescriptionAttribute : Attribute
    {
        public string Description { get; }
        public DescriptionAttribute(string description)
        {
            Description = description;
        }
    }

    #endregion

}
