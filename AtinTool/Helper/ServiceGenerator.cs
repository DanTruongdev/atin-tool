using System;
using System.IO;
using System.Linq;
using System.Text;

namespace AtinTool.Helper
{
    public class ServiceGenerator
    {
        public static void GenerateService(CSharpFileParser.ClassInfo sourceClass, string outputDirectory, string serviceNamespace, string entityNamespace, string dtoNamespace, string dataNamespace)
        {
            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            var baseName = sourceClass.Name.Replace("SMF_", "").Replace("Entity", "").Replace("Model", "");
            var entityName = sourceClass.Name;
            var fileName = $"{baseName}Service.cs";
            var filePath = Path.Combine(outputDirectory, fileName);

            var content = new StringBuilder();

            // Add using statements
            content.AppendLine($"using {dataNamespace};");
            content.AppendLine($"using {entityNamespace};");
            content.AppendLine($"using {dtoNamespace}.{baseName};");
            content.AppendLine("using EPS.Service.Helpers;");
            content.AppendLine("using EPS.Utils.Service;");
            content.AppendLine();

            // Add namespace
            content.AppendLine($"namespace {serviceNamespace}");
            content.AppendLine("{");

            // Generate Service class
            GenerateServiceClass(content, baseName, entityName, sourceClass);

            content.AppendLine("}");

            File.WriteAllText(filePath, content.ToString());
            Console.WriteLine($"✓ Tạo {fileName}");
        }

        private static void GenerateServiceClass(StringBuilder content, string baseName, string entityName, CSharpFileParser.ClassInfo sourceClass)
        {
            var serviceName = $"{baseName}Service";
            var lowerBaseName = char.ToLowerInvariant(baseName[0]) + baseName.Substring(1);

            content.AppendLine($"    public class {serviceName}");
            content.AppendLine("    {");

            // Fields and Constructor
            GenerateConstructor(content, serviceName);

            content.AppendLine();
            content.AppendLine("        #region CRUD");

            // CRUD Methods
            GenerateGetAllPagingMethod(content, baseName, entityName, lowerBaseName);
            GenerateGetAllMethod(content, baseName, entityName, lowerBaseName);
            GenerateGetByIdMethod(content, baseName, entityName, lowerBaseName);
            GenerateCreateMethod(content, baseName, entityName, lowerBaseName);
            GenerateUpdateMethod(content, baseName, entityName, lowerBaseName);
            GenerateDeleteMethod(content, baseName, entityName, lowerBaseName);

            content.AppendLine("        #endregion");
            content.AppendLine();

            // Other Functions
            GenerateOtherFunctions(content, baseName, entityName, sourceClass);

            content.AppendLine("    }");
        }

        private static void GenerateConstructor(StringBuilder content, string serviceName)
        {
            content.AppendLine("        private readonly EPSBaseService _baseService;");
            content.AppendLine("        private readonly EPSRepository _repository;");
            content.AppendLine();
            content.AppendLine($"        public {serviceName}(EPSBaseService baseService, EPSRepository repository)");
            content.AppendLine("        {");
            content.AppendLine("            _baseService = baseService;");
            content.AppendLine("            _repository = repository;");
            content.AppendLine("        }");
        }

        private static void GenerateGetAllPagingMethod(StringBuilder content, string baseName, string entityName, string lowerBaseName)
        {
            content.AppendLine("        //Lấy các bản ghi");
            content.AppendLine($"        public async Task<PagingResult<{baseName}GridDto>> GetAll{baseName}s({baseName}GridPagingDto pagingModel)");
            content.AppendLine("        {");
            content.AppendLine($"            return await _baseService.FilterPagedAsync<{entityName}, {baseName}GridDto>(pagingModel);");
            content.AppendLine("        }");
        }

        private static void GenerateGetAllMethod(StringBuilder content, string baseName, string entityName, string lowerBaseName)
        {
            content.AppendLine("        //Get All");
            content.AppendLine($"        public List<{baseName}GridDto> GetAll{baseName}()");
            content.AppendLine("        {");
            content.AppendLine($"            return _baseService.Filter<{entityName}, {baseName}GridDto>(x => !x.IsDelete).ToList();");
            content.AppendLine("        }");
        }

        private static void GenerateGetByIdMethod(StringBuilder content, string baseName, string entityName, string lowerBaseName)
        {
            content.AppendLine("        //Lấy bản ghi theo ID");
            content.AppendLine($"        public async Task<{baseName}DetailDto> GetById(int id, bool isExploiting = false)");
            content.AppendLine("        {");
            content.AppendLine($"            return await _baseService.FindAsync<{entityName}, {baseName}DetailDto>(id);");
            content.AppendLine("        }");
        }

        private static void GenerateCreateMethod(StringBuilder content, string baseName, string entityName, string lowerBaseName)
        {
            content.AppendLine("        //Thêm mới");
            content.AppendLine($"        public async Task<int?> Create{baseName}s({baseName}CreateDto {lowerBaseName}CreateDto, bool isExploiting = false)");
            content.AppendLine("        {");
            content.AppendLine($"            await _baseService.CreateAsync<{entityName}, {baseName}CreateDto>({lowerBaseName}CreateDto);");
            content.AppendLine($"            return {lowerBaseName}CreateDto.Id;");
            content.AppendLine("        }");
        }

        private static void GenerateUpdateMethod(StringBuilder content, string baseName, string entityName, string lowerBaseName)
        {
            content.AppendLine("        //Cập nhật");
            content.AppendLine($"        public async Task<int?> Update{baseName}s(int id, {baseName}UpdateDto {lowerBaseName}UpdateDto)");
            content.AppendLine("        {");
            content.AppendLine($"            {lowerBaseName}UpdateDto.IsDelete = false;");
            content.AppendLine($"            await _baseService.UpdateAsync<{entityName}, {baseName}UpdateDto>(id, {lowerBaseName}UpdateDto);");
            content.AppendLine($"            return {lowerBaseName}UpdateDto.Id;");
            content.AppendLine("        }");
        }

        private static void GenerateDeleteMethod(StringBuilder content, string baseName, string entityName, string lowerBaseName)
        {
            content.AppendLine("        //Xóa mềm");
            content.AppendLine($"        public async Task<int> Delete{baseName}s(int id)");
            content.AppendLine("        {");
            content.AppendLine($"            var {lowerBaseName} = await _baseService.FindAsync<{entityName}, {baseName}UpdateDto>(x => x.Id == id);");
            content.AppendLine($"            {lowerBaseName}.IsDelete = true;");
            content.AppendLine($"            await _baseService.UpdateAsync<{entityName}, {baseName}UpdateDto>(id, {lowerBaseName});");
            content.AppendLine("            return id;");
            content.AppendLine("        }");
        }

        private static void GenerateOtherFunctions(StringBuilder content, string baseName, string entityName, CSharpFileParser.ClassInfo sourceClass)
        {
            content.AppendLine("        #region OtherFunction");

            // Generate CheckExists methods for common fields
            GenerateCheckExistsMethods(content, baseName, entityName, sourceClass);

            content.AppendLine("        #endregion");
        }

        private static void GenerateCheckExistsMethods(StringBuilder content, string baseName, string entityName, CSharpFileParser.ClassInfo sourceClass)
        {
            var lowerBaseName = char.ToLowerInvariant(baseName[0]) + baseName.Substring(1);

            // Check for Code field
            var codeField = sourceClass.Properties.FirstOrDefault(p =>
                p.Name.Equals("Code", StringComparison.OrdinalIgnoreCase) &&
                p.Type == "string");

            if (codeField != null)
            {
                content.AppendLine($"        //Check tồn tại mã {lowerBaseName}");
                content.AppendLine($"        public async Task<bool> CheckExists{baseName}Code(string code, int? id = null)");
                content.AppendLine("        {");
                content.AppendLine("            if (id.HasValue)");
                content.AppendLine("            {");
                content.AppendLine($"                return await _repository.AnyAsync<{entityName}>(x => x.Code == code.Trim() && x.IsDelete == false && x.Id != id);");
                content.AppendLine("            }");
                content.AppendLine("            else");
                content.AppendLine($"                return await _repository.AnyAsync<{entityName}>(x => x.Code == code.Trim() && x.IsDelete == false);");
                content.AppendLine("        }");
            }

            // Check for Name field
            var nameField = sourceClass.Properties.FirstOrDefault(p =>
                p.Name.EndsWith("Name", StringComparison.OrdinalIgnoreCase) &&
                p.Type == "string");

            if (nameField != null)
            {
                content.AppendLine($"        //Check tồn tại tên {lowerBaseName}");
                content.AppendLine($"        public async Task<bool> CheckExists{baseName}Name(string name, int? id = null)");
                content.AppendLine("        {");
                content.AppendLine("            if (id.HasValue)");
                content.AppendLine("            {");
                content.AppendLine($"                return await _repository.AnyAsync<{entityName}>(x => x.{nameField.Name} == name.Trim() && x.IsDelete == false && x.Id != id);");
                content.AppendLine("            }");
                content.AppendLine("            else");
                content.AppendLine($"                return await _repository.AnyAsync<{entityName}>(x => x.{nameField.Name} == name.Trim() && x.IsDelete == false);");
                content.AppendLine("        }");
            }

            // Check for CardId field (specific for VehicleCard)
            var cardIdField = sourceClass.Properties.FirstOrDefault(p =>
                p.Name.Equals("CardId", StringComparison.OrdinalIgnoreCase) &&
                p.Type == "string");

            if (cardIdField != null)
            {
                content.AppendLine($"        //Check tồn tại mã thẻ {lowerBaseName}");
                content.AppendLine($"        public async Task<bool> CheckExists{baseName}CardId(string cardId, int? id = null)");
                content.AppendLine("        {");
                content.AppendLine("            if (id.HasValue)");
                content.AppendLine("            {");
                content.AppendLine($"                return await _repository.AnyAsync<{entityName}>(x => x.CardId == cardId.Trim() && x.IsDelete == false && x.Id != id);");
                content.AppendLine("            }");
                content.AppendLine("            else");
                content.AppendLine($"                return await _repository.AnyAsync<{entityName}>(x => x.CardId == cardId.Trim() && x.IsDelete == false);");
                content.AppendLine("        }");
            }

            // Add a generic validation method
            content.AppendLine($"        //Validate {lowerBaseName} data");
            content.AppendLine($"        public async Task<ValidationResult> Validate{baseName}(int? id = null)");
            content.AppendLine("        {");
            content.AppendLine("            var result = new ValidationResult();");
            content.AppendLine("            ");
            content.AppendLine("            // Add validation logic here");
            content.AppendLine("            // Example:");
            content.AppendLine("            // if (await CheckExistsCode(dto.Code, id))");
            content.AppendLine("            //     result.Errors.Add(\"Code already exists\");");
            content.AppendLine("            ");
            content.AppendLine("            return result;");
            content.AppendLine("        }");
        }

        public static void GenerateServiceWithInterface(CSharpFileParser.ClassInfo sourceClass, string outputDirectory, string serviceNamespace, string entityNamespace, string dtoNamespace, string dataNamespace)
        {
            // Generate Interface first
            GenerateServiceInterface(sourceClass, outputDirectory, serviceNamespace, entityNamespace, dtoNamespace);

            // Then generate Service implementation
            GenerateServiceImplementation(sourceClass, outputDirectory, serviceNamespace, entityNamespace, dtoNamespace, dataNamespace);
        }

        private static void GenerateServiceInterface(CSharpFileParser.ClassInfo sourceClass, string outputDirectory, string serviceNamespace, string entityNamespace, string dtoNamespace)
        {
            var baseName = sourceClass.Name.Replace("SMF_", "").Replace("Entity", "").Replace("Model", "");
            var fileName = $"I{baseName}Service.cs";
            var filePath = Path.Combine(outputDirectory, fileName);

            var content = new StringBuilder();

            content.AppendLine($"using {dtoNamespace}.{baseName};");
            content.AppendLine("using EPS.Utils.Service;");
            content.AppendLine();
            content.AppendLine($"namespace {serviceNamespace}");
            content.AppendLine("{");
            content.AppendLine($"    public interface I{baseName}Service");
            content.AppendLine("    {");

            // Interface methods
            GenerateInterfaceMethods(content, baseName, sourceClass);

            content.AppendLine("    }");
            content.AppendLine("}");

            File.WriteAllText(filePath, content.ToString());
            Console.WriteLine($"✓ Tạo {fileName}");
        }

        private static void GenerateInterfaceMethods(StringBuilder content, string baseName, CSharpFileParser.ClassInfo sourceClass)
        {
            content.AppendLine($"        Task<PagingResult<{baseName}GridDto>> GetAll{baseName}s({baseName}GridPagingDto pagingModel);");
            content.AppendLine($"        List<{baseName}GridDto> GetAll{baseName}();");
            content.AppendLine($"        Task<{baseName}DetailDto> GetById(int id, bool isExploiting = false);");
            content.AppendLine($"        Task<int?> Create{baseName}s({baseName}CreateDto {char.ToLowerInvariant(baseName[0]) + baseName.Substring(1)}CreateDto, bool isExploiting = false);");
            content.AppendLine($"        Task<int?> Update{baseName}s(int id, {baseName}UpdateDto {char.ToLowerInvariant(baseName[0]) + baseName.Substring(1)}UpdateDto);");
            content.AppendLine($"        Task<int> Delete{baseName}s(int id);");

            // Add CheckExists methods
            if (sourceClass.Properties.Any(p => p.Name.Equals("Code", StringComparison.OrdinalIgnoreCase)))
            {
                content.AppendLine($"        Task<bool> CheckExists{baseName}Code(string code, int? id = null);");
            }
        }

        private static void GenerateServiceImplementation(CSharpFileParser.ClassInfo sourceClass, string outputDirectory, string serviceNamespace, string entityNamespace, string dtoNamespace, string dataNamespace)
        {
            var baseName = sourceClass.Name.Replace("SMF_", "").Replace("Entity", "").Replace("Model", "");
            var entityName = sourceClass.Name;
            var fileName = $"{baseName}Service.cs";
            var filePath = Path.Combine(outputDirectory, fileName);

            var content = new StringBuilder();

            content.AppendLine($"using {dataNamespace};");
            content.AppendLine($"using {entityNamespace};");
            content.AppendLine($"using {dtoNamespace}.{baseName};");
            content.AppendLine("using EPS.Service.Helpers;");
            content.AppendLine("using EPS.Utils.Service;");
            content.AppendLine();
            content.AppendLine($"namespace {serviceNamespace}");
            content.AppendLine("{");
            content.AppendLine($"    public class {baseName}Service : I{baseName}Service");
            content.AppendLine("    {");

            // Generate implementation with interface
            GenerateConstructor(content, $"{baseName}Service");
            content.AppendLine();
            content.AppendLine("        #region CRUD");

            GenerateGetAllPagingMethod(content, baseName, entityName, char.ToLowerInvariant(baseName[0]) + baseName.Substring(1));
            GenerateGetAllMethod(content, baseName, entityName, char.ToLowerInvariant(baseName[0]) + baseName.Substring(1));
            GenerateGetByIdMethod(content, baseName, entityName, char.ToLowerInvariant(baseName[0]) + baseName.Substring(1));
            GenerateCreateMethod(content, baseName, entityName, char.ToLowerInvariant(baseName[0]) + baseName.Substring(1));
            GenerateUpdateMethod(content, baseName, entityName, char.ToLowerInvariant(baseName[0]) + baseName.Substring(1));
            GenerateDeleteMethod(content, baseName, entityName, char.ToLowerInvariant(baseName[0]) + baseName.Substring(1));

            content.AppendLine("        #endregion");
            content.AppendLine();

            GenerateOtherFunctions(content, baseName, entityName, sourceClass);

            content.AppendLine("    }");
            content.AppendLine("}");

            File.WriteAllText(filePath, content.ToString());
            Console.WriteLine($"✓ Tạo {fileName}");
        }
    }
}