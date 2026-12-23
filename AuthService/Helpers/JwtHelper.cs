using AuthService.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AuthService.Helpers
{
    public class JwtHelper
    {
        private readonly IConfiguration _configuration;
        public JwtHelper(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public string GenerateToken(User user)
        {
            var claims = new[]
            {
        new Claim(
            ClaimTypes.NameIdentifier,
            user.UserId),                          // 'kurn_jc13' (ఇప్పటికే string)

        new Claim(
            "Id",
            user.Id.ToString()),                   // INT Primary Key

        new Claim(
            "UserId",
            user.UserId),                          // 'kurn_jc13'

        new Claim(
            ClaimTypes.Name,
            user.FullName),

        new Claim(
            ClaimTypes.Email,
            user.Email ?? string.Empty),           // Email NULL అయినా క్రాష్ అవ్వకుండా

        new Claim(
            ClaimTypes.Role,
            user.RoleId),                          // 'JC', 'Webland', 'PDCMRO' etc.

        new Claim(
            "RoleId",
            user.RoleId),

        new Claim(
            "MobileNumber",
            user.MobileNumber ?? string.Empty),

        new Claim(
            "DepartmentId",
            user.DepartmentId?.ToString() ?? string.Empty)
    };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]!));

            var credentials =
                new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    Convert.ToDouble(
                        _configuration["Jwt:ExpiryMinutes"])),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }
    }
}
