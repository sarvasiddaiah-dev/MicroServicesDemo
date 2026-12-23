using AuthService.DTOs;
using AuthService.Models;
using AuthService.Models.Requests;
using AuthService.Models.Response;

namespace AuthService.Services
{
    public interface IAuthService
    {
        Task<RegisterResponse> Register(
            RegisterRequest request);

        Task<LoginResponse?> Login(
            LoginRequest request);
        Task<LoginResponse?> DepartmentLogin(DepartmentLoginRequest request);
        Task<UserProfileResponse?> GetUserProfile(int userId);

        Task<UpdateProfileResponse> UpdateProfile(
    int userId,
    UpdateProfileRequest request);

        Task<ChangePasswordResponse> ChangePassword(
    string userId,
    string currentPassword,
    string newPassword);

        Task<ForgotPasswordResponse> ForgotPassword(
    string mobileNumber);

        Task<VerifyOtpResponse> VerifyPasswordResetOTP(
            string mobileNumber,
            string otp);

        Task<ResetPasswordResponse> ResetPassword(
            string mobileNumber,
            string otp,
            string newPassword);

        Task<RefreshTokenResponse> RefreshToken(
    string refreshToken);

        Task<CommonResponse> Logout(string refreshToken);
    }
}
