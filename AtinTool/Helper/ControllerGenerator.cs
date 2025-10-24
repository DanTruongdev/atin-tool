using System;
using System.IO;
using System.Linq;
using System.Text;

namespace AtinTool.Helper
{
    public class ControllerGenerator
    {
        public static void GenerateController(CSharpFileParser.ClassInfo sourceClass, string outputDirectory, string controllerNamespace, string serviceNamespace, string dtoNamespace)
        {
            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            var baseName = sourceClass.Name.Replace("SMF_", "").Replace("Entity", "").Replace("Model", "");
            var entityName = sourceClass.Name;
            var fileName = $"{baseName}Controller.cs";
            var filePath = Path.Combine(outputDirectory, fileName);

            var content = new StringBuilder();

            // Add using statements
            content.AppendLine("using Audit.WebApi;");
            content.AppendLine("using EPS.API.Helpers;");
            content.AppendLine($"using {serviceNamespace};");
            content.AppendLine($"using {dtoNamespace}.{baseName};");
            content.AppendLine("using EPS.Service.Helpers;");
            content.AppendLine("using Microsoft.AspNetCore.Authorization;");
            content.AppendLine("using Microsoft.AspNetCore.Mvc;");
            content.AppendLine("using System;");
            content.AppendLine("using System.Threading.Tasks;");
            content.AppendLine();

            // Add namespace
            content.AppendLine($"namespace {controllerNamespace}");
            content.AppendLine("{");

            // Generate Controller class
            GenerateControllerClass(content, baseName, sourceClass);

            content.AppendLine("}");

            File.WriteAllText(filePath, content.ToString());
            Console.WriteLine($"✓ Tạo {fileName}");
        }

        private static void GenerateControllerClass(StringBuilder content, string baseName, CSharpFileParser.ClassInfo sourceClass)
        {
            var controllerName = $"{baseName}Controller";
            var serviceName = $"{baseName}Service";
            var lowerBaseName = char.ToLowerInvariant(baseName[0]) + baseName.Substring(1);
            var routeName = baseName.ToLower() + "s";

            // Controller attributes
            content.AppendLine("    [Produces(\"application/json\")]");
            content.AppendLine($"    [Route(\"api/{routeName}\")]");
            content.AppendLine("    [Authorize]");
            content.AppendLine();

            content.AppendLine($"    public class {controllerName} : BaseController");
            content.AppendLine("    {");

            // Fields and Constructor
            GenerateConstructor(content, controllerName, serviceName, lowerBaseName);

            content.AppendLine();
            content.AppendLine("        #region MainRoute");

            // CRUD Actions
            GenerateGetAllAction(content, baseName, lowerBaseName);
            GenerateGetByIdAction(content, baseName, lowerBaseName);
            GenerateCreateAction(content, baseName, lowerBaseName, sourceClass);
            GenerateUpdateAction(content, baseName, lowerBaseName, sourceClass);
            GenerateDeleteAction(content, baseName, lowerBaseName);

            content.AppendLine("        #endregion");
            content.AppendLine();
            content.AppendLine("        #region OtherRoute");
            content.AppendLine();
            content.AppendLine("        #endregion");

            content.AppendLine("    }");
        }

        private static void GenerateConstructor(StringBuilder content, string controllerName, string serviceName, string lowerBaseName)
        {
            content.AppendLine($"        private {serviceName} _{lowerBaseName}Service;");
            content.AppendLine();
            content.AppendLine($"        public {controllerName}({serviceName} {lowerBaseName}Service)");
            content.AppendLine("        {");
            content.AppendLine($"            _{lowerBaseName}Service = {lowerBaseName}Service;");
            content.AppendLine("        }");
        }

        private static void GenerateGetAllAction(StringBuilder content, string baseName, string lowerBaseName)
        {
            var upperBaseName = baseName.ToUpperInvariant();

            content.AppendLine("        //Lấy các bản ghi");
            content.AppendLine("        [HttpGet]");
            content.AppendLine($"        [CustomAuthorize(PrivilegeList.Manage{baseName}, PrivilegeList.View{baseName})]");
            content.AppendLine($"        public async Task<IActionResult> GetAll{baseName}s([FromQuery] {baseName}GridPagingDto pagingModel)");
            content.AppendLine("        {");
            content.AppendLine("            ResponseMessage res = new ResponseMessage();");
            content.AppendLine();
            content.AppendLine("            try");
            content.AppendLine("            {");
            content.AppendLine($"                res.data = await _{lowerBaseName}Service.GetAll{baseName}s(pagingModel);");
            content.AppendLine("                res.status = 200;");
            content.AppendLine($"                res.errorCode = \"G_{upperBaseName}_200\";");
            content.AppendLine("                res.message = \"Success\";");
            content.AppendLine("            }");
            content.AppendLine("            catch (Exception ex)");
            content.AppendLine("            {");
            content.AppendLine("                res.data = null;");
            content.AppendLine("                res.status = 500;");
            content.AppendLine($"                res.errorCode = \"{upperBaseName}_500\";");
            content.AppendLine("                res.message = ex.Message;");
            content.AppendLine("            }");
            content.AppendLine();
            content.AppendLine("            return StatusCode(res.status, res);");
            content.AppendLine("        }");
            content.AppendLine();
        }

        private static void GenerateGetByIdAction(StringBuilder content, string baseName, string lowerBaseName)
        {
            var upperBaseName = baseName.ToUpperInvariant();

            content.AppendLine("        //Lấy bản ghi theo ID");
            content.AppendLine($"        [CustomAuthorize(PrivilegeList.Manage{baseName}, PrivilegeList.View{baseName})]");
            content.AppendLine("        [HttpGet(\"{id}\")]");
            content.AppendLine("        public async Task<IActionResult> GetById(int id)");
            content.AppendLine("        {");
            content.AppendLine("            ResponseMessage res = new ResponseMessage();");
            content.AppendLine();
            content.AppendLine("            try");
            content.AppendLine("            {");
            content.AppendLine($"                res.data = await _{lowerBaseName}Service.GetById(id);");
            content.AppendLine("                res.status = 200;");
            content.AppendLine($"                res.errorCode = \"G_{upperBaseName}_200\";");
            content.AppendLine("                res.message = \"Success\";");
            content.AppendLine("            }");
            content.AppendLine("            catch (Exception ex)");
            content.AppendLine("            {");
            content.AppendLine("                res.data = null;");
            content.AppendLine("                res.status = 500;");
            content.AppendLine($"                res.errorCode = \"{upperBaseName}_500\";");
            content.AppendLine("                res.message = ex.Message;");
            content.AppendLine("            }");
            content.AppendLine();
            content.AppendLine("            return StatusCode(res.status, res);");
            content.AppendLine("        }");
            content.AppendLine();
        }

        private static void GenerateCreateAction(StringBuilder content, string baseName, string lowerBaseName, CSharpFileParser.ClassInfo sourceClass)
        {
            var upperBaseName = baseName.ToUpperInvariant();

            content.AppendLine("        //Thêm mới");
            content.AppendLine("        [HttpPost]");
            content.AppendLine($"        [CustomAuthorize(PrivilegeList.Manage{baseName})]");
            content.AppendLine($"        [AuditApi(EventTypeName = \"{baseName}.Create\", IncludeHeaders = true)]");
            content.AppendLine($"        public async Task<IActionResult> Create({baseName}CreateDto {lowerBaseName}CreateDto)");
            content.AppendLine("        {");
            content.AppendLine("            ResponseMessage res = new ResponseMessage();");
            content.AppendLine();

            // Add validation logic based on properties
            GenerateCreateValidation(content, baseName, lowerBaseName, sourceClass);

            content.AppendLine("            try");
            content.AppendLine("            {");

            // Add validation checks
            GenerateValidationChecks(content, baseName, lowerBaseName, sourceClass, upperBaseName, "create");

            content.AppendLine("                else");
            content.AppendLine("                {");
            content.AppendLine($"                    res.data = await _{lowerBaseName}Service.Create{baseName}s({lowerBaseName}CreateDto);");
            content.AppendLine("                    res.status = 200;");
            content.AppendLine($"                    res.errorCode = \"C_{upperBaseName}_200\";");
            content.AppendLine("                    res.message = \"Success\";");
            content.AppendLine("                }");
            content.AppendLine("            }");
            content.AppendLine("            catch (Exception ex)");
            content.AppendLine("            {");
            content.AppendLine("                res.data = null;");
            content.AppendLine("                res.status = 500;");
            content.AppendLine($"                res.errorCode = \"{upperBaseName}_500\";");
            content.AppendLine("                res.message = ex.Message;");
            content.AppendLine("            }");
            content.AppendLine();
            content.AppendLine("            return StatusCode(res.status, res);");
            content.AppendLine("        }");
            content.AppendLine();
        }

        private static void GenerateUpdateAction(StringBuilder content, string baseName, string lowerBaseName, CSharpFileParser.ClassInfo sourceClass)
        {
            var upperBaseName = baseName.ToUpperInvariant();

            content.AppendLine("        //Cập nhật");
            content.AppendLine("        [HttpPut(\"{id}\")]");
            content.AppendLine($"        [CustomAuthorize(PrivilegeList.Manage{baseName})]");
            content.AppendLine($"        [AuditApi(EventTypeName = \"{baseName}.Update\", IncludeHeaders = true)]");
            content.AppendLine($"        public async Task<IActionResult> Update(int id, {baseName}UpdateDto {lowerBaseName}UpdateDto)");
            content.AppendLine("        {");
            content.AppendLine("            ResponseMessage res = new ResponseMessage();");
            content.AppendLine();

            // Add validation logic based on properties
            GenerateUpdateValidation(content, baseName, lowerBaseName, sourceClass);

            content.AppendLine("            try");
            content.AppendLine("            {");

            // Add validation checks
            GenerateValidationChecks(content, baseName, lowerBaseName, sourceClass, upperBaseName, "update");

            content.AppendLine("                else");
            content.AppendLine("                {");
            content.AppendLine($"                    res.data = await _{lowerBaseName}Service.Update{baseName}s(id, {lowerBaseName}UpdateDto);");
            content.AppendLine("                    res.status = 200;");
            content.AppendLine($"                    res.errorCode = \"U_{upperBaseName}_200\";");
            content.AppendLine("                    res.message = \"Success\";");
            content.AppendLine("                }");
            content.AppendLine("            }");
            content.AppendLine("            catch (Exception ex)");
            content.AppendLine("            {");
            content.AppendLine("                res.data = null;");
            content.AppendLine("                res.status = 500;");
            content.AppendLine($"                res.errorCode = \"{upperBaseName}_500\";");
            content.AppendLine("                res.message = ex.Message;");
            content.AppendLine("            }");
            content.AppendLine();
            content.AppendLine("            return StatusCode(res.status, res);");
            content.AppendLine("        }");
            content.AppendLine();
        }

        private static void GenerateDeleteAction(StringBuilder content, string baseName, string lowerBaseName)
        {
            var upperBaseName = baseName.ToUpperInvariant();

            content.AppendLine("        //Xóa mềm");
            content.AppendLine($"        [CustomAuthorize(PrivilegeList.Manage{baseName})]");
            content.AppendLine("        [HttpDelete(\"{id}\")]");
            content.AppendLine($"        [AuditApi(EventTypeName = \"{baseName}.Delete\", IncludeHeaders = true)]");
            content.AppendLine("        public async Task<IActionResult> Delete(int id)");
            content.AppendLine("        {");
            content.AppendLine("            ResponseMessage res = new ResponseMessage();");
            content.AppendLine();
            content.AppendLine("            try");
            content.AppendLine("            {");
            content.AppendLine($"                int result = await _{lowerBaseName}Service.Delete{baseName}s(id);");
            content.AppendLine("                res.data = result;");
            content.AppendLine("                res.status = 200;");
            content.AppendLine($"                res.errorCode = \"D_{upperBaseName}_200\";");
            content.AppendLine("                res.message = \"Success\";");
            content.AppendLine("            }");
            content.AppendLine("            catch (Exception ex)");
            content.AppendLine("            {");
            content.AppendLine("                res.data = null;");
            content.AppendLine("                res.status = 500;");
            content.AppendLine($"                res.errorCode = \"{upperBaseName}_500\";");
            content.AppendLine("                res.message = ex.Message;");
            content.AppendLine("            }");
            content.AppendLine();
            content.AppendLine("            return StatusCode(res.status, res);");
            content.AppendLine("        }");
        }

        private static void GenerateCreateValidation(StringBuilder content, string baseName, string lowerBaseName, CSharpFileParser.ClassInfo sourceClass)
        {
            // Check for Code field
            var codeField = sourceClass.Properties.FirstOrDefault(p =>
                p.Name.Equals("Code", StringComparison.OrdinalIgnoreCase) &&
                p.Type == "string");

            if (codeField != null)
            {
                content.AppendLine($"            var check{baseName}Code = await _{lowerBaseName}Service.CheckExists{baseName}Code({lowerBaseName}CreateDto.Code);");
                content.AppendLine();
            }

            // Check for CardId field
            var cardIdField = sourceClass.Properties.FirstOrDefault(p =>
                p.Name.Equals("CardId", StringComparison.OrdinalIgnoreCase) &&
                p.Type == "string");

            if (cardIdField != null)
            {
                content.AppendLine($"            var check{baseName}CardId = await _{lowerBaseName}Service.CheckExists{baseName}CardId({lowerBaseName}CreateDto.CardId);");
                content.AppendLine();
            }
        }

        private static void GenerateUpdateValidation(StringBuilder content, string baseName, string lowerBaseName, CSharpFileParser.ClassInfo sourceClass)
        {
            // Check for Code field
            var codeField = sourceClass.Properties.FirstOrDefault(p =>
                p.Name.Equals("Code", StringComparison.OrdinalIgnoreCase) &&
                p.Type == "string");

            if (codeField != null)
            {
                content.AppendLine($"            var check{baseName}Code = await _{lowerBaseName}Service.CheckExists{baseName}Code({lowerBaseName}UpdateDto.Code, id);");
                content.AppendLine();
            }

            // Check for CardId field
            var cardIdField = sourceClass.Properties.FirstOrDefault(p =>
                p.Name.Equals("CardId", StringComparison.OrdinalIgnoreCase) &&
                p.Type == "string");

            if (cardIdField != null)
            {
                content.AppendLine($"            var check{baseName}CardId = await _{lowerBaseName}Service.CheckExists{baseName}CardId({lowerBaseName}UpdateDto.CardId, id);");
                content.AppendLine();
            }
        }

        private static void GenerateValidationChecks(StringBuilder content, string baseName, string lowerBaseName, CSharpFileParser.ClassInfo sourceClass, string upperBaseName, string operation)
        {
            var hasValidation = false;
            var operationPrefix = operation == "create" ? "C" : "U";

            // Check for Code field
            var codeField = sourceClass.Properties.FirstOrDefault(p =>
                p.Name.Equals("Code", StringComparison.OrdinalIgnoreCase) &&
                p.Type == "string");

            if (codeField != null)
            {
                content.AppendLine($"                {(hasValidation ? "else " : "")}if (check{baseName}Code)");
                content.AppendLine("                {");
                content.AppendLine("                    res.data = null;");
                content.AppendLine("                    res.status = 409;");
                content.AppendLine($"                    res.errorCode = \"{operationPrefix}_{upperBaseName}_409\";");
                content.AppendLine($"                    res.message = \"{baseName}Service.Message.Duplicate{baseName}Code\";");
                content.AppendLine("                }");
                hasValidation = true;
            }

            // Check for CardId field
            var cardIdField = sourceClass.Properties.FirstOrDefault(p =>
                p.Name.Equals("CardId", StringComparison.OrdinalIgnoreCase) &&
                p.Type == "string");

            if (cardIdField != null)
            {
                content.AppendLine($"                {(hasValidation ? "else " : "")}if (check{baseName}CardId)");
                content.AppendLine("                {");
                content.AppendLine("                    res.data = null;");
                content.AppendLine("                    res.status = 409;");
                content.AppendLine($"                    res.errorCode = \"{operationPrefix}_{upperBaseName}_409\";");
                content.AppendLine($"                    res.message = \"{baseName}Service.Message.Duplicate{baseName}CardId\";");
                content.AppendLine("                }");
                hasValidation = true;
            }

            // If no validation found, add a default success case
            if (!hasValidation)
            {
                content.AppendLine("                // No validation needed");
                content.AppendLine("                if (false) // Placeholder condition");
                content.AppendLine("                {");
                content.AppendLine("                    res.data = null;");
                content.AppendLine("                    res.status = 400;");
                content.AppendLine($"                    res.errorCode = \"{operationPrefix}_{upperBaseName}_400\";");
                content.AppendLine("                    res.message = \"Validation failed\";");
                content.AppendLine("                }");
            }
        }
    }
}