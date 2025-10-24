using AtinTool.Helper;
using System.Reflection;

namespace AtinTool
{
    internal class Program
    {
        // Global variables to store class information
        private static string? _globalClassPath = null;
        private static CSharpFileParser.ClassInfo? _globalClassInfo = null;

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
                // Setup global class path for command line mode
                if (!SetupGlobalClassPath())
                {
                    Console.WriteLine("Không thể tiếp tục mà không có class path hợp lệ.");
                    return;
                }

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
            Console.WriteLine("  atin 6  - 🚀 Tạo tất cả (chức năng 1-5 cùng lúc)");
            Console.WriteLine();
            Console.WriteLine("Interactive Mode:");
            Console.WriteLine("  Trong interactive mode, bạn có thể:");
            Console.WriteLine("  - Nhập C để thay đổi class path bất kỳ lúc nào");
            Console.WriteLine("  - Xem thông tin class hiện tại trên menu");
            Console.WriteLine("  - Sử dụng một class cho tất cả các chức năng");
            Console.WriteLine();
            Console.WriteLine("Ví dụ:");
            Console.WriteLine("  atin 1               - Chạy chức năng tạo CREATE TABLE");
            Console.WriteLine("  atin 2               - Chạy chức năng tạo DTOs");
        }

        static void RunInteractiveMode()
        {
            // Nhập class path lần đầu tiên
            if (!SetupGlobalClassPath())
            {
                Console.WriteLine("Không thể tiếp tục mà không có class path hợp lệ.");
                return;
            }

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
                else if (choice == "c" || choice == "C")
                {
                    ChangeClassPath();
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

        static bool SetupGlobalClassPath()
        {
            Console.Clear();
            Console.WriteLine("=== THIẾT LẬP CLASS SOURCE ===");
            Console.WriteLine();
            Console.WriteLine("Nhập đường dẫn đến file C# chứa class sẽ được sử dụng cho tất cả chức năng:");
            Console.WriteLine("Ví dụ: C:\\MyProject\\Models\\User.cs");
            Console.WriteLine();

            return ProcessClassPathInput();
        }

        static void ChangeClassPath()
        {
            Console.Clear();
            Console.WriteLine("=== THAY ĐỔI CLASS SOURCE ===");
            Console.WriteLine();

            if (_globalClassInfo != null)
            {
                Console.WriteLine("📋 THÔNG TIN CLASS HIỆN TẠI:");
                Console.WriteLine($"📁 File: {Path.GetFileName(_globalClassPath ?? "")}");
                Console.WriteLine($"🏷️  Class: {_globalClassInfo.Name}");
                Console.WriteLine($"📦 Namespace: {_globalClassInfo.Namespace}");
                Console.WriteLine($"🔢 Properties: {_globalClassInfo.Properties.Count}");
                Console.WriteLine();
            }

            Console.WriteLine("Nhập đường dẫn đến file C# mới:");
            Console.WriteLine("Ví dụ: C:\\MyProject\\Models\\Product.cs");
            Console.WriteLine();

            if (ProcessClassPathInput())
            {
                Console.WriteLine("✅ Đã thay đổi class thành công!");
            }
            else
            {
                Console.WriteLine("❌ Giữ nguyên class cũ.");
            }

            Console.WriteLine();
            Console.WriteLine("Nhấn phím bất kỳ để tiếp tục...");
            Console.ReadKey();
            Console.Clear();
        }

        static bool ProcessClassPathInput()
        {
            while (true)
            {
                Console.Write("Đường dẫn file C#: ");
                string? inputPath = Console.ReadLine();
                if (string.IsNullOrEmpty(inputPath))
                {
                    Console.WriteLine("❌ Đường dẫn không được để trống!");
                    continue;
                }

                if (!File.Exists(inputPath))
                {
                    Console.WriteLine("❌ File không tồn tại!");
                    Console.Write("Thử lại? (y/n): ");
                    if (Console.ReadLine()?.ToLower() != "y")
                        return false;
                    continue;
                }

                if (!inputPath.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("❌ File phải có extension .cs!");
                    continue;
                }

                // Parse class from file
                try
                {
                    var classInfo = CSharpFileParser.ParseClassFromFile(inputPath);
                    if (classInfo == null)
                    {
                        Console.WriteLine("❌ Không thể phân tích class từ file này!");
                        Console.Write("Thử lại? (y/n): ");
                        if (Console.ReadLine()?.ToLower() != "y")
                            return false;
                        continue;
                    }

                    // Lưu thông tin global
                    _globalClassPath = inputPath;
                    _globalClassInfo = classInfo;

                    Console.WriteLine();
                    Console.WriteLine("✅ THIẾT LẬP THÀNH CÔNG!");
                    Console.WriteLine($"📁 File: {Path.GetFileName(inputPath)}");
                    Console.WriteLine($"🏷️  Class: {classInfo.Name}");
                    Console.WriteLine($"📦 Namespace: {classInfo.Namespace}");
                    Console.WriteLine($"🔢 Properties: {classInfo.Properties.Count}");
                    Console.WriteLine();
                    Console.WriteLine("Class này sẽ được sử dụng cho tất cả chức năng từ 1-5.");

                    Console.WriteLine();
                    Console.WriteLine("Nhấn phím bất kỳ để tiếp tục...");
                    Console.ReadKey();
                    Console.Clear();

                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"❌ Lỗi khi đọc file: {ex.Message}");
                    Console.Write("Thử lại? (y/n): ");
                    if (Console.ReadLine()?.ToLower() != "y")
                        return false;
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
                case "6":
                    GenerateAllInOne();
                    break;
                default:
                    Console.WriteLine("Lựa chọn không hợp lệ. Vui lòng thử lại.");
                    break;
            }
        }

        static void DisplayMenu()
        {
            // Hiển thị thông tin class hiện tại
            if (_globalClassInfo != null)
            {
                string className = TruncateString(_globalClassInfo.Name, 30);
                string fileName = TruncateString(Path.GetFileName(_globalClassPath ?? ""), 31);
                string namespaceName = TruncateString(_globalClassInfo.Namespace, 25);
                string propCount = _globalClassInfo.Properties.Count.ToString();

                Console.WriteLine("┌─────────────────────────────────────────────┐");
                Console.WriteLine("│              CLASS HIỆN TẠI                 │");
                Console.WriteLine("├─────────────────────────────────────────────┤");
                Console.WriteLine($"│ 📁 Class: {className.PadRight(30)} │");
                Console.WriteLine($"│ 📂 File: {fileName.PadRight(31)} │");
                Console.WriteLine($"│ 📦 Namespace: {namespaceName.PadRight(25)} │");
                Console.WriteLine($"│ 🔢 Properties: {propCount.PadRight(24)} │");
                Console.WriteLine("└─────────────────────────────────────────────┘");
                Console.WriteLine();
            }

            Console.WriteLine("┌─────────────────────────────────────────────┐");
            Console.WriteLine("│              MENU CHỨC NĂNG                 │");
            Console.WriteLine("├─────────────────────────────────────────────┤");
            Console.WriteLine("│ 1. Tạo câu lệnh CREATE TABLE từ C# Class    │");
            Console.WriteLine("│ 2. Tạo DTOs từ C# Class                     │");
            Console.WriteLine("│ 3. Tạo AutoMapper Profile từ C# Class       │");
            Console.WriteLine("│ 4. Tạo Service từ C# Class                  │");
            Console.WriteLine("│ 5. Tạo Controller từ C# Class               │");
            Console.WriteLine("├─────────────────────────────────────────────┤");
            Console.WriteLine("│ 6. 🚀 TẠO TẤT CẢ (Chức năng 1-5 cùng lúc)   │");
            Console.WriteLine("├─────────────────────────────────────────────┤");
            Console.WriteLine("│ C. Thay đổi Class (Change Class Path)       │");
            Console.WriteLine("│ 0. Thoát                                    │");
            Console.WriteLine("└─────────────────────────────────────────────┘");
            Console.WriteLine();
        }

        static string TruncateString(string input, int maxLength)
        {
            if (string.IsNullOrEmpty(input))
                return "";

            if (input.Length <= maxLength)
                return input;

            return input.Substring(0, maxLength - 3) + "...";
        }
        static void GenerateCreateTableSql()
        {
            Console.Clear();
            Console.WriteLine("=== TẠO CÂU LỆNH CREATE TABLE ===");
            Console.WriteLine();

            try
            {
                if (_globalClassInfo == null)
                {
                    Console.WriteLine("❌ Không có thông tin class. Vui lòng khởi động lại ứng dụng.");
                    return;
                }

                DisplayCurrentClassInfo();
                Console.WriteLine();

                // Create dynamic type from global class info
                var targetType = DynamicTypeBuilder.CreateTypeFromClassInfo(_globalClassInfo);
                if (targetType == null)
                {
                    Console.WriteLine("❌ Không thể tạo type từ class info!");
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
                    string.IsNullOrEmpty(tableName) ? "" : tableName,
                    schemaName ?? "public",
                    useSnakeCase);

                Console.WriteLine();
                Console.WriteLine("=== KẾT QUẢ ===");
                Console.WriteLine();
                Console.WriteLine(sql);

                // Tùy chọn lưu file
                Console.WriteLine();
                Console.Write("Bạn có muốn lưu vào file? (y/n): ");
                string? saveChoice = Console.ReadLine()?.ToLower();

                if (saveChoice == "y" || saveChoice == "yes")
                {
                    SaveSqlToFile(sql, _globalClassInfo.Name);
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
                if (_globalClassInfo == null)
                {
                    Console.WriteLine("❌ Không có thông tin class. Vui lòng khởi động lại ứng dụng.");
                    return;
                }

                DisplayCurrentClassInfo();
                Console.WriteLine();

                // Bước 1: Nhập đường dẫn thư mục lưu DTOs
                Console.WriteLine("Bước 1: Chọn thư mục đích");
                Console.Write("Nhập đường dẫn thư mục để lưu DTOs: ");
                string? outputDirectory = Console.ReadLine();

                if (string.IsNullOrEmpty(outputDirectory))
                {
                    Console.WriteLine("Đường dẫn thư mục không được để trống!");
                    return;
                }

                // Bước 2: Nhập namespace cho DTOs
                Console.WriteLine();
                Console.WriteLine("Bước 2: Cấu hình namespace");
                Console.Write($"Nhập namespace cho DTOs (mặc định: {_globalClassInfo.Namespace}.Dtos): ");
                string? dtoNamespace = Console.ReadLine();

                if (string.IsNullOrEmpty(dtoNamespace))
                {
                    dtoNamespace = $"{_globalClassInfo.Namespace}.Dtos";
                }

                Console.WriteLine();
                Console.WriteLine("Bước 3: Tạo DTOs...");
                Console.WriteLine();

                // Bước 3: Tạo 5 DTOs
                DtoGenerator.GenerateAllDtos(_globalClassInfo, outputDirectory, dtoNamespace);

                Console.WriteLine();
                Console.WriteLine("=== HOÀN THÀNH ===");
                Console.WriteLine($"Đã tạo thành công 5 DTOs cho class {_globalClassInfo.Name}");
                Console.WriteLine($"Thư mục lưu: {outputDirectory}");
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
                if (_globalClassInfo == null)
                {
                    Console.WriteLine("❌ Không có thông tin class. Vui lòng khởi động lại ứng dụng.");
                    return;
                }

                DisplayCurrentClassInfo();
                Console.WriteLine();

                // Bước 1: Nhập đường dẫn thư mục lưu Profile
                Console.WriteLine("Bước 1: Chọn thư mục đích");
                Console.Write("Nhập đường dẫn thư mục để lưu Profile: ");
                string? outputDirectory = Console.ReadLine();

                if (string.IsNullOrEmpty(outputDirectory))
                {
                    Console.WriteLine("Đường dẫn thư mục không được để trống!");
                    return;
                }

                // Bước 2: Cấu hình namespaces
                Console.WriteLine();
                Console.WriteLine("Bước 2: Cấu hình namespaces");

                Console.Write("Nhập namespace cho Profile (ví dụ: EPS.Service.Profiles): ");
                string? profileNamespace = Console.ReadLine();
                if (string.IsNullOrEmpty(profileNamespace))
                {
                    profileNamespace = $"{_globalClassInfo.Namespace}.Profiles";
                }

                Console.Write("Nhập namespace của Entity (ví dụ: EPS.Data.Entities): ");
                string? entityNamespace = Console.ReadLine();
                if (string.IsNullOrEmpty(entityNamespace))
                {
                    entityNamespace = _globalClassInfo.Namespace;
                }

                Console.Write("Nhập namespace của DTOs (ví dụ: EPS.Service.Dtos): ");
                string? dtoNamespace = Console.ReadLine();
                if (string.IsNullOrEmpty(dtoNamespace))
                {
                    dtoNamespace = $"{_globalClassInfo.Namespace}.Dtos";
                }

                Console.WriteLine();
                Console.WriteLine("Chọn kiểu Profile:");
                Console.WriteLine("1. Profile cơ bản (chỉ mapping đơn giản)");
                Console.WriteLine("2. Profile nâng cao (có custom mappings)");
                Console.Write("Lựa chọn (1 hoặc 2, mặc định: 1): ");
                string? profileTypeChoice = Console.ReadLine();
                bool useAdvancedProfile = profileTypeChoice == "2";

                Console.WriteLine();
                Console.WriteLine("Bước 3: Tạo AutoMapper Profile...");
                Console.WriteLine();

                // Bước 3: Tạo Profile
                if (useAdvancedProfile)
                {
                    ProfileGenerator.GenerateProfileWithCustomMappings(_globalClassInfo, outputDirectory, profileNamespace, entityNamespace, dtoNamespace);
                }
                else
                {
                    ProfileGenerator.GenerateProfile(_globalClassInfo, outputDirectory, profileNamespace, entityNamespace, dtoNamespace);
                }

                Console.WriteLine();
                Console.WriteLine("=== HOÀN THÀNH ===");
                Console.WriteLine($"Đã tạo thành công AutoMapper Profile cho class {_globalClassInfo.Name}");
                Console.WriteLine($"Thư mục lưu: {outputDirectory}");
                Console.WriteLine();
                Console.WriteLine("Profile bao gồm:");
                Console.WriteLine($"  - {_globalClassInfo.Name.Replace("SMF_", "")}DtoToEntity: Mapping từ DTOs sang Entity");
                Console.WriteLine($"  - {_globalClassInfo.Name.Replace("SMF_", "")}EntityToDto: Mapping từ Entity sang DTOs");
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
                if (_globalClassInfo == null)
                {
                    Console.WriteLine("❌ Không có thông tin class. Vui lòng khởi động lại ứng dụng.");
                    return;
                }

                DisplayCurrentClassInfo();
                Console.WriteLine();

                // Bước 1: Nhập đường dẫn thư mục lưu Service
                Console.WriteLine("Bước 1: Chọn thư mục đích");
                Console.Write("Nhập đường dẫn thư mục để lưu Service: ");
                string? outputDirectory = Console.ReadLine();

                if (string.IsNullOrEmpty(outputDirectory))
                {
                    Console.WriteLine("Đường dẫn thư mục không được để trống!");
                    return;
                }

                // Bước 2: Cấu hình namespaces
                Console.WriteLine();
                Console.WriteLine("Bước 2: Cấu hình namespaces");

                Console.Write("Nhập namespace cho Service (ví dụ: EPS.Service): ");
                string? serviceNamespace = Console.ReadLine();
                if (string.IsNullOrEmpty(serviceNamespace))
                {
                    serviceNamespace = $"{_globalClassInfo.Namespace}.Service";
                }

                Console.Write("Nhập namespace của Entity (ví dụ: EPS.Data.Entities): ");
                string? entityNamespace = Console.ReadLine();
                if (string.IsNullOrEmpty(entityNamespace))
                {
                    entityNamespace = _globalClassInfo.Namespace;
                }

                Console.Write("Nhập namespace của DTOs (ví dụ: EPS.Service.Dtos): ");
                string? dtoNamespace = Console.ReadLine();
                if (string.IsNullOrEmpty(dtoNamespace))
                {
                    dtoNamespace = $"{_globalClassInfo.Namespace}.Dtos";
                }

                Console.Write("Nhập namespace của Data (ví dụ: EPS.Data): ");
                string? dataNamespace = Console.ReadLine();
                if (string.IsNullOrEmpty(dataNamespace))
                {
                    dataNamespace = $"{_globalClassInfo.Namespace}.Data";
                }

                Console.WriteLine();
                Console.WriteLine("Chọn kiểu Service:");
                Console.WriteLine("1. Service cơ bản (chỉ class Service)");
                Console.WriteLine("2. Service với Interface (Interface + Implementation)");
                Console.Write("Lựa chọn (1 hoặc 2, mặc định: 1): ");
                string? serviceTypeChoice = Console.ReadLine();
                bool useInterface = serviceTypeChoice == "2";

                Console.WriteLine();
                Console.WriteLine("Bước 3: Tạo Service...");
                Console.WriteLine();

                // Bước 3: Tạo Service
                if (useInterface)
                {
                    ServiceGenerator.GenerateServiceWithInterface(_globalClassInfo, outputDirectory, serviceNamespace, entityNamespace, dtoNamespace, dataNamespace);
                }
                else
                {
                    ServiceGenerator.GenerateService(_globalClassInfo, outputDirectory, serviceNamespace, entityNamespace, dtoNamespace, dataNamespace);
                }

                Console.WriteLine();
                Console.WriteLine("=== HOÀN THÀNH ===");
                Console.WriteLine($"Đã tạo thành công Service cho class {_globalClassInfo.Name}");
                Console.WriteLine($"Thư mục lưu: {outputDirectory}");
                Console.WriteLine();

                var baseName = _globalClassInfo.Name.Replace("SMF_", "");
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
                if (_globalClassInfo == null)
                {
                    Console.WriteLine("❌ Không có thông tin class. Vui lòng khởi động lại ứng dụng.");
                    return;
                }

                DisplayCurrentClassInfo();
                Console.WriteLine();

                // Bước 1: Nhập đường dẫn thư mục lưu Controller
                Console.WriteLine("Bước 1: Chọn thư mục đích");
                Console.Write("Nhập đường dẫn thư mục để lưu Controller: ");
                string? outputDirectory = Console.ReadLine();

                if (string.IsNullOrEmpty(outputDirectory))
                {
                    Console.WriteLine("Đường dẫn thư mục không được để trống!");
                    return;
                }

                // Bước 2: Cấu hình namespaces
                Console.WriteLine();
                Console.WriteLine("Bước 2: Cấu hình namespaces");

                Console.Write("Nhập namespace cho Controller (ví dụ: EPS.API.Controllers): ");
                string? controllerNamespace = Console.ReadLine();
                if (string.IsNullOrEmpty(controllerNamespace))
                {
                    controllerNamespace = $"{_globalClassInfo.Namespace}.Controllers";
                }

                Console.Write("Nhập namespace của Service (ví dụ: EPS.Service): ");
                string? serviceNamespace = Console.ReadLine();
                if (string.IsNullOrEmpty(serviceNamespace))
                {
                    serviceNamespace = $"{_globalClassInfo.Namespace}.Service";
                }

                Console.Write("Nhập namespace của DTOs (ví dụ: EPS.Service.Dtos): ");
                string? dtoNamespace = Console.ReadLine();
                if (string.IsNullOrEmpty(dtoNamespace))
                {
                    dtoNamespace = $"{_globalClassInfo.Namespace}.Dtos";
                }

                Console.WriteLine();
                Console.WriteLine("Bước 3: Tạo Controller...");
                Console.WriteLine();

                // Bước 3: Tạo Controller
                ControllerGenerator.GenerateController(_globalClassInfo, outputDirectory, controllerNamespace, serviceNamespace, dtoNamespace);

                Console.WriteLine();
                Console.WriteLine("=== HOÀN THÀNH ===");
                Console.WriteLine($"Đã tạo thành công Controller cho class {_globalClassInfo.Name}");
                Console.WriteLine($"Thư mục lưu: {outputDirectory}");
                Console.WriteLine();

                var baseName = _globalClassInfo.Name.Replace("SMF_", "");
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

        static void DisplayCurrentClassInfo()
        {
            if (_globalClassInfo != null)
            {
                Console.WriteLine($"📁 Sử dụng class: {_globalClassInfo.Name} (📂 {Path.GetFileName(_globalClassPath ?? "")})");
            }
        }

        static void GenerateAllInOne()
        {
            Console.Clear();
            Console.WriteLine("=== 🚀 TẠO TẤT CẢ - FULL STACK GENERATOR ===");
            Console.WriteLine();

            try
            {
                if (_globalClassInfo == null)
                {
                    Console.WriteLine("❌ Không có thông tin class. Vui lòng khởi động lại ứng dụng.");
                    return;
                }

                DisplayCurrentClassInfo();
                Console.WriteLine();
                Console.WriteLine("🎯 Chức năng này sẽ tạo tất cả các file cần thiết cho Full Stack Development:");
                Console.WriteLine("   1️⃣ CREATE TABLE SQL Script");
                Console.WriteLine("   2️⃣ DTOs (5 files: Create, Update, Detail, Grid, GridPaging)");
                Console.WriteLine("   3️⃣ AutoMapper Profile");
                Console.WriteLine("   4️⃣ Service Layer");
                Console.WriteLine("   5️⃣ API Controller");
                Console.WriteLine();

                // Bước 1: Cấu hình thư mục gốc
                Console.WriteLine("📂 BƯỚC 1: Thiết lập thư mục dự án");
                Console.Write("Nhập đường dẫn thư mục gốc của dự án: ");
                string? projectRoot = Console.ReadLine();

                if (string.IsNullOrEmpty(projectRoot))
                {
                    Console.WriteLine("❌ Đường dẫn thư mục không được để trống!");
                    return;
                }

                if (!Directory.Exists(projectRoot))
                {
                    Console.WriteLine("❌ Thư mục không tồn tại!");
                    Console.Write("Bạn có muốn tạo thư mục này? (y/n): ");
                    if (Console.ReadLine()?.ToLower() == "y")
                    {
                        Directory.CreateDirectory(projectRoot);
                        Console.WriteLine("✅ Đã tạo thư mục thành công!");
                    }
                    else
                    {
                        return;
                    }
                }

                // Bước 2: Cấu hình namespaces
                Console.WriteLine();
                Console.WriteLine("📦 BƯỚC 2: Cấu hình Namespaces");

                Console.Write($"Base namespace (mặc định: {_globalClassInfo.Namespace}): ");
                string? baseNamespace = Console.ReadLine();
                if (string.IsNullOrEmpty(baseNamespace))
                    baseNamespace = _globalClassInfo.Namespace;

                string entityNamespace = baseNamespace;
                string dtoNamespace = $"{baseNamespace}.Dtos";
                string profileNamespace = $"{baseNamespace}.Profiles";
                string serviceNamespace = $"{baseNamespace}.Services";
                string controllerNamespace = $"{baseNamespace}.Controllers";
                string dataNamespace = $"{baseNamespace}.Data";

                Console.WriteLine($"   📋 Entity: {entityNamespace}");
                Console.WriteLine($"   📋 DTOs: {dtoNamespace}");
                Console.WriteLine($"   📋 Profiles: {profileNamespace}");
                Console.WriteLine($"   📋 Services: {serviceNamespace}");
                Console.WriteLine($"   📋 Controllers: {controllerNamespace}");
                Console.WriteLine($"   📋 Data: {dataNamespace}");

                // Bước 3: Cấu hình SQL
                Console.WriteLine();
                Console.WriteLine("🗃️ BƯỚC 3: Cấu hình SQL");
                Console.Write("Schema name (mặc định: public): ");
                string? schemaName = Console.ReadLine();
                if (string.IsNullOrEmpty(schemaName))
                    schemaName = "public";

                Console.WriteLine("Chọn naming convention:");
                Console.WriteLine("1. PascalCase (CardName -> \"CardName\")");
                Console.WriteLine("2. snake_case (CardName -> card_name)");
                Console.Write("Lựa chọn (1 hoặc 2, mặc định: 2): ");
                string? namingChoice = Console.ReadLine();
                bool useSnakeCase = namingChoice != "1";

                // Tạo structure thư mục
                var folders = new Dictionary<string, string>
                {
                    ["SQL"] = Path.Combine(projectRoot, "SQL"),
                    ["DTOs"] = Path.Combine(projectRoot, "DTOs"),
                    ["Profiles"] = Path.Combine(projectRoot, "Profiles"),
                    ["Services"] = Path.Combine(projectRoot, "Services"),
                    ["Controllers"] = Path.Combine(projectRoot, "Controllers")
                };

                Console.WriteLine();
                Console.WriteLine("📁 BƯỚC 4: Tạo cấu trúc thư mục...");
                foreach (var folder in folders)
                {
                    Directory.CreateDirectory(folder.Value);
                    Console.WriteLine($"   ✅ {folder.Key}: {folder.Value}");
                }

                Console.WriteLine();
                Console.WriteLine("⚡ BƯỚC 5: Bắt đầu generate files...");
                Console.WriteLine();

                // Progress tracking
                int currentStep = 1;
                int totalSteps = 5;

                // 1. Generate SQL
                Console.WriteLine($"[{currentStep}/{totalSteps}] 🗃️ Tạo CREATE TABLE SQL...");
                try
                {
                    var targetType = DynamicTypeBuilder.CreateTypeFromClassInfo(_globalClassInfo);
                    if (targetType != null)
                    {
                        string sql = PostgresSqlGenerator.GenerateCreateTableSql(
                            targetType, "", schemaName, useSnakeCase);

                        string sqlFile = Path.Combine(folders["SQL"], $"CreateTable_{_globalClassInfo.Name}.sql");
                        File.WriteAllText(sqlFile, sql);
                        Console.WriteLine($"   ✅ SQL: {Path.GetFileName(sqlFile)}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"   ❌ SQL Error: {ex.Message}");
                }
                currentStep++;

                // 2. Generate DTOs
                Console.WriteLine($"[{currentStep}/{totalSteps}] 📝 Tạo DTOs...");
                try
                {
                    DtoGenerator.GenerateAllDtos(_globalClassInfo, folders["DTOs"], dtoNamespace);
                    Console.WriteLine($"   ✅ DTOs: 5 files created");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"   ❌ DTOs Error: {ex.Message}");
                }
                currentStep++;

                // 3. Generate Profile
                Console.WriteLine($"[{currentStep}/{totalSteps}] 🔄 Tạo AutoMapper Profile...");
                try
                {
                    ProfileGenerator.GenerateProfile(_globalClassInfo, folders["Profiles"],
                        profileNamespace, entityNamespace, dtoNamespace);
                    Console.WriteLine($"   ✅ Profile: {_globalClassInfo.Name.Replace("SMF_", "")}Profile.cs");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"   ❌ Profile Error: {ex.Message}");
                }
                currentStep++;

                // 4. Generate Service
                Console.WriteLine($"[{currentStep}/{totalSteps}] ⚙️ Tạo Service...");
                try
                {
                    ServiceGenerator.GenerateService(_globalClassInfo, folders["Services"],
                        serviceNamespace, entityNamespace, dtoNamespace, dataNamespace);
                    Console.WriteLine($"   ✅ Service: {_globalClassInfo.Name.Replace("SMF_", "")}Service.cs");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"   ❌ Service Error: {ex.Message}");
                }
                currentStep++;

                // 5. Generate Controller
                Console.WriteLine($"[{currentStep}/{totalSteps}] 🎮 Tạo Controller...");
                try
                {
                    ControllerGenerator.GenerateController(_globalClassInfo, folders["Controllers"],
                        controllerNamespace, serviceNamespace, dtoNamespace);
                    Console.WriteLine($"   ✅ Controller: {_globalClassInfo.Name.Replace("SMF_", "")}Controller.cs");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"   ❌ Controller Error: {ex.Message}");
                }

                // Summary
                Console.WriteLine();
                Console.WriteLine("🎉 === HOÀN THÀNH FULL STACK GENERATION ===");
                Console.WriteLine();
                Console.WriteLine($"📂 Thư mục dự án: {projectRoot}");
                Console.WriteLine($"🏷️  Class: {_globalClassInfo.Name}");
                Console.WriteLine($"📦 Base Namespace: {baseNamespace}");
                Console.WriteLine();
                Console.WriteLine("📋 FILES CREATED:");
                Console.WriteLine($"   🗃️ SQL: CreateTable_{_globalClassInfo.Name}.sql");
                Console.WriteLine($"   📝 DTOs: 5 files (Create, Update, Detail, Grid, GridPaging)");
                Console.WriteLine($"   🔄 Profile: {_globalClassInfo.Name.Replace("SMF_", "")}Profile.cs");
                Console.WriteLine($"   ⚙️ Service: {_globalClassInfo.Name.Replace("SMF_", "")}Service.cs");
                Console.WriteLine($"   🎮 Controller: {_globalClassInfo.Name.Replace("SMF_", "")}Controller.cs");
                Console.WriteLine();
                Console.WriteLine("🚀 Dự án Full Stack đã sẵn sàng để sử dụng!");
                Console.WriteLine();
                Console.WriteLine("💡 NEXT STEPS:");
                Console.WriteLine("   1. Copy SQL script vào database");
                Console.WriteLine("   2. Add generated files vào project");
                Console.WriteLine("   3. Register AutoMapper profile");
                Console.WriteLine("   4. Register Service trong DI container");
                Console.WriteLine("   5. Test API endpoints");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Lỗi: {ex.Message}");
                Console.WriteLine("Chi tiết lỗi:");
                Console.WriteLine(ex.ToString());
            }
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
