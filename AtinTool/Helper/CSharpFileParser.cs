using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

namespace AtinTool.Helper
{
    public class CSharpFileParser
    {
        public class PropertyInfo
        {
            public string Name { get; set; } = string.Empty;
            public string Type { get; set; } = string.Empty;
            public bool IsNullable { get; set; }
            public List<AttributeInfo> Attributes { get; set; } = new List<AttributeInfo>();
        }

        public class AttributeInfo
        {
            public string Name { get; set; } = string.Empty;
            public List<string> Parameters { get; set; } = new List<string>();
        }

        public class ClassInfo
        {
            public string Name { get; set; } = string.Empty;
            public string Namespace { get; set; } = string.Empty;
            public List<PropertyInfo> Properties { get; set; } = new List<PropertyInfo>();
        }

        public static ClassInfo? ParseClassFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"File không tồn tại: {filePath}");
            }

            string content = File.ReadAllText(filePath);
            return ParseClassFromContent(content);
        }

        public static ClassInfo? ParseClassFromContent(string content)
        {
            var classInfo = new ClassInfo();

            // Extract namespace
            var namespaceMatch = Regex.Match(content, @"namespace\s+([^\s{]+)");
            if (namespaceMatch.Success)
            {
                classInfo.Namespace = namespaceMatch.Groups[1].Value.Trim();
            }

            // Extract class name (support partial classes)
            var classMatch = Regex.Match(content, @"public\s+(?:partial\s+)?class\s+(\w+)");
            if (!classMatch.Success)
            {
                // Debug: Try to find any class declaration
                Console.WriteLine("Không tìm thấy class declaration. Đang tìm kiếm patterns khác...");
                var anyClassMatch = Regex.Match(content, @"class\s+(\w+)");
                if (anyClassMatch.Success)
                {
                    Console.WriteLine($"Tìm thấy class: {anyClassMatch.Groups[1].Value}");
                }
                return null;
            }
            classInfo.Name = classMatch.Groups[1].Value;

            // Find class body
            var classStartIndex = classMatch.Index;
            var classBodyStart = content.IndexOf('{', classStartIndex);
            if (classBodyStart == -1) return null;

            var classBodyEnd = FindMatchingBrace(content, classBodyStart);
            if (classBodyEnd == -1) return null;

            var classBody = content.Substring(classBodyStart + 1, classBodyEnd - classBodyStart - 1);

            // Extract properties
            classInfo.Properties = ExtractProperties(classBody);

            return classInfo;
        }

        private static List<PropertyInfo> ExtractProperties(string classBody)
        {
            var properties = new List<PropertyInfo>();
            var lines = classBody.Split('\n');

            for (int i = 0; i < lines.Length; i++)
            {
                var line = lines[i].Trim();

                // Skip empty lines and comments
                if (string.IsNullOrEmpty(line) || line.StartsWith("//"))
                    continue;

                // Check if this is a property declaration (improved regex to handle various formats)
                var propertyMatch = Regex.Match(line, @"public\s+([^{\s]+(?:\?)?)\s+(\w+)\s*\{\s*get;\s*set;\s*\}");
                if (propertyMatch.Success)
                {
                    var property = new PropertyInfo
                    {
                        Type = propertyMatch.Groups[1].Value,
                        Name = propertyMatch.Groups[2].Value,
                        IsNullable = propertyMatch.Groups[1].Value.EndsWith("?")
                    };

                    // Extract attributes from previous lines
                    property.Attributes = ExtractAttributesForProperty(lines, i);
                    properties.Add(property);
                }
            }

            return properties;
        }

        private static List<AttributeInfo> ExtractAttributesForProperty(string[] lines, int propertyLineIndex)
        {
            var attributes = new List<AttributeInfo>();

            // Look backward for attributes
            for (int i = propertyLineIndex - 1; i >= 0; i--)
            {
                var line = lines[i].Trim();

                if (string.IsNullOrEmpty(line))
                    continue;

                // Check if this line contains an attribute
                var attributeMatch = Regex.Match(line, @"\[(\w+)(?:\(([^)]*)\))?\]");
                if (attributeMatch.Success)
                {
                    var attr = new AttributeInfo
                    {
                        Name = attributeMatch.Groups[1].Value
                    };

                    // Extract parameters
                    if (attributeMatch.Groups[2].Success)
                    {
                        var paramString = attributeMatch.Groups[2].Value;
                        attr.Parameters = ParseAttributeParameters(paramString);
                    }

                    attributes.Insert(0, attr); // Insert at beginning to maintain order
                }
                else if (!line.StartsWith("["))
                {
                    // If we hit a line that's not an attribute and not empty, stop looking
                    break;
                }
            }

            return attributes;
        }

        private static List<string> ParseAttributeParameters(string paramString)
        {
            var parameters = new List<string>();

            if (string.IsNullOrEmpty(paramString))
                return parameters;

            // Simple parameter parsing - can be enhanced for complex scenarios
            var parts = paramString.Split(',');
            foreach (var part in parts)
            {
                parameters.Add(part.Trim().Trim('"'));
            }

            return parameters;
        }

        private static int FindMatchingBrace(string content, int startIndex)
        {
            int braceCount = 1;
            for (int i = startIndex + 1; i < content.Length; i++)
            {
                if (content[i] == '{')
                    braceCount++;
                else if (content[i] == '}')
                {
                    braceCount--;
                    if (braceCount == 0)
                        return i;
                }
            }
            return -1;
        }
    }
}