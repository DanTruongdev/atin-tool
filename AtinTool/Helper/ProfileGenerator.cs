using System;
using System.IO;
using System.Linq;
using System.Text;

namespace AtinTool.Helper
{
    public class ProfileGenerator
    {
        public static void GenerateProfile(CSharpFileParser.ClassInfo sourceClass, string outputDirectory, string profileNamespace, string entityNamespace, string dtoNamespace)
        {
            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            var baseName = sourceClass.Name.Replace("SMF_", "").Replace("Entity", "").Replace("Model", "");
            var entityName = sourceClass.Name;
            var fileName = $"{baseName}Profile.cs";
            var filePath = Path.Combine(outputDirectory, fileName);

            var content = new StringBuilder();

            // Add using statements
            content.AppendLine("using AutoMapper;");
            content.AppendLine($"using {entityNamespace};");
            content.AppendLine($"using {dtoNamespace}.{baseName};");
            content.AppendLine();

            // Add namespace
            content.AppendLine($"namespace {profileNamespace}");
            content.AppendLine("{");

            // Generate DtoToEntity Profile
            GenerateDtoToEntityProfile(content, baseName, entityName);

            content.AppendLine();

            // Generate EntityToDto Profile  
            GenerateEntityToDtoProfile(content, baseName, entityName);

            content.AppendLine("}");

            File.WriteAllText(filePath, content.ToString());
            Console.WriteLine($"✓ Tạo {fileName}");
        }

        private static void GenerateDtoToEntityProfile(StringBuilder content, string baseName, string entityName)
        {
            content.AppendLine($"    public class {baseName}DtoToEntity : Profile");
            content.AppendLine("    {");
            content.AppendLine($"        public {baseName}DtoToEntity()");
            content.AppendLine("        {");

            // CreateDto to Entity
            content.AppendLine($"            CreateMap<{baseName}CreateDto, {entityName}>();");

            // UpdateDto to Entity
            content.AppendLine($"            CreateMap<{baseName}UpdateDto, {entityName}>();");

            content.AppendLine("        }");
            content.AppendLine("    }");
        }

        private static void GenerateEntityToDtoProfile(StringBuilder content, string baseName, string entityName)
        {
            content.AppendLine($"    public class {baseName}EntityToDto : Profile");
            content.AppendLine("    {");
            content.AppendLine($"        public {baseName}EntityToDto()");
            content.AppendLine("        {");

            // Entity to GridDto
            content.AppendLine($"            CreateMap<{entityName}, {baseName}GridDto>();");

            // Entity to CreateDto
            content.AppendLine($"            CreateMap<{entityName}, {baseName}CreateDto>();");

            // Entity to UpdateDto
            content.AppendLine($"            CreateMap<{entityName}, {baseName}UpdateDto>();");

            // Entity to DetailDto
            content.AppendLine($"            CreateMap<{entityName}, {baseName}DetailDto>();");

            content.AppendLine("        }");
            content.AppendLine("    }");
        }

        public static void GenerateProfileWithCustomMappings(CSharpFileParser.ClassInfo sourceClass, string outputDirectory, string profileNamespace, string entityNamespace, string dtoNamespace)
        {
            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            var baseName = sourceClass.Name.Replace("SMF_", "").Replace("Entity", "").Replace("Model", "");
            var entityName = sourceClass.Name;
            var fileName = $"{baseName}Profile.cs";
            var filePath = Path.Combine(outputDirectory, fileName);

            var content = new StringBuilder();

            // Add using statements
            content.AppendLine("using AutoMapper;");
            content.AppendLine($"using {entityNamespace};");
            content.AppendLine($"using {dtoNamespace}.{baseName};");
            content.AppendLine();

            // Add namespace
            content.AppendLine($"namespace {profileNamespace}");
            content.AppendLine("{");

            // Generate DtoToEntity Profile with custom mappings
            GenerateAdvancedDtoToEntityProfile(content, baseName, entityName, sourceClass);

            content.AppendLine();

            // Generate EntityToDto Profile with custom mappings
            GenerateAdvancedEntityToDtoProfile(content, baseName, entityName, sourceClass);

            content.AppendLine("}");

            File.WriteAllText(filePath, content.ToString());
            Console.WriteLine($"✓ Tạo {fileName} (với custom mappings)");
        }

        private static void GenerateAdvancedDtoToEntityProfile(StringBuilder content, string baseName, string entityName, CSharpFileParser.ClassInfo sourceClass)
        {
            content.AppendLine($"    public class {baseName}DtoToEntity : Profile");
            content.AppendLine("    {");
            content.AppendLine($"        public {baseName}DtoToEntity()");
            content.AppendLine("        {");

            // CreateDto to Entity with custom mappings
            content.AppendLine($"            CreateMap<{baseName}CreateDto, {entityName}>()"); ;
            AddCustomMappingsForCreate(content, sourceClass);
            content.AppendLine();

            // UpdateDto to Entity  
            content.AppendLine($"            CreateMap<{baseName}UpdateDto, {entityName}>()"); ;
            AddCustomMappingsForUpdate(content, sourceClass);

            content.AppendLine("        }");
            content.AppendLine("    }");
        }

        private static void GenerateAdvancedEntityToDtoProfile(StringBuilder content, string baseName, string entityName, CSharpFileParser.ClassInfo sourceClass)
        {
            content.AppendLine($"    public class {baseName}EntityToDto : Profile");
            content.AppendLine("    {");
            content.AppendLine($"        public {baseName}EntityToDto()");
            content.AppendLine("        {");

            // Entity to GridDto with custom mappings
            content.AppendLine($"            CreateMap<{entityName}, {baseName}GridDto>()"); ;
            AddCustomMappingsForGrid(content, sourceClass);
            content.AppendLine();

            // Entity to CreateDto
            content.AppendLine($"            CreateMap<{entityName}, {baseName}CreateDto>();");

            // Entity to UpdateDto
            content.AppendLine($"            CreateMap<{entityName}, {baseName}UpdateDto>();");

            // Entity to DetailDto with custom mappings
            content.AppendLine($"            CreateMap<{entityName}, {baseName}DetailDto>()"); ;
            AddCustomMappingsForDetail(content, sourceClass);

            content.AppendLine("        }");
            content.AppendLine("    }");
        }

        private static void AddCustomMappingsForCreate(StringBuilder content, CSharpFileParser.ClassInfo sourceClass)
        {
            bool hasCustomMappings = false;

            // Set CreationTime to current time for create operations
            if (sourceClass.Properties.Any(p => p.Name == "CreationTime"))
            {
                content.AppendLine("                .ForMember(dest => dest.CreationTime, opt => opt.MapFrom(src => DateTime.Now))");
                hasCustomMappings = true;
            }

            // Set default values for certain fields
            if (sourceClass.Properties.Any(p => p.Name == "IsDelete"))
            {
                content.AppendLine("                .ForMember(dest => dest.IsDelete, opt => opt.MapFrom(src => false))");
                hasCustomMappings = true;
            }

            if (hasCustomMappings)
            {
                content.AppendLine("                ;");
            }
            else
            {
                content.AppendLine(";");
            }
        }

        private static void AddCustomMappingsForUpdate(StringBuilder content, CSharpFileParser.ClassInfo sourceClass)
        {
            bool hasCustomMappings = false;

            // Ignore CreationTime for update operations
            if (sourceClass.Properties.Any(p => p.Name == "CreationTime"))
            {
                content.AppendLine("                .ForMember(dest => dest.CreationTime, opt => opt.Ignore())");
                hasCustomMappings = true;
            }

            // Set UpdatedAt for update operations
            if (sourceClass.Properties.Any(p => p.Name == "UpdatedAt" || p.Name == "UpdateTime"))
            {
                var updateField = sourceClass.Properties.FirstOrDefault(p => p.Name == "UpdatedAt" || p.Name == "UpdateTime")?.Name;
                content.AppendLine($"                .ForMember(dest => dest.{updateField}, opt => opt.MapFrom(src => DateTime.Now))");
                hasCustomMappings = true;
            }

            if (hasCustomMappings)
            {
                content.AppendLine("                ;");
            }
            else
            {
                content.AppendLine(";");
            }
        }

        private static void AddCustomMappingsForGrid(StringBuilder content, CSharpFileParser.ClassInfo sourceClass)
        {
            bool hasCustomMappings = false;

            // Add mappings for computed properties (StatusName, TypeName, etc.)
            foreach (var prop in sourceClass.Properties)
            {
                if (prop.Name.EndsWith("Status") && prop.Type == "int")
                {
                    content.AppendLine($"                .ForMember(dest => dest.{prop.Name}Name, opt => opt.MapFrom(src => GetStatusName(src.{prop.Name})))");
                    hasCustomMappings = true;
                }
                else if (prop.Name.EndsWith("Type") && prop.Type == "int")
                {
                    content.AppendLine($"                .ForMember(dest => dest.{prop.Name}Name, opt => opt.MapFrom(src => GetTypeName(src.{prop.Name})))");
                    hasCustomMappings = true;
                }
            }

            if (hasCustomMappings)
            {
                content.AppendLine("                ;");
            }
            else
            {
                content.AppendLine(";");
            }
        }

        private static void AddCustomMappingsForDetail(StringBuilder content, CSharpFileParser.ClassInfo sourceClass)
        {
            // Same as Grid mappings for detail view
            AddCustomMappingsForGrid(content, sourceClass);
        }
    }
}