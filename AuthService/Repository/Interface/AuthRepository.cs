using AuthService.DTOs;
using AuthService.Models;
using AuthService.Models.Entities;
using AuthService.Models.Requests;
using AuthService.Models.Response;
using Dapper;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AuthService.Repository.Interface
{
    public class AuthRepository : IAuthRepository
    {
        private readonly IConfiguration _configuration;
        public AuthRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        private SqlConnection CreateConnection()
        {
            return new SqlConnection(
                _configuration.GetConnectionString(
                    "DefaultConnection"));
        }


        // REGISTER

        public async Task<RegisterResponse> RegisterUser(
     RegisterRequest request,
     string passwordHash)
        {
            using var connection = CreateConnection();

            var parameters = new
            {
                request.FullName,
                UserId = request.UserName,      
                RoleId = request.Role,          
                request.Email,
                request.MobileNumber,
                PasswordHash = passwordHash
            };

            var result =
                await connection.QueryFirstOrDefaultAsync<RegisterResponse>(
                    "usp_RegisterUser",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

            return result ?? new RegisterResponse
            {
                Id = 0,
                UserId = string.Empty,
                Success = false,
                Message = "Registration failed"
            };
        }


        public async Task<User?> DepartmentLogin(string userId)
        {
            using var connection = CreateConnection();
            var user= await connection.QueryFirstOrDefaultAsync<User>(
                "dbo.usp_DepartmentLoginUser",
                new { UserId = userId },
                commandType: CommandType.StoredProcedure
            );
            return user;
        }


        // LOGIN

        public async Task<User?> GetUserByMobileNumber(
            string mobileNumber)
        {
            using var connection = CreateConnection();

            var user =
                await connection.QueryFirstOrDefaultAsync<User>(
                    "usp_LoginUser",
                    new
                    {
                        MobileNumber = mobileNumber
                    },
                    commandType: CommandType.StoredProcedure
                );

            return user;
        }

        public async Task<UserProfileResponse?> GetUserProfile(int  userId)
        {
            using var connection= CreateConnection();
            var result = await connection.QueryFirstOrDefaultAsync<UserProfileResponse?>("dbo.usp_GetUserProfile",
                new
                {
                    userId = userId
                },
                commandType:CommandType.StoredProcedure);

            return result;
        }

        public async Task<UpdateProfileResponse> UpdateProfile(
    int userId,
    UpdateProfileRequest request)
        {
            using var connection = CreateConnection();

            var result = await connection.QueryFirstOrDefaultAsync<UpdateProfileResponse>(
                "dbo.usp_UpdateUserProfile",
                new
                {
                    UserId = userId,
                    request.FullName,
                    request.UserName,
                    request.Email,
                    request.MobileNumber
                },
                commandType: CommandType.StoredProcedure
            );

            return result ?? new UpdateProfileResponse
            {
                Success = false,
                Message = "Profile update failed"
            };
        }



        // AuthRepository.cs
        public async Task<ChangePasswordResponse> ChangePassword(
            string userId,
            string currentPasswordHash,
            string newPasswordHash)
        {
            using var connection = CreateConnection();

            var parameters = new
            {
                UserId = userId,
                CurrentPasswordHash = currentPasswordHash,
                NewPasswordHash = newPasswordHash
            };

            var result = await connection.QueryFirstOrDefaultAsync<ChangePasswordResponse>(
                "usp_ChangePassword",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            return result ?? new ChangePasswordResponse
            {
                Success = false,
                Message = "Failed to change password"
            };
        }


        public async Task<ForgotPasswordResponse> GeneratePasswordResetOTP(
    string mobileNumber,
    string otp)
        {
            using var connection = CreateConnection();

            var result = await connection.QueryFirstOrDefaultAsync<ForgotPasswordResponse>(
                "dbo.usp_GeneratePasswordResetOTP",
                new
                {
                    MobileNumber = mobileNumber,
                    OTP = otp
                },
                commandType: CommandType.StoredProcedure
            );

            return result ?? new ForgotPasswordResponse
            {
                Success = false,
                Message = "OTP generation failed"
            };
        }


        public async Task<VerifyOtpResponse> VerifyPasswordResetOTP(
    string mobileNumber,
    string otp)
        {
            using var connection = CreateConnection();

            var result = await connection.QueryFirstOrDefaultAsync<VerifyOtpResponse>(
                "dbo.usp_VerifyPasswordResetOTP",
                new
                {
                    MobileNumber = mobileNumber,
                    OTP = otp
                },
                commandType: CommandType.StoredProcedure
            );

            return result ?? new VerifyOtpResponse
            {
                Success = false,
                Message = "OTP verification failed"
            };
        }

        public async Task<ResetPasswordResponse> ResetPassword(
    string mobileNumber,
    string otp,
    string newPasswordHash)
        {
            using var connection = CreateConnection();

            var result = await connection.QueryFirstOrDefaultAsync<ResetPasswordResponse>(
                "dbo.usp_ResetPassword",
                new
                {
                    MobileNumber = mobileNumber,
                    OTP = otp,
                    NewPasswordHash = newPasswordHash
                },
                commandType: CommandType.StoredProcedure
            );

            return result ?? new ResetPasswordResponse
            {
                Success = false,
                Message = "Password reset failed"
            };
        }


        public async Task SaveRefreshToken(
    int userId,
    string token,
    DateTime expiryDate)
        {
            using var connection = CreateConnection();

            await connection.ExecuteAsync(
                "dbo.usp_SaveRefreshToken",
                new
                {
                    UserId = userId,
                    Token = token,
                    ExpiryDate = expiryDate
                },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task<RefreshToken?> GetRefreshToken(
    string token)
        {
            using var connection = CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<RefreshToken>(
                "dbo.usp_GetRefreshToken",
                new
                {
                    Token = token
                },
                commandType: CommandType.StoredProcedure
            );
        }

        public async Task RevokeRefreshToken(
    int refreshTokenId)
        {
            using var connection = CreateConnection();

            await connection.ExecuteAsync(
                "dbo.usp_RevokeRefreshToken",
                new
                {
                    RefreshTokenId = refreshTokenId
                },
                commandType: CommandType.StoredProcedure
            );
        }
        public async Task<User?> GetUserById(int userId)
        {
            using var connection = CreateConnection();

            return await connection.QueryFirstOrDefaultAsync<User>(
                @"SELECT
            UserId,
            FullName,
            UserName,
            ROLE AS Role,
            Email,
            PasswordHash,
            IsActive,
            CreatedDate,
            MobileNumber
          FROM Userstable
          WHERE UserId = @UserId",
                new
                {
                    UserId = userId
                });
        }

        public async Task<int> RevokeRefreshToken(string refreshToken)
        {
            const string sql = @"
        UPDATE RefreshTokens
        SET IsRevoked = 1
        WHERE Token = @RefreshToken
          AND IsRevoked = 0";

            using var connection = CreateConnection();

            using var command = new SqlCommand(sql, connection);

            command.Parameters.AddWithValue(
                "@RefreshToken",
                refreshToken);

            await connection.OpenAsync();

            return await command.ExecuteNonQueryAsync();
        }
    }
}
