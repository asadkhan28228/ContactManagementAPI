
using ContactManagement.BLL.DTOs;

namespace ContactManagement.BLL.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);

        Task<AuthResponseDto> LoginAsync(LoginDto dto);

        // Forgot Password
        Task ForgotPasswordAsync(ForgotPasswordDto dto);

        // Reset Password
        Task ResetPasswordAsync(ResetPasswordDto dto);
    }
}
