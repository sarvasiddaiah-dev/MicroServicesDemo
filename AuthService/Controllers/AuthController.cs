using AuthService.Models;
using AuthService.Models.Requests;
using AuthService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AuthService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(
            IAuthService authService)
        {
            _authService = authService;
        }
        
        // REGISTER
      
        [HttpPost("register")]
        public async Task<IActionResult> Register(
            [FromBody] RegisterRequest request)
        {
            if (request == null)
            {
                return BadRequest(new
                {
                    Message = "Invalid request"
                });
            }


            if (string.IsNullOrWhiteSpace(
                request.FullName))
            {
                return BadRequest(new
                {
                    Message = "Full Name is required"
                });
            }


            if (string.IsNullOrWhiteSpace(
                request.UserName))
            {
                return BadRequest(new
                {
                    Message = "Username is required"
                });
            }


            if (string.IsNullOrWhiteSpace(
                request.Email))
            {
                return BadRequest(new
                {
                    Message = "Email is required"
                });
            }


            if (string.IsNullOrWhiteSpace(
                request.MobileNumber))
            {
                return BadRequest(new
                {
                    Message = "Mobile Number is required"
                });
            }


            if (string.IsNullOrWhiteSpace(
                request.Password))
            {
                return BadRequest(new
                {
                    Message = "Password is required"
                });
            }


            var result =
                await _authService.Register(request);


            if (result.Id == 0)
            {
                return Conflict(new
                {
                    result.Message
                });
            }


            return Ok(result);
        }

        
        // LOGIN
       
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequest request)
        {
            if (request == null)
            {
                return BadRequest(new
                {
                    Message = "Invalid request"
                });
            }


            if (string.IsNullOrWhiteSpace(
                request.MobileNumber))
            {
                return BadRequest(new
                {
                    Message = "Mobile Number is required"
                });
            }


            if (string.IsNullOrWhiteSpace(
                request.Password))
            {
                return BadRequest(new
                {
                    Message = "Password is required"
                });
            }


            var result =
                await _authService.Login(request);


            if (result == null)
            {
                return Unauthorized(new
                {
                    Message =
                        "Invalid mobile number or password"
                });
            }


            return Ok(result);
        }

        [HttpPost("department-login")]
        public async Task<IActionResult> DepartmentLogin([FromBody] DepartmentLoginRequest request)
        {
            if (request == null)
            {
                return BadRequest(new { Message = "Invalid request" });
            }

            if (string.IsNullOrWhiteSpace(request.UserId))
            {
                return BadRequest(new { Message = "Username is required" });
            }

            if (string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new { Message = "Password is required" });
            }

            var result = await _authService.DepartmentLogin(request);

            if (result == null)
            {
                return Unauthorized(new { Message = "Invalid username or password" });
            }

            // 1. Access Token Cookie (e.g., 1 hour)
            var accessTokenCookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,                  // HTTPS kosam
                SameSite = SameSiteMode.None,   // Cross-origin (React port to API port)
                Expires = DateTime.UtcNow.AddHours(1)
            };

            // 2. Refresh Token Cookie (7 days - mee service lo ichina time)
            var refreshTokenCookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTime.UtcNow.AddDays(7)
            };
            // 3. Response lo cookies set cheyadam
            Response.Cookies.Append("auth_token", result.Token, accessTokenCookieOptions);
            Response.Cookies.Append("refresh_token", result.RefreshToken, refreshTokenCookieOptions);

            // 4. Security kosam JSON response lo tokens pampakunda user details matrame pampadam
            return Ok(new
            {
                result.Id,
                result.UserId,
                result.FullName,
                result.RoleId,
                result.Email,
                result.MobileNumber,
                result.DepartmentId,
                result.IsRegister,
                Message = "Login successful"
            }); ;
        }




        // [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid token"
                });
            }

            if (!int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized(new
                {
                    message = "Invalid user ID"
                });
            }

            var profile = await _authService.GetUserProfile(userId);

            if (profile == null)
            {
                return NotFound(new
                {
                    message = "User not found"
                });
            }

            return Ok(profile);
        }



        //[Authorize]
        [HttpPut("profile-update")]
        public async Task<IActionResult> UpdateProfile(
    [FromBody] UpdateProfileRequest request)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid token"
                });
            }

            if (!int.TryParse(userIdClaim.Value, out int userId))
            {
                return Unauthorized(new
                {
                    message = "Invalid user ID"
                });
            }

            if (string.IsNullOrWhiteSpace(request.FullName))
            {
                return BadRequest(new
                {
                    message = "Full name is required"
                });
            }

            if (string.IsNullOrWhiteSpace(request.UserName))
            {
                return BadRequest(new
                {
                    message = "Username is required"
                });
            }

            if (string.IsNullOrWhiteSpace(request.Email))
            {
                return BadRequest(new
                {
                    message = "Email is required"
                });
            }

            if (string.IsNullOrWhiteSpace(request.MobileNumber))
            {
                return BadRequest(new
                {
                    message = "Mobile number is required"
                });
            }

            var result = await _authService.UpdateProfile(
                userId,
                request);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }



        [Authorize]
        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword(
    [FromBody] ChangePasswordRequest request)
        {
            var userId = User.FindFirst("UserId")?.Value
                         ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized(new
                {
                    message = "Invalid token"
                });
            }

            // Current password validation
            if (string.IsNullOrWhiteSpace(request.CurrentPassword))
            {
                return BadRequest(new
                {
                    message = "Current password is required"
                });
            }

            // New password validation
            if (string.IsNullOrWhiteSpace(request.NewPassword))
            {
                return BadRequest(new
                {
                    message = "New password is required"
                });
            }

            // Confirm password validation
            if (string.IsNullOrWhiteSpace(request.ConfirmPassword))
            {
                return BadRequest(new
                {
                    message = "Confirm password is required"
                });
            }

            // Check new password confirmation
            if (request.NewPassword != request.ConfirmPassword)
            {
                return BadRequest(new
                {
                    message = "New password and confirm password do not match"
                });
            }

            // Password length
            if (request.NewPassword.Length < 8)
            {
                return BadRequest(new
                {
                    message = "New password must contain at least 8 characters"
                });
            }

            var result = await _authService.ChangePassword(
                userId,
                request.CurrentPassword,
                request.NewPassword);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }


        [AllowAnonymous]
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword(
    [FromBody] ForgotPasswordRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.MobileNumber))
            {
                return BadRequest(new
                {
                    message = "Mobile number is required"
                });
            }

            var result = await _authService.ForgotPassword(
                request.MobileNumber);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
        [AllowAnonymous]
        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOTP(
    [FromBody] VerifyOtpRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.MobileNumber))
            {
                return BadRequest(new
                {
                    message = "Mobile number is required"
                });
            }

            if (string.IsNullOrWhiteSpace(request.OTP))
            {
                return BadRequest(new
                {
                    message = "OTP is required"
                });
            }

            var result = await _authService.VerifyPasswordResetOTP(
                request.MobileNumber,
                request.OTP);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword(
    [FromBody] ResetPasswordRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.MobileNumber))
            {
                return BadRequest(new
                {
                    message = "Mobile number is required"
                });
            }

            if (string.IsNullOrWhiteSpace(request.OTP))
            {
                return BadRequest(new
                {
                    message = "OTP is required"
                });
            }

            if (string.IsNullOrWhiteSpace(request.NewPassword))
            {
                return BadRequest(new
                {
                    message = "New password is required"
                });
            }

            if (request.NewPassword != request.ConfirmPassword)
            {
                return BadRequest(new
                {
                    message = "New password and confirm password do not match"
                });
            }

            if (request.NewPassword.Length < 8)
            {
                return BadRequest(new
                {
                    message = "Password must contain at least 8 characters"
                });
            }

            var result = await _authService.ResetPassword(
                request.MobileNumber,
                request.OTP,
                request.NewPassword);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken(
    [FromBody] RefreshTokenRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return BadRequest(new
                {
                    message = "Refresh token is required"
                });
            }

            var result = await _authService.RefreshToken(
                request.RefreshToken);

            if (!result.Success)
            {
                return Unauthorized(result);
            }

            return Ok(result);
        }


        [AllowAnonymous]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] LogoutRequest request)
        {
            string? refreshToken = Request.Cookies["refresh_token"] ?? request?.RefreshToken;

            if (!string.IsNullOrWhiteSpace(refreshToken))
            {
                // delete cheyadam (mee existing service method)
                await _authService.Logout(refreshToken);
            }

            // 3. Browser  cookies clear cheyadam 
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None
            };

            Response.Cookies.Delete("auth_token", cookieOptions);
            Response.Cookies.Delete("refresh_token", cookieOptions);

            if (request == null ||
                string.IsNullOrWhiteSpace(request.RefreshToken))
            {
                return BadRequest(new
                {
                    message = "Refresh token is required"
                });
            }

            var result = await _authService.Logout(
                request.RefreshToken);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin-only")]
        public IActionResult AdminOnly()
        {
            return Ok(new
            {
                success = true,
                message = "Welcome Admin! You have access to this API."
            });
        }

        [Authorize(Roles = "User")]
        [HttpGet("user-only")]
        public IActionResult UserOnly()
        {
            return Ok(new
            {
                success = true,
                message = "Welcome User. You have access to User API."
            });
        }


    }
}
