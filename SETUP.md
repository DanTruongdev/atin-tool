# ATIN TOOL - Setup Instructions

## Cách cài đặt để sử dụng command line

### Option 1: Sử dụng Batch File (Windows)

1. **Copy đường dẫn** đến thư mục chứa `atin.bat`:

   ```
   d:\.Code\atin-tool\AtinTool\
   ```

2. **Thêm vào PATH Environment Variable:**

   - Mở **System Properties** > **Advanced** > **Environment Variables**
   - Tìm **PATH** trong **System Variables**
   - Click **Edit** > **New**
   - Paste đường dẫn: `d:\.Code\atin-tool\AtinTool\`
   - Click **OK** để lưu

3. **Restart Command Prompt** và test:
   ```cmd
   atin --help
   atin 1
   atin 2
   ```

### Option 2: Sử dụng PowerShell Script

1. **Copy đường dẫn** đến thư mục chứa `atin.ps1`:

   ```
   d:\.Code\atin-tool\AtinTool\
   ```

2. **Thêm vào PATH:**

   - Làm tương tự như Option 1

3. **Enable PowerShell Script Execution:**

   ```powershell
   Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
   ```

4. **Test:**
   ```powershell
   atin --help
   atin 1
   ```

### Option 3: Tạo Alias (PowerShell Profile)

1. **Mở PowerShell Profile:**

   ```powershell
   notepad $PROFILE
   ```

2. **Thêm function:**

   ```powershell
   function atin {
       param([string]$Command)
       Set-Location "d:\.Code\atin-tool\AtinTool\AtinTool"
       if ($Command) {
           dotnet run -- $Command
       } else {
           dotnet run
       }
       Set-Location -
   }
   ```

3. **Reload profile:**
   ```powershell
   . $PROFILE
   ```

## Cách sử dụng

### Interactive Mode (như cũ):

```cmd
atin
```

### Direct Command Mode (mới):

```cmd
atin 1          # Tạo CREATE TABLE
atin 2          # Tạo DTOs
atin 3          # Tạo AutoMapper Profile
atin 4          # Tạo Service
atin 5          # Tạo Controller
atin --help     # Xem hướng dẫn
```

## Troubleshooting

### Nếu gặp lỗi "atin is not recognized":

- Kiểm tra PATH environment variable
- Restart Command Prompt/PowerShell
- Kiểm tra file `atin.bat` có tồn tại không

### Nếu gặp lỗi "dotnet command not found":

- Cài đặt .NET SDK
- Restart Command Prompt sau khi cài đặt

### Nếu PowerShell script không chạy:

```powershell
Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser
```
