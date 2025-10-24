# ATIN TOOL - Code Generation Tool

ATIN TOOL là công cụ tự động tạo code cho .NET applications, hỗ trợ tạo CREATE TABLE SQL, DTOs, AutoMapper Profiles, Services, và Controllers.

## Installation
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ../publish
### Automatic Installation (Recommended)

1. Chạy Command Prompt **as Administrator**
2. Navigate to thư mục chứa `install.bat`
3. Chạy lệnh: `install.bat`

Script sẽ tự động:

- Copy `atin.exe` vào `C:\Program Files\ATIN_TOOLS\`
- Thêm vào system PATH
- Cấu hình để sử dụng global command

### Manual Installation

1. Copy `atin.exe` vào một thư mục (ví dụ: `C:\Tools\`)
2. Thêm thư mục đó vào system PATH:
   - Windows + R → `sysdm.cpl` → Advanced → Environment Variables
   - System Variables → PATH → Edit → New → Thêm đường dẫn
   - OK và restart Command Prompt

## Usage

### Command Line Mode

```cmd
atin           # Interactive mode
atin 1         # Create TABLE SQL
atin 2         # Generate DTOs
atin 3         # Generate AutoMapper Profile
atin 4         # Generate Service
atin 5         # Generate Controller
atin --help    # Show help
```

### Interactive Mode

Chạy `atin` không có tham số để vào chế độ interactive menu.

## Features

### 1. CREATE TABLE SQL Generation

- Input: C# class file
- Output: PostgreSQL CREATE TABLE script
- Options: snake_case hoặc PascalCase column names
- Tự động wrap tên column trong quotes nếu cần

### 2. DTOs Generation

Tạo 5 loại DTO từ C# class:

- **CreateDto**: Chỉ properties cần thiết cho tạo mới
- **UpdateDto**: Properties cho cập nhật (bao gồm Id)
- **DetailDto**: Tất cả properties cho hiển thị chi tiết
- **GridDto**: Properties cơ bản cho danh sách
- **GridPagingDto**: Kế thừa GridDto với pagination

### 3. AutoMapper Profile Generation

- **DtoToEntity**: Map từ DTOs sang Entity
- **EntityToDto**: Map từ Entity sang DTOs
- Tự động handle các trường hợp mapping phức tạp

### 4. Service Generation

- Base class: `EPSBaseService<T>`
- CRUD operations: Create, Update, Delete, GetAll, GetById
- Validation methods: CheckExists
- Exception handling

### 5. Controller Generation

- REST API endpoints với proper HTTP methods
- Authorization với `CustomAuthorizeAttribute`
- Audit logging
- Response với `ResponseMessage<T>`
- Exception handling

## Input File Format

C# class file với format:

```csharp
namespace YourNamespace
{
    public class YourClass
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedDate { get; set; }
        // ... other properties
    }
}
```

## Output Structure

Generated files sẽ được tạo trong các thư mục:

- `DTOs/` - DTO classes
- `Profiles/` - AutoMapper profiles
- `Services/` - Service classes
- `Controllers/` - API controllers
- `Sql/` - SQL scripts

## Supported Data Types

### SQL Type Mapping

- `int`, `long` → `INTEGER`, `BIGINT`
- `string` → `VARCHAR(255)` hoặc `TEXT`
- `DateTime` → `TIMESTAMP`
- `bool` → `BOOLEAN`
- `decimal`, `double` → `DECIMAL`, `DOUBLE PRECISION`
- `Guid` → `UUID`

## Uninstall

Chạy `uninstall.bat` as Administrator để gỡ bỏ hoàn toàn.

## Requirements

- .NET 8.0 Runtime (self-contained, không cần cài đặt riêng)
- Windows OS
- Administrator privileges for installation

## Examples

### Example 1: Generate DTOs

```cmd
atin 2
# Input: Models/User.cs
# Output: DTOs/UserCreateDto.cs, DTOs/UserUpdateDto.cs, etc.
```

### Example 2: Generate Service

```cmd
atin 4
# Input: Models/Product.cs
# Output: Services/ProductService.cs
```

### Example 3: Generate Everything

```cmd
atin 1  # SQL
atin 2  # DTOs
atin 3  # Profiles
atin 4  # Services
atin 5  # Controllers
```

## Troubleshooting

### Command not found

- Restart Command Prompt sau khi cài đặt
- Kiểm tra PATH environment variable
- Chạy lại `install.bat` as Administrator

### File not found errors

- Đảm bảo C# file có format đúng
- Kiểm tra đường dẫn file input
- File phải có namespace và public class

### Permission errors

- Chạy Command Prompt as Administrator
- Kiểm tra quyền write vào thư mục output

## Version History

- v1.0.0: Initial release với 5 chức năng chính
- Command line interface
- Self-contained executable

## Support

Created by Vietnamese Developer
Tool for .NET Code Generation and PostgreSQL Integration
