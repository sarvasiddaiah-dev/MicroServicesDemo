using AuthService.DTOs;
using AuthService.Models;
using AuthService.Models.Entities;
using AuthService.Models.Requests;
using AuthService.Models.Response;

namespace AuthService.Repository.Interface
{
    public interface IAuthRepository
    {
        Task<RegisterResponse> RegisterUser(
           RegisterRequest request,
           string passwordHash);

        Task<User?> GetUserByMobileNumber(
            string mobileNumber);

        Task<UserProfileResponse?> GetUserProfile(int userId);

        Task<UpdateProfileResponse> UpdateProfile(
    int userId,
    UpdateProfileRequest request);

        // IAuthRepository.cs
        Task<ChangePasswordResponse> ChangePassword(
            string userId,
            string currentPasswordHash,
            string newPasswordHash);

        Task<ForgotPasswordResponse> GeneratePasswordResetOTP(
    string mobileNumber,
    string otp);


        Task<VerifyOtpResponse> VerifyPasswordResetOTP(
    string mobileNumber,
    string otp);

        Task<ResetPasswordResponse> ResetPassword(
    string mobileNumber,
    string otp,
    string newPasswordHash);

        Task SaveRefreshToken(
    int userId,
    string token,
    DateTime expiryDate);

        Task<RefreshToken?> GetRefreshToken(
            string token);

        Task RevokeRefreshToken(
            int refreshTokenId);
        Task<User?> GetUserById(int userId);

        Task<int> RevokeRefreshToken(string refreshToken);

        Task<User?> DepartmentLogin(string userId);
    }
}
