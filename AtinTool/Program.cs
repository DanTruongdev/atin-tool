using AtinTool.Helper;
using System.Reflection;

namespace AtinTool
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();
            Console.WriteLine("=== ATIN TOOL ===");
            Console.WriteLine("Công cụ hỗ trợ phát triển phần mềm");
            Console.WriteLine();

            // Check if command line arguments are provided
            if (args.Length > 0)
            {
                HandleCommandLineArguments(args);
                return;
            }

            // Interactive mode (original menu system)
            RunInteractiveMode();
        }

        static void HandleCommandLineArguments(string[] args)
        {
            var command = args[0].ToLower();

            // Handle help commands
            if (command == "--help" || command == "-h" || command == "help")
            {
                DisplayHelp();
                return;
            }

            // Handle function number commands
            if (int.TryParse(command, out int functionNumber))
            {
                ExecuteFunction(functionNumber.ToString());
            }
            else
            {
                Console.WriteLine($"Lệnh không hợp lệ: {command}");
                Console.WriteLine("Sử dụng 'atin --help' để xem hướng dẫn.");
            }
        }

        static void DisplayHelp()
        {
            Console.WriteLine("ATIN TOOL - Command Line Usage");
            Console.WriteLine("===============================");
            Console.WriteLine();
            Console.WriteLine("Cách sử dụng:");
            Console.WriteLine("  atin <số_chức_năng>  - Chạy trực tiếp chức năng");
            Console.WriteLine("  atin                 - Chạy interactive mode");
            Console.WriteLine("  atin --help          - Hiển thị hướng dẫn này");
            Console.WriteLine();
            Console.WriteLine("Danh sách chức năng:");
            Console.WriteLine("  atin 1  - Tạo câu lệnh CREATE TABLE từ C# Class");
            Console.WriteLine("  atin 2  - Tạo DTOs từ C# Class");
            Console.WriteLine("  atin 3  - Tạo AutoMapper Profile từ C# Class");
            Console.WriteLine("  atin 4  - Tạo Service từ C# Class");
            Console.WriteLine("  atin 5  - Tạo Controller từ C# Class");
            Console.WriteLine();
            Console.WriteLine("Ví dụ:");
            Console.WriteLine("  atin 1               - Chạy chức năng tạo CREATE TABLE");
            Console.WriteLine("  atin 2               - Chạy chức năng tạo DTOs");
        }

        static void RunInteractiveMode()
        {
            bool continueRunning = true;
            while (continueRunning)
            {
                DisplayMenu();
                Console.Write("Chọn chức năng (nhập số): ");
                string? choice = Console.ReadLine();

                if (choice == "0")
                {
                    continueRunning = false;
                    Console.WriteLine("Cảm ơn bạn đã sử dụng ATIN TOOL!");
                }
                else
                {
                    ExecuteFunction(choice);

                    if (continueRunning)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Nhấn phím bất kỳ để tiếp tục...");
                        Console.ReadKey();
                        Console.Clear();
                    }
                }
            }
        }

        static void ExecuteFunction(string? choice)
        {
            switch (choice)
            {
                case "1":
                    GenerateCreateTableSql();
                    break;
                case "2":
                    GenerateDtos();
                    break;
                case "3":
                    GenerateProfile();
                    break;
                case "4":
                    GenerateService();
                    break;
                case "5":
                    GenerateController();
                    break;
                default:
                    Console.WriteLine("Lựa chọn không hợp lệ. Vui lòng thử lại.");
                    break;
            }
        }

        static void DisplayMenu()
        {
            Console.WriteLine("┌─────────────────────────────────────────────┐");
            Console.WriteLine("│              MENU CHỨC NĂNG                 │");
            Console.WriteLine("├─────────────────────────────────────────────┤");
            Console.WriteLine("│ 1. Tạo câu lệnh CREATE TABLE từ C# Class    │");
            Console.WriteLine("│ 2. Tạo DTOs từ C# Class                     │");
            Console.WriteLine("│ 3. Tạo AutoMapper Profile từ C# Class       │");
            Console.WriteLine("│ 4. Tạo Service từ C# Class                  │");
            Console.WriteLine("│ 5. Tạo Controller từ C# Class               │");
            Console.WriteLine("│ 0. Thoát                                    │");
            Console.WriteLine("└─────────────────────────────────────────────┘");
            Console.WriteLine();
        }

        static void GenerateCreateTableSql()
        {
            Console.Clear();
            Console.WriteLine("=== TẠO CÂU LỆNH CREATE TABLE ===");
            Console.WriteLine();

            try
            {
                // Hiển thị hướng dẫn
                Console.WriteLine("Hướng dẫn:");
                Console.WriteLine("- Nhập đường dẫn đến file C# chứa class (ví dụ: C:\\MyProject\\Models\\User.cs)");
                Console.WriteLine("- Hoặc nhập tên class nếu nó có trong assembly hiện tại");
                Console.WriteLine();

                Console.WriteLine("Chọn phương thức:");
                Console.WriteLine("1. Nhập đường dẫn file C# (.cs)");
                Console.WriteLine("2. Nhập tên class trong assembly");
                Console.Write("Lựa chọn (1 hoặc 2): ");

                string? methodChoice = Console.ReadLine();
                Type? targetType = null;
                string? actualClassName = null;

                if (methodChoice == "1")
                {
                    Console.Write("Nhập đường dẫn file C#: ");
                    string? filePath = Console.ReadLine();

                    if (string.IsNullOrEmpty(filePath))
                    {
                        Console.WriteLine("Đường dẫn file không được để trống!");
                        return;
                    }

                    if (!File.Exists(filePath))
                    {
                        Console.WriteLine($"File không tồn tại: {filePath}");
                        return;
                    }

                    if (!filePath.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
                    {
                        Console.WriteLine("File phải có extension .cs");
                        return;
                    }

                    // Parse class from file
                    var classInfo = CSharpFileParser.ParseClassFromFile(filePath);
                    if (classInfo == null)
                    {
                        Console.WriteLine("Không thể phân tích class từ file này!");
                        return;
                    }

                    Console.WriteLine($"Đã tìm thấy class: {classInfo.Name}");
                    Console.WriteLine($"Namespace: {classInfo.Namespace}");
                    Console.WriteLine($"Số properties: {classInfo.Properties.Count}");

                    // Create dynamic type
                    targetType = DynamicTypeBuilder.CreateTypeFromClassInfo(classInfo);
                    actualClassName = classInfo.Name;
                }
                else if (methodChoice == "2")
                {
                    Console.Write("Nhập tên class: ");
                    string? className = Console.ReadLine();

                    if (string.IsNullOrEmpty(className))
                    {
                        Console.WriteLine("Tên class không được để trống!");
                        return;
                    }

                    // Tìm type từ tên class
                    targetType = FindTypeByName(className);
                    actualClassName = className;

                    if (targetType == null)
                    {
                        Console.WriteLine($"Không tìm thấy class '{className}'!");
                        Console.WriteLine("Vui lòng kiểm tra lại tên class và đảm bảo assembly đã được load.");
                        return;
                    }
                }
                else
                {
                    Console.WriteLine("Lựa chọn không hợp lệ!");
                    return;
                }

                Console.Write("Nhập tên bảng (để trống sẽ dùng tên class): ");
                string? tableName = Console.ReadLine();

                Console.Write("Nhập tên schema (mặc định: public): ");
                string? schemaName = Console.ReadLine();
                if (string.IsNullOrEmpty(schemaName))
                    schemaName = "public";

                Console.WriteLine();
                Console.WriteLine("Chọn naming convention cho columns:");
                Console.WriteLine("1. Giữ nguyên tên (CardName -> CardName)");
                Console.WriteLine("2. Chuyển sang snake_case (CardName -> card_name)");
                Console.Write("Lựa chọn (1 hoặc 2, mặc định: 1): ");
                string? namingChoice = Console.ReadLine();
                bool useSnakeCase = namingChoice == "2";

                // Generate SQL
                string sql = PostgresSqlGenerator.GenerateCreateTableSql(
                    targetType,
                    string.IsNullOrEmpty(tableName) ? null : tableName,
                    schemaName ?? "public",
                    useSnakeCase); Console.WriteLine();
                Console.WriteLine("=== KẾT QUẢ ===");
                Console.WriteLine();
                Console.WriteLine(sql);

                // Tùy chọn lưu file
                Console.WriteLine();
                Console.Write("Bạn có muốn lưu vào file? (y/n): ");
                string? saveChoice = Console.ReadLine()?.ToLower();

                if (saveChoice == "y" || saveChoice == "yes")
                {
                    SaveSqlToFile(sql, actualClassName ?? targetType.Name);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi: {ex.Message}");
                Console.WriteLine("Chi tiết lỗi:");
                Console.WriteLine(ex.ToString());
            }
        }

        static void GenerateDtos()
        {
            Console.Clear();
            Console.WriteLine("=== TẠO DTOs TỪ C# CLASS ===");
            Console.WriteLine();

            try
            {
                // Bước 1: Nhập đường dẫn đến class
                Console.WriteLine("Bước 1: Chọn source class");
                Console.Write("Nhập đường dẫn file C# chứa class: ");
                string? sourceFilePath = Console.ReadLine();

                if (string.IsNullOrEmpty(sourceFilePath))
                {
                    Console.WriteLine("Đường dẫn file không được để trống!");
                    return;
                }

                if (!File.Exists(sourceFilePath))
                {
                    Console.WriteLine($"File không tồn tại: {sourceFilePath}");
                    return;
                }

                if (!sourceFilePath.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("File phải có extension .cs");
                    return;
                }

                // Parse class from file
                var classInfo = CSharpFileParser.ParseClassFromFile(sourceFilePath);
                if (classInfo == null)
                {
                    Console.WriteLine("Không thể phân tích class từ file này!");
                    return;
                }

                Console.WriteLine($"✓ Đã tìm thấy class: {classInfo.Name}");
                Console.WriteLine($"  Namespace: {classInfo.Namespace}");
                Console.WriteLine($"  Số properties: {classInfo.Properties.Count}");
                Console.WriteLine();

                // Bước 2: Nhập đường dẫn thư mục lưu DTOs
                Console.WriteLine("Bước 2: Chọn thư mục đích");
                Console.Write("Nhập đường dẫn thư mục để lưu DTOs: ");
                string? outputDirectory = Console.ReadLine();

                if (string.IsNullOrEmpty(outputDirectory))
                {
                    Console.WriteLine("Đường dẫn thư mục không được để trống!");
                    return;
                }

                // Bước 3: Nhập namespace cho DTOs
                Console.WriteLine();
                Console.WriteLine("Bước 3: Cấu hình namespace");
                Console.Write($"Nhập namespace cho DTOs (mặc định: {classInfo.Namespace}.Dtos): ");
                string? dtoNamespace = Console.ReadLine();

                if (string.IsNullOrEmpty(dtoNamespace))
                {
                    dtoNamespace = $"{classInfo.Namespace}.Dtos";
                }

                Console.WriteLine();
                Console.WriteLine("Bước 4: Tạo DTOs...");
                Console.WriteLine();

                // Bước 4: Tạo 5 DTOs
                DtoGenerator.GenerateAllDtos(classInfo, outputDirectory, dtoNamespace);

                Console.WriteLine();
                Console.WriteLine("=== HOÀN THÀNH ===");
                Console.WriteLine($"Đã tạo thành công 5 DTOs cho class {classInfo.Name}");
                Console.WriteLine($"Thư mức lưu: {outputDirectory}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi: {ex.Message}");
                Console.WriteLine("Chi tiết lỗi:");
                Console.WriteLine(ex.ToString());
            }
        }

        static void GenerateProfile()
        {
            Console.Clear();
            Console.WriteLine("=== TẠO AUTOMAPPER PROFILE TỪ C# CLASS ===");
            Console.WriteLine();

            try
            {
                // Bước 1: Nhập đường dẫn đến class
                Console.WriteLine("Bước 1: Chọn source class");
                Console.Write("Nhập đường dẫn file C# chứa class: ");
                string? sourceFilePath = Console.ReadLine();

                if (string.IsNullOrEmpty(sourceFilePath))
                {
                    Console.WriteLine("Đường dẫn file không được để trống!");
                    return;
                }

                if (!File.Exists(sourceFilePath))
                {
                    Console.WriteLine($"File không tồn tại: {sourceFilePath}");
                    return;
                }

                if (!sourceFilePath.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("File phải có extension .cs");
                    return;
                }

                // Parse class from file
                var classInfo = CSharpFileParser.ParseClassFromFile(sourceFilePath);
                if (classInfo == null)
                {
                    Console.WriteLine("Không thể phân tích class từ file này!");
                    return;
                }

                Console.WriteLine($"✓ Đã tìm thấy class: {classInfo.Name}");
                Console.WriteLine($"  Namespace: {classInfo.Namespace}");
                Console.WriteLine($"  Số properties: {classInfo.Properties.Count}");
                Console.WriteLine();

                // Bước 2: Nhập đường dẫn thư mục lưu Profile
                Console.WriteLine("Bước 2: Chọn thư mục đích");
                Console.Write("Nhập đường dẫn thư mục để lưu Profile: ");
                string? outputDirectory = Console.ReadLine();

                if (string.IsNullOrEmpty(outputDirectory))
                {
                    Console.WriteLine("Đường dẫn thư mục không được để trống!");
                    return;
                }

                // Bước 3: Cấu hình namespaces
                Console.WriteLine();
                Console.WriteLine("Bước 3: Cấu hình namespaces");

                Console.Write("Nhập namespace cho Profile (ví dụ: EPS.Service.Profiles): ");
                string? profileNamespace = Console.ReadLine();
                if (string.IsNullOrEmpty(profileNamespace))
                {
                    profileNamespace = $"{classInfo.Namespace}.Profiles";
                }

                Console.Write("Nhập namespace của Entity (ví dụ: EPS.Data.Entities): ");
                string? entityNamespace = Console.ReadLine();
                if (string.IsNullOrEmpty(entityNamespace))
                {
                    entityNamespace = classInfo.Namespace;
                }

                Console.Write("Nhập namespace của DTOs (ví dụ: EPS.Service.Dtos): ");
                string? dtoNamespace = Console.ReadLine();
                if (string.IsNullOrEmpty(dtoNamespace))
                {
                    dtoNamespace = $"{classInfo.Namespace}.Dtos";
                }

                Console.WriteLine();
                Console.WriteLine("Chọn kiểu Profile:");
                Console.WriteLine("1. Profile cơ bản (chỉ mapping đơn giản)");
                Console.WriteLine("2. Profile nâng cao (có custom mappings)");
                Console.Write("Lựa chọn (1 hoặc 2, mặc định: 1): ");
                string? profileTypeChoice = Console.ReadLine();
                bool useAdvancedProfile = profileTypeChoice == "2";

                Console.WriteLine();
                Console.WriteLine("Bước 4: Tạo AutoMapper Profile...");
                Console.WriteLine();

                // Bước 4: Tạo Profile
                if (useAdvancedProfile)
                {
                    ProfileGenerator.GenerateProfileWithCustomMappings(classInfo, outputDirectory, profileNamespace, entityNamespace, dtoNamespace);
                }
                else
                {
                    ProfileGenerator.GenerateProfile(classInfo, outputDirectory, profileNamespace, entityNamespace, dtoNamespace);
                }

                Console.WriteLine();
                Console.WriteLine("=== HOÀN THÀNH ===");
                Console.WriteLine($"Đã tạo thành công AutoMapper Profile cho class {classInfo.Name}");
                Console.WriteLine($"Thư mục lưu: {outputDirectory}");
                Console.WriteLine();
                Console.WriteLine("Profile bao gồm:");
                Console.WriteLine($"  - {classInfo.Name.Replace("SMF_", "")}DtoToEntity: Mapping từ DTOs sang Entity");
                Console.WriteLine($"  - {classInfo.Name.Replace("SMF_", "")}EntityToDto: Mapping từ Entity sang DTOs");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi: {ex.Message}");
                Console.WriteLine("Chi tiết lỗi:");
                Console.WriteLine(ex.ToString());
            }
        }

        static void GenerateService()
        {
            Console.Clear();
            Console.WriteLine("=== TẠO SERVICE TỪ C# CLASS ===");
            Console.WriteLine();

            try
            {
                // Bước 1: Nhập đường dẫn đến class
                Console.WriteLine("Bước 1: Chọn source class");
                Console.Write("Nhập đường dẫn file C# chứa class: ");
                string? sourceFilePath = Console.ReadLine();

                if (string.IsNullOrEmpty(sourceFilePath))
                {
                    Console.WriteLine("Đường dẫn file không được để trống!");
                    return;
                }

                if (!File.Exists(sourceFilePath))
                {
                    Console.WriteLine($"File không tồn tại: {sourceFilePath}");
                    return;
                }

                if (!sourceFilePath.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("File phải có extension .cs");
                    return;
                }

                // Parse class from file
                var classInfo = CSharpFileParser.ParseClassFromFile(sourceFilePath);
                if (classInfo == null)
                {
                    Console.WriteLine("Không thể phân tích class từ file này!");
                    return;
                }

                Console.WriteLine($"✓ Đã tìm thấy class: {classInfo.Name}");
                Console.WriteLine($"  Namespace: {classInfo.Namespace}");
                Console.WriteLine($"  Số properties: {classInfo.Properties.Count}");
                Console.WriteLine();

                // Bước 2: Nhập đường dẫn thư mục lưu Service
                Console.WriteLine("Bước 2: Chọn thư mục đích");
                Console.Write("Nhập đường dẫn thư mục để lưu Service: ");
                string? outputDirectory = Console.ReadLine();

                if (string.IsNullOrEmpty(outputDirectory))
                {
                    Console.WriteLine("Đường dẫn thư mục không được để trống!");
                    return;
                }

                // Bước 3: Cấu hình namespaces
                Console.WriteLine();
                Console.WriteLine("Bước 3: Cấu hình namespaces");

                Console.Write("Nhập namespace cho Service (ví dụ: EPS.Service): ");
                string? serviceNamespace = Console.ReadLine();
                if (string.IsNullOrEmpty(serviceNamespace))
                {
                    serviceNamespace = $"{classInfo.Namespace}.Service";
                }

                Console.Write("Nhập namespace của Entity (ví dụ: EPS.Data.Entities): ");
                string? entityNamespace = Console.ReadLine();
                if (string.IsNullOrEmpty(entityNamespace))
                {
                    entityNamespace = classInfo.Namespace;
                }

                Console.Write("Nhập namespace của DTOs (ví dụ: EPS.Service.Dtos): ");
                string? dtoNamespace = Console.ReadLine();
                if (string.IsNullOrEmpty(dtoNamespace))
                {
                    dtoNamespace = $"{classInfo.Namespace}.Dtos";
                }

                Console.Write("Nhập namespace của Data (ví dụ: EPS.Data): ");
                string? dataNamespace = Console.ReadLine();
                if (string.IsNullOrEmpty(dataNamespace))
                {
                    dataNamespace = $"{classInfo.Namespace}.Data";
                }

                Console.WriteLine();
                Console.WriteLine("Chọn kiểu Service:");
                Console.WriteLine("1. Service cơ bản (chỉ class Service)");
                Console.WriteLine("2. Service với Interface (Interface + Implementation)");
                Console.Write("Lựa chọn (1 hoặc 2, mặc định: 1): ");
                string? serviceTypeChoice = Console.ReadLine();
                bool useInterface = serviceTypeChoice == "2";

                Console.WriteLine();
                Console.WriteLine("Bước 4: Tạo Service...");
                Console.WriteLine();

                // Bước 4: Tạo Service
                if (useInterface)
                {
                    ServiceGenerator.GenerateServiceWithInterface(classInfo, outputDirectory, serviceNamespace, entityNamespace, dtoNamespace, dataNamespace);
                }
                else
                {
                    ServiceGenerator.GenerateService(classInfo, outputDirectory, serviceNamespace, entityNamespace, dtoNamespace, dataNamespace);
                }

                Console.WriteLine();
                Console.WriteLine("=== HOÀN THÀNH ===");
                Console.WriteLine($"Đã tạo thành công Service cho class {classInfo.Name}");
                Console.WriteLine($"Thư mục lưu: {outputDirectory}");
                Console.WriteLine();

                var baseName = classInfo.Name.Replace("SMF_", "");
                if (useInterface)
                {
                    Console.WriteLine("Service bao gồm:");
                    Console.WriteLine($"  - I{baseName}Service.cs: Interface định nghĩa các method");
                    Console.WriteLine($"  - {baseName}Service.cs: Implementation của interface");
                }
                else
                {
                    Console.WriteLine($"Service: {baseName}Service.cs");
                }

                Console.WriteLine();
                Console.WriteLine("Các method được tạo:");
                Console.WriteLine("  ✓ CRUD Operations (GetAll, GetById, Create, Update, Delete)");
                Console.WriteLine("  ✓ Paging support");
                Console.WriteLine("  ✓ Soft delete");
                Console.WriteLine("  ✓ Validation methods");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi: {ex.Message}");
                Console.WriteLine("Chi tiết lỗi:");
                Console.WriteLine(ex.ToString());
            }
        }

        static void GenerateController()
        {
            Console.Clear();
            Console.WriteLine("=== TẠO CONTROLLER TỪ C# CLASS ===");
            Console.WriteLine();

            try
            {
                // Bước 1: Nhập đường dẫn đến class
                Console.WriteLine("Bước 1: Chọn source class");
                Console.Write("Nhập đường dẫn file C# chứa class: ");
                string? sourceFilePath = Console.ReadLine();

                if (string.IsNullOrEmpty(sourceFilePath))
                {
                    Console.WriteLine("Đường dẫn file không được để trống!");
                    return;
                }

                if (!File.Exists(sourceFilePath))
                {
                    Console.WriteLine($"File không tồn tại: {sourceFilePath}");
                    return;
                }

                if (!sourceFilePath.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("File phải có extension .cs");
                    return;
                }

                // Parse class from file
                var classInfo = CSharpFileParser.ParseClassFromFile(sourceFilePath);
                if (classInfo == null)
                {
                    Console.WriteLine("Không thể phân tích class từ file này!");
                    return;
                }

                Console.WriteLine($"✓ Đã tìm thấy class: {classInfo.Name}");
                Console.WriteLine($"  Namespace: {classInfo.Namespace}");
                Console.WriteLine($"  Số properties: {classInfo.Properties.Count}");
                Console.WriteLine();

                // Bước 2: Nhập đường dẫn thư mục lưu Controller
                Console.WriteLine("Bước 2: Chọn thư mục đích");
                Console.Write("Nhập đường dẫn thư mục để lưu Controller: ");
                string? outputDirectory = Console.ReadLine();

                if (string.IsNullOrEmpty(outputDirectory))
                {
                    Console.WriteLine("Đường dẫn thư mục không được để trống!");
                    return;
                }

                // Bước 3: Cấu hình namespaces
                Console.WriteLine();
                Console.WriteLine("Bước 3: Cấu hình namespaces");

                Console.Write("Nhập namespace cho Controller (ví dụ: EPS.API.Controllers): ");
                string? controllerNamespace = Console.ReadLine();
                if (string.IsNullOrEmpty(controllerNamespace))
                {
                    controllerNamespace = $"{classInfo.Namespace}.Controllers";
                }

                Console.Write("Nhập namespace của Service (ví dụ: EPS.Service): ");
                string? serviceNamespace = Console.ReadLine();
                if (string.IsNullOrEmpty(serviceNamespace))
                {
                    serviceNamespace = $"{classInfo.Namespace}.Service";
                }

                Console.Write("Nhập namespace của DTOs (ví dụ: EPS.Service.Dtos): ");
                string? dtoNamespace = Console.ReadLine();
                if (string.IsNullOrEmpty(dtoNamespace))
                {
                    dtoNamespace = $"{classInfo.Namespace}.Dtos";
                }

                Console.WriteLine();
                Console.WriteLine("Bước 4: Tạo Controller...");
                Console.WriteLine();

                // Bước 4: Tạo Controller
                ControllerGenerator.GenerateController(classInfo, outputDirectory, controllerNamespace, serviceNamespace, dtoNamespace);

                Console.WriteLine();
                Console.WriteLine("=== HOÀN THÀNH ===");
                Console.WriteLine($"Đã tạo thành công Controller cho class {classInfo.Name}");
                Console.WriteLine($"Thư mục lưu: {outputDirectory}");
                Console.WriteLine();

                var baseName = classInfo.Name.Replace("SMF_", "");
                Console.WriteLine($"Controller: {baseName}Controller.cs");
                Console.WriteLine();
                Console.WriteLine("Các action được tạo:");
                Console.WriteLine("  ✓ GET /api/{routeName} - GetAll với paging support");
                Console.WriteLine("  ✓ GET /api/{routeName}/{id} - GetById");
                Console.WriteLine("  ✓ POST /api/{routeName} - Create với validation");
                Console.WriteLine("  ✓ PUT /api/{routeName}/{id} - Update với validation");
                Console.WriteLine("  ✓ DELETE /api/{routeName}/{id} - Soft delete");
                Console.WriteLine();
                Console.WriteLine("Tính năng bao gồm:");
                Console.WriteLine("  ✓ Authorization với CustomAuthorize");
                Console.WriteLine("  ✓ Audit logging cho CUD operations");
                Console.WriteLine("  ✓ Response pattern chuẩn với ResponseMessage");
                Console.WriteLine("  ✓ Exception handling");
                Console.WriteLine("  ✓ Validation logic tự động");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi: {ex.Message}");
                Console.WriteLine("Chi tiết lỗi:");
                Console.WriteLine(ex.ToString());
            }
        }

        static Type? FindTypeByName(string typeName)
        {
            // Tìm trong assembly hiện tại
            var currentAssembly = Assembly.GetExecutingAssembly();
            var type = currentAssembly.GetType(typeName);

            if (type != null)
                return type;

            // Tìm trong tất cả assemblies đã load
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    type = assembly.GetType(typeName);
                    if (type != null)
                        return type;

                    // Tìm với tên ngắn
                    var types = assembly.GetTypes().Where(t => t.Name == typeName || t.FullName == typeName);
                    if (types.Any())
                        return types.First();
                }
                catch
                {
                    // Ignore assembly loading errors
                    continue;
                }
            }

            return null;
        }

        static void SaveSqlToFile(string sql, string className)
        {
            try
            {
                string fileName = $"CreateTable_{className}_{DateTime.Now:yyyyMMdd_HHmmss}.sql";
                string filePath = Path.Combine(Environment.CurrentDirectory, fileName);

                File.WriteAllText(filePath, sql);
                Console.WriteLine($"Đã lưu file: {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi lưu file: {ex.Message}");
            }
        }
    }
}
