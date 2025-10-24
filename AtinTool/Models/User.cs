using AtinTool.Helper;

namespace AtinTool.Models
{
    public class User
    {
        [PrimaryKey]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Description("Tên đăng nhập của người dùng")]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MaxLength(255)]
        [Description("Địa chỉ email của người dùng")]
        public string Email { get; set; } = string.Empty;

        [MaxLength(255)]
        [Description("Tên đầy đủ của người dùng")]
        public string? FullName { get; set; }

        [Description("Ngày sinh của người dùng")]
        public DateTime? DateOfBirth { get; set; }

        [DefaultValue(true)]
        [Description("Trạng thái hoạt động của tài khoản")]
        public bool IsActive { get; set; }

        [Description("Ngày tạo tài khoản")]
        [DefaultValue("CURRENT_TIMESTAMP")]
        public DateTime CreatedAt { get; set; }

        [Description("Ngày cập nhật cuối cùng")]
        public DateTime? UpdatedAt { get; set; }
    }
}