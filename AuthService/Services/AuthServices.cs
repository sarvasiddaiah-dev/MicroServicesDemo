using AuthService.DTOs;
using AuthService.Helpers;
using AuthService.Models;
using AuthService.Models.Requests;
using AuthService.Models.Response;
using AuthService.Repository.Interface;
using Azure.Core;
using Microsoft.Extensions.Options;

namespace AuthService.Services
{
    public class AuthServices : IAuthService
    {
        private readonly IAuthRepository _authRepository;
        private readonly JwtHelper _jwtHelper;
        private readonly OtpSettings _otpSettings;
        public AuthServices(
            IAuthRepository authRepository,
            JwtHelper jwtHelper, IOptions<OtpSettings> otpSettings)
        {
            _authRepository = authRepository;
            _jwtHelper = jwtHelper;
            _otpSettings = otpSettings.Value;
        }
        
        // REGISTER
       
        public async Task<RegisterResponse> Register(
            RegisterRequest request)
        {
            // Password Hash
            string passwordHash = PasswordHash256.HashPassword(request.Password);
            string passwordValidationMessage =
                PasswordValidator.GetValidationMessage(request.Password);

            if (!string.IsNullOrEmpty(passwordValidationMessage))
            {
                return new RegisterResponse
                {
                    
                    Message = passwordValidationMessage
                };
            }

            // Save User
            var result =
                await _authRepository.RegisterUser(
                    request,
                    passwordHash);

            return result;
        }

        // LOGIN

        public async Task<LoginResponse?> Login(LoginRequest request)
        {
            // Get user by Mobile Number
            var user =
                await _authRepository
                    .GetUserByMobileNumber(
                        request.MobileNumber);

            // User not found
            if (user == null)
            {
                return null;
            }

            // Check Password using SHA-256
            string passwordHash =
                PasswordHash256.HashPassword(request.Password);

            bool passwordValid =
                passwordHash == user.PasswordHash;

            if (!passwordValid)
            {
                return null;
            }

            // Generate JWT
            string token =
                _jwtHelper.GenerateToken(user);
            string refreshToken = GenerateRefreshToken();

            DateTime refreshTokenExpiry =
                DateTime.UtcNow.AddDays(7);
            await _authRepository.SaveRefreshToken(
                user.Id,
                refreshToken,
                refreshTokenExpiry);

            // Response
            return new LoginResponse
            {
                Id = user.Id,
                UserId = user.UserId,          
                FullName = user.FullName,
                RoleId = user.RoleId,          
                Email = user.Email,
                MobileNumber = user.MobileNumber,
                DepartmentId = user.DepartmentId,
                IsRegister = user.IsRegister,
                Token = token,
                RefreshToken = refreshToken
            };
        }


        public async Task<LoginResponse?> DepartmentLogin(DepartmentLoginRequest request)
        {
            // Get department user by UserId (Username)
            var user = await _authRepository.DepartmentLogin(request.UserId.Trim());

            // User not found
            if (user == null)
            {
                return null;
            }

            // Check Password using SHA-256
            string passwordHash = PasswordHash256.HashPassword(request.Password);
            bool passwordValid = passwordHash == user.PasswordHash;

            if (!passwordValid)
            {
                return null;
            }

            // Generate JWT & Refresh Token
            string token = _jwtHelper.GenerateToken(user);
            string refreshToken = GenerateRefreshToken();
            DateTime refreshTokenExpiry = DateTime.UtcNow.AddDays(7);

            await _authRepository.SaveRefreshToken(
                user.Id,
                refreshToken,
                refreshTokenExpiry
            );

            // Response
            return new LoginResponse
            {
                Id = user.Id,
                UserId = user.UserId,
                FullName = user.FullName,
                RoleId = user.RoleId,
                Email = user.Email,
                MobileNumber = user.MobileNumber,
                DepartmentId = user.DepartmentId,
                IsRegister = user.IsRegister,
                Token = token,
                RefreshToken = refreshToken
            };
        }
        public async Task<UserProfileResponse?> GetUserProfile(int userId)
        {
            return await _authRepository.GetUserProfile(userId);
        }
        public async Task<UpdateProfileResponse> UpdateProfile(
    int userId,
    UpdateProfileRequest request)
        {
            return await _authRepository.UpdateProfile(userId, request);
        }

        public async Task<ChangePasswordResponse> ChangePassword(
    string userId,
    string currentPassword,
    string newPassword)
        {
            // 1. Validate new password
            string validationMessage =
                PasswordValidator.GetValidationMessage(newPassword);

            if (!string.IsNullOrEmpty(validationMessage))
            {
                return new ChangePasswordResponse
                {
                    Success = false,
                    Message = validationMessage
                };
            }

            string currentPasswordHash = PasswordHash256.HashPassword(currentPassword);
            string newPasswordHash = PasswordHash256.HashPassword(newPassword);

            return await _authRepository.ChangePassword(
                userId,
                currentPasswordHash,
                newPasswordHash);
        }
        public async Task<ForgotPasswordResponse> ForgotPassword(
        string mobileNumber)
        {
            string otp;

            if (_otpSettings.UseStaticOtp)
            {
                // Development / Testing OTP
                otp = _otpSettings.StaticOtp;
            }
            else
            {
                // Dynamic OTP
                otp = Random.Shared
                    .Next(100000, 1000000)
                    .ToString();
            }

            return await _authRepository.GeneratePasswordResetOTP(
                mobileNumber,
                otp);
        }


        public async Task<VerifyOtpResponse> VerifyPasswordResetOTP(
    string mobileNumber,
    string otp)
        {
            return await _authRepository.VerifyPasswordResetOTP(
                mobileNumber,
                otp);
        }

        public async Task<ResetPasswordResponse> ResetPassword(
    string mobileNumber,
    string otp,
    string newPassword)
        {

            string passwordValidationMessage =
    PasswordValidator.GetValidationMessage(
        newPassword);

            if (!string.IsNullOrEmpty(passwordValidationMessage))
            {
                return new ResetPasswordResponse
                {
                    Success = false,
                    Message = passwordValidationMessage
                };
            }
            string newPasswordHash = PasswordHash256.HashPassword(newPassword);

            return await _authRepository.ResetPassword(
                mobileNumber,
                otp,
                newPasswordHash);
        }


        private string GenerateRefreshToken()
        {
            byte[] randomBytes = new byte[64];

            using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();

            rng.GetBytes(randomBytes);

            return Convert.ToBase64String(randomBytes);
        }


        public async Task<RefreshTokenResponse> RefreshToken(
    string refreshToken)
        {
            var storedToken =
                await _authRepository.GetRefreshToken(refreshToken);

            if (storedToken == null)
            {
                return new RefreshTokenResponse
                {
                    Success = false,
                    Message = "Invalid refresh token"
                };
            }

            if (storedToken.IsRevoked)
            {
                return new RefreshTokenResponse
                {
                    Success = false,
                    Message = "Refresh token has been revoked"
                };
            }

            if (storedToken.ExpiryDate <= DateTime.UtcNow)
            {
                return new RefreshTokenResponse
                {
                    Success = false,
                    Message = "Refresh token has expired"
                };
            }

            var user =
                await _authRepository.GetUserById(
                    storedToken.UserId);

            if (user == null || !user.IsActive)
            {
                return new RefreshTokenResponse
                {
                    Success = false,
                    Message = "User not found or inactive"
                };
            }

            // Revoke old refresh token
            await _authRepository.RevokeRefreshToken(
                storedToken.RefreshTokenId);

            // Generate new access token
            string newAccessToken =
                _jwtHelper.GenerateToken(user);

            // Generate new refresh token
            string newRefreshToken =
                GenerateRefreshToken();

            DateTime newExpiry =
                DateTime.UtcNow.AddDays(7);

            await _authRepository.SaveRefreshToken(
                user.Id,
                newRefreshToken,
                newExpiry);

            return new RefreshTokenResponse
            {
                Success = true,
                Message = "Token refreshed successfully",
                UserId = user.Id,
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            };
        }

        public async Task<CommonResponse> Logout(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
            {
                return new CommonResponse
                {
                    Success = false,
                    Message = "Refresh token is required"
                };
            }

            int rowsAffected = await _authRepository.RevokeRefreshToken(
                refreshToken);

            if (rowsAffected == 0)
            {
                return new CommonResponse
                {
                    Success = false,
                    Message = "Invalid or already revoked refresh token"
                };
            }

            return new CommonResponse
            {
                Success = true,
                Message = "Logout successful"
            };
        }
    }
}
