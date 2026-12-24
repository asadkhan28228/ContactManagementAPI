
namespace ContactManagement.DAL.Entities
{
    public class User
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Password Reset OTP
        public string? PasswordResetOtpHash { get; set; }

        public DateTime? PasswordResetOtpExpiry { get; set; }

        public int PasswordResetAttempts { get; set; } = 0;
    }
}
