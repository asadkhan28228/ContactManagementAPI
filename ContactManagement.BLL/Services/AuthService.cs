
using ContactManagement.BLL.DTOs;
using ContactManagement.BLL.Interfaces;
using ContactManagement.DAL.Entities;
using ContactManagement.DAL.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace ContactManagement.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;
        private readonly IEmailService _emailService;

        public AuthService(
            IUserRepository userRepository,
            IJwtService jwtService,
            IEmailService emailService)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _emailService = emailService;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
        {
            string email = dto.Email.Trim().ToLower();

            var existingUser =
                await _userRepository.GetByEmailAsync(email);

            if (existingUser != null)
            {
                throw new InvalidOperationException(
                    "Email already exists.");
            }

            var user = new User
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                PasswordHash =
                    BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            await _userRepository.AddAsync(user);

            var token = _jwtService.GenerateToken(
                user.Id,
                user.FullName,
                user.Email,
                out DateTime expiresAt
            );

            return new AuthResponseDto
            {
                FullName = user.FullName,
                Email = user.Email,
                Token = token,
                ExpiresAt = expiresAt
            };
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
        {
            string email = dto.Email.Trim().ToLower();

            var user = await _userRepository.GetByEmailAsync(email);

            if (user == null ||
                !BCrypt.Net.BCrypt.Verify(
                    dto.Password,
                    user.PasswordHash))
            {
                throw new UnauthorizedAccessException(
                    "Invalid email or password.");
            }

            var token = _jwtService.GenerateToken(
                user.Id,
                user.FullName,
                user.Email,
                out DateTime expiresAt
            );

            return new AuthResponseDto
            {
                FullName = user.FullName,
                Email = user.Email,
                Token = token,
                ExpiresAt = expiresAt
            };
        }

        // Forgot Password
        public async Task ForgotPasswordAsync(ForgotPasswordDto dto)
        {
            string email = dto.Email.Trim().ToLower();

            var user = await _userRepository.GetByEmailAsync(email);

            if (user == null)
                return;

            // Generate 5-digit OTP
            string otp = RandomNumberGenerator
                .GetInt32(0, 100000)
                .ToString("D5");

            // Save OTP hash
            user.PasswordResetOtpHash = HashOtp(otp);

            // OTP expires after 5 minutes
            user.PasswordResetOtpExpiry =
                DateTime.UtcNow.AddMinutes(5);

            user.PasswordResetAttempts = 0;

            await _userRepository.UpdateAsync(user);

            string subject = "Contact Management - Password Reset";

            string message = $@"
                <h2>Password Reset Request</h2>
                <p>Hello {System.Net.WebUtility.HtmlEncode(user.FullName)},</p>
                <p>Your password reset OTP is:</p>
                <h1 style='letter-spacing: 5px;'>{otp}</h1>
                <p>This OTP will expire in 5 minutes.</p>
                <p>If you did not request this, please ignore this email.</p>
            ";

            await _emailService.SendEmailAsync(
                user.Email,
                subject,
                message
            );
        }

        // Reset Password
        public async Task ResetPasswordAsync(ResetPasswordDto dto)
        {
            string email = dto.Email.Trim().ToLower();

            var user = await _userRepository.GetByEmailAsync(email);

            if (user == null ||
                string.IsNullOrEmpty(user.PasswordResetOtpHash) ||
                user.PasswordResetOtpExpiry == null)
            {
                throw new InvalidOperationException(
                    "Invalid or expired OTP.");
            }

            if (user.PasswordResetOtpExpiry <= DateTime.UtcNow)
            {
                throw new InvalidOperationException(
                    "OTP has expired. Please request a new OTP.");
            }

            if (user.PasswordResetAttempts >= 5)
            {
                throw new InvalidOperationException(
                    "Too many incorrect attempts. Please request a new OTP.");
            }

            string enteredOtpHash = HashOtp(dto.Otp);

            // Constant-time OTP hash comparison
            bool isOtpValid = CryptographicOperations.FixedTimeEquals(
                Convert.FromHexString(user.PasswordResetOtpHash),
                Convert.FromHexString(enteredOtpHash)
            );

            if (!isOtpValid)
            {
                user.PasswordResetAttempts++;

                await _userRepository.UpdateAsync(user);

                throw new InvalidOperationException(
                    "Invalid OTP.");
            }

            // Update password
            user.PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);

            // Clear OTP after successful reset
            user.PasswordResetOtpHash = null;
            user.PasswordResetOtpExpiry = null;
            user.PasswordResetAttempts = 0;

            await _userRepository.UpdateAsync(user);
        }

        // SHA256 OTP Hash
        private static string HashOtp(string otp)
        {
            byte[] bytes = SHA256.HashData(
                Encoding.UTF8.GetBytes(otp));

            return Convert.ToHexString(bytes);
        }
    }
}
