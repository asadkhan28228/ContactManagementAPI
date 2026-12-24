
using ContactManagement.API.Models;
using ContactManagement.BLL.DTOs;
using ContactManagement.BLL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContactManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // Register
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register(
            [FromBody] RegisterDto dto)
        {
            var result = await _authService.RegisterAsync(dto);

            return Ok(
                ApiResponse<object>.SuccessResponse(
                    result,
                    "User registered successfully."
                )
            );
        }

        // Login
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(
            [FromBody] LoginDto dto)
        {
            try
            {
                var result = await _authService.LoginAsync(dto);

                return Ok(
                    ApiResponse<object>.SuccessResponse(
                        result,
                        "Login successful."
                    )
                );
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized(
                    ApiResponse<object>.FailureResponse(
                        "Invalid email or password."
                    )
                );
            }
        }

        // Forgot Password
        [HttpPost("forgot-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ForgotPassword(
            [FromBody] ForgotPasswordDto dto)
        {
            await _authService.ForgotPasswordAsync(dto);

            return Ok(
                ApiResponse<object>.SuccessResponse(
                    null,
                    "If the email is registered, a password reset OTP has been sent."
                )
            );
        }

        // Reset Password
        [HttpPost("reset-password")]
        [AllowAnonymous]
        public async Task<IActionResult> ResetPassword(
            [FromBody] ResetPasswordDto dto)
        {
            try
            {
                await _authService.ResetPasswordAsync(dto);

                return Ok(
                    ApiResponse<object>.SuccessResponse(
                        null,
                        "Password reset successfully."
                    )
                );
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(
                    ApiResponse<object>.FailureResponse(
                        ex.Message
                    )
                );
            }
        }
    }
}
