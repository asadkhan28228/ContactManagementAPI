
using ContactManagement.BLL.DTOs;
using ContactManagement.BLL.Interfaces;
using ContactManagement.DAL.Entities;
using ContactManagement.DAL.Interfaces;

namespace ContactManagement.BLL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;

        public AuthService(
            IUserRepository userRepository,
            IJwtService jwtService)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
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
    }
}
