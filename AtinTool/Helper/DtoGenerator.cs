using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace AtinTool.Helper
{
    public class DtoGenerator
    {
        public static void GenerateAllDtos(CSharpFileParser.ClassInfo sourceClass, string outputDirectory, string namespaceName)
        {
            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            var baseName = sourceClass.Name.Replace("Entity", "").Replace("Model", "");
            var folderName = baseName;
            var fullOutputPath = Path.Combine(outputDirectory, folderName);

            if (!Directory.Exists(fullOutputPath))
            {
                Directory.CreateDirectory(fullOutputPath);
            }

            // 1. Generate CreateDto
            GenerateCreateDto(sourceClass, fullOutputPath, namespaceName, baseName);

            // 2. Generate UpdateDto  
            GenerateUpdateDto(sourceClass, fullOutputPath, namespaceName, baseName);

            // 3. Generate DetailDto
            GenerateDetailDto(sourceClass, fullOutputPath, namespaceName, baseName);

            // 4. Generate GridDto
            GenerateGridDto(sourceClass, fullOutputPath, namespaceName, baseName);

            // 5. Generate GridPagingDto
            GenerateGridPagingDto(sourceClass, fullOutputPath, namespaceName, baseName);

            Console.WriteLine($"Đã tạo thành công 5 DTOs trong thư mục: {fullOutputPath}");
        }

        private static void GenerateCreateDto(CSharpFileParser.ClassInfo sourceClass, string outputPath, string namespaceName, string baseName)
        {
            var className = $"{baseName}CreateDto";
            var fileName = $"{className}.cs";
            var filePath = Path.Combine(outputPath, fileName);

            var content = new StringBuilder();
            content.AppendLine("using System;");
            content.AppendLine("using System.ComponentModel.DataAnnotations;");
            content.AppendLine();
            content.AppendLine($"namespace {namespaceName}.{baseName}");
            content.AppendLine("{");
            content.AppendLine($"    public class {className}");
            content.AppendLine("    {");

            // Add properties (exclude computed/navigation properties)
            foreach (var prop in sourceClass.Properties)
            {
                if (ShouldIncludeInCreateDto(prop))
                {
                    AddPropertyWithAttributes(content, prop, true);
                }
            }

            content.AppendLine("    }");
            content.AppendLine("}");

            File.WriteAllText(filePath, content.ToString());
            Console.WriteLine($"✓ Tạo {fileName}");
        }

        private static void GenerateUpdateDto(CSharpFileParser.ClassInfo sourceClass, string outputPath, string namespaceName, string baseName)
        {
            var className = $"{baseName}UpdateDto";
            var fileName = $"{className}.cs";
            var filePath = Path.Combine(outputPath, fileName);

            var content = new StringBuilder();
            content.AppendLine("using System;");
            content.AppendLine("using System.ComponentModel.DataAnnotations;");
            content.AppendLine();
            content.AppendLine($"namespace {namespaceName}.{baseName}");
            content.AppendLine("{");
            content.AppendLine($"    public class {className} : {baseName}CreateDto");
            content.AppendLine("    {");
            content.AppendLine("        // Additional properties for update operations can be added here");
            content.AppendLine("    }");
            content.AppendLine("}");

            File.WriteAllText(filePath, content.ToString());
            Console.WriteLine($"✓ Tạo {fileName}");
        }

        private static void GenerateDetailDto(CSharpFileParser.ClassInfo sourceClass, string outputPath, string namespaceName, string baseName)
        {
            var className = $"{baseName}DetailDto";
            var fileName = $"{className}.cs";
            var filePath = Path.Combine(outputPath, fileName);

            var content = new StringBuilder();
            content.AppendLine("using System;");
            content.AppendLine();
            content.AppendLine($"namespace {namespaceName}.{baseName}");
            content.AppendLine("{");
            content.AppendLine($"    public class {className}");
            content.AppendLine("    {");

            // Add all properties for detail view
            foreach (var prop in sourceClass.Properties)
            {
                AddPropertyWithAttributes(content, prop, false);

                // Add computed properties for enum/status fields
                if (IsEnumOrStatusField(prop))
                {
                    content.AppendLine($"        public string {prop.Name}Name {{ get; set; }}");
                }
            }

            content.AppendLine("    }");
            content.AppendLine("}");

            File.WriteAllText(filePath, content.ToString());
            Console.WriteLine($"✓ Tạo {fileName}");
        }

        private static void GenerateGridDto(CSharpFileParser.ClassInfo sourceClass, string outputPath, string namespaceName, string baseName)
        {
            var className = $"{baseName}GridDto";
            var fileName = $"{className}.cs";
            var filePath = Path.Combine(outputPath, fileName);

            var content = new StringBuilder();
            content.AppendLine("using System;");
            content.AppendLine();
            content.AppendLine($"namespace {namespaceName}.{baseName}");
            content.AppendLine("{");
            content.AppendLine($"    public class {className}");
            content.AppendLine("    {");

            // Add properties suitable for grid display
            foreach (var prop in sourceClass.Properties)
            {
                if (ShouldIncludeInGridDto(prop))
                {
                    AddPropertyWithAttributes(content, prop, false);

                    // Add computed properties for enum/status fields
                    if (IsEnumOrStatusField(prop))
                    {
                        content.AppendLine($"        public string {prop.Name}Name {{ get; set; }}");
                    }
                }
            }

            content.AppendLine("    }");
            content.AppendLine("}");

            File.WriteAllText(filePath, content.ToString());
            Console.WriteLine($"✓ Tạo {fileName}");
        }

        private static void GenerateGridPagingDto(CSharpFileParser.ClassInfo sourceClass, string outputPath, string namespaceName, string baseName)
        {
            var className = $"{baseName}GridPagingDto";
            var fileName = $"{className}.cs";
            var filePath = Path.Combine(outputPath, fileName);

            var content = new StringBuilder();
            content.AppendLine("using System;");
            content.AppendLine("using System.Collections.Generic;");
            content.AppendLine("using System.Linq;");
            content.AppendLine("using System.Linq.Expressions;");
            content.AppendLine();
            content.AppendLine($"namespace {namespaceName}.{baseName}");
            content.AppendLine("{");
            content.AppendLine($"    public class {className} : PagingParams<{baseName}GridDto>");
            content.AppendLine("    {");

            // Add filter properties based on source class
            AddFilterProperties(content, sourceClass);

            content.AppendLine();
            content.AppendLine($"        public override List<Expression<Func<{baseName}GridDto, bool>>> GetPredicates()");
            content.AppendLine("        {");
            content.AppendLine("            var predicates = base.GetPredicates();");
            content.AppendLine();

            // Add common filters
            AddFilterLogic(content, sourceClass, baseName);

            content.AppendLine("            return predicates;");
            content.AppendLine("        }");
            content.AppendLine("    }");
            content.AppendLine("}");

            File.WriteAllText(filePath, content.ToString());
            Console.WriteLine($"✓ Tạo {fileName}");
        }

        private static void AddPropertyWithAttributes(StringBuilder content, CSharpFileParser.PropertyInfo prop, bool includeValidation)
        {
            // Add attributes
            foreach (var attr in prop.Attributes)
            {
                if (!includeValidation && IsValidationAttribute(attr.Name))
                    continue;

                content.Append("        [");
                content.Append(attr.Name);
                if (attr.Parameters.Any())
                {
                    content.Append("(");
                    if (attr.Name == "StringLength" && attr.Parameters.Count > 0)
                    {
                        content.Append(attr.Parameters[0]);
                        if (includeValidation && attr.Parameters.Count > 1)
                        {
                            content.Append($", ErrorMessage = \"{prop.Name} cannot be longer than {attr.Parameters[0]} characters.\"");
                        }
                    }
                    else if (attr.Name == "Required" && includeValidation)
                    {
                        content.Append($"ErrorMessage = \"{prop.Name} is required.\"");
                    }
                    else
                    {
                        content.Append(string.Join(", ", attr.Parameters));
                    }
                    content.Append(")");
                }
                content.AppendLine("]");
            }

            // Add property
            content.AppendLine($"        public {prop.Type} {prop.Name} {{ get; set; }}");
        }

        private static bool ShouldIncludeInCreateDto(CSharpFileParser.PropertyInfo prop)
        {
            // Include most fields for Create DTO, but may exclude some auto-generated ones
            // Keep Id for update scenarios, exclude only timestamps that are auto-set
            var excludeFields = new[] { "CreationTime", "UpdateTime", "CreatedAt", "UpdatedAt", "ModifiedAt" };
            return !excludeFields.Contains(prop.Name);
        }

        private static bool ShouldIncludeInGridDto(CSharpFileParser.PropertyInfo prop)
        {
            // Include most fields for grid, but may exclude large text fields
            var excludeFields = new[] { "Description", "LongDescription", "Content" };
            return !excludeFields.Contains(prop.Name);
        }

        private static bool IsEnumOrStatusField(CSharpFileParser.PropertyInfo prop)
        {
            return prop.Name.EndsWith("Status") || prop.Name.EndsWith("Type") ||
                   prop.Type == "int" && (prop.Name.Contains("Status") || prop.Name.Contains("Type"));
        }

        private static bool IsValidationAttribute(string attributeName)
        {
            var validationAttributes = new[] { "Required", "StringLength", "MaxLength", "Range", "RegularExpression" };
            return validationAttributes.Contains(attributeName);
        }

        private static void AddFilterProperties(StringBuilder content, CSharpFileParser.ClassInfo sourceClass)
        {
            content.AppendLine("        public string FilterText { get; set; }");

            foreach (var prop in sourceClass.Properties)
            {
                if (prop.Name.EndsWith("Status") || prop.Name.EndsWith("Type"))
                {
                    if (prop.Type == "int")
                    {
                        content.AppendLine($"        public int? {prop.Name} {{ get; set; }}");
                    }
                    else
                    {
                        content.AppendLine($"        public string {prop.Name} {{ get; set; }}");
                    }
                }
            }
        }

        private static void AddFilterLogic(StringBuilder content, CSharpFileParser.ClassInfo sourceClass, string baseName)
        {
            // Add IsDelete filter if exists
            var hasIsDelete = sourceClass.Properties.Any(p => p.Name == "IsDelete");
            if (hasIsDelete)
            {
                content.AppendLine("            predicates.Add(x => x.IsDelete == false);");
            }

            content.AppendLine("            if (!string.IsNullOrEmpty(FilterText))");
            content.AppendLine("            {");
            content.AppendLine("                var filterText = FilterText.Trim().ToLower();");

            // Find string properties for text search
            var stringProps = sourceClass.Properties.Where(p => p.Type == "string" && !p.Name.EndsWith("Name")).Take(2);
            if (stringProps.Any())
            {
                var searchConditions = string.Join(" || ", stringProps.Select(p => $"x.{p.Name}.ToLower().Contains(filterText)"));
                content.AppendLine($"                predicates.Add(x => {searchConditions});");
            }

            content.AppendLine("            }");
            content.AppendLine();

            // Add filters for status/type fields
            foreach (var prop in sourceClass.Properties)
            {
                if (prop.Name.EndsWith("Status"))
                {
                    content.AppendLine($"            if (!string.IsNullOrEmpty({prop.Name}))");
                    content.AppendLine("            {");
                    content.AppendLine($"                var statuses = {prop.Name}.Split(\",\").Select(x => int.TryParse(x, out var value) ? value : 0).ToHashSet();");
                    content.AppendLine($"                predicates.Add(x => statuses.Contains(x.{prop.Name}));");
                    content.AppendLine("            }");
                    content.AppendLine();
                }
                else if (prop.Name.EndsWith("Type") && prop.Type == "int")
                {
                    content.AppendLine($"            if ({prop.Name}.HasValue)");
                    content.AppendLine("            {");
                    content.AppendLine($"                predicates.Add(x => x.{prop.Name} == {prop.Name});");
                    content.AppendLine("            }");
                    content.AppendLine();
                }
            }
        }
    }
}