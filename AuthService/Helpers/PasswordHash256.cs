using System.Security.Cryptography;
using System.Text;

namespace AuthService.Helpers
{
    public static class PasswordHash256
    {
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(password);

                byte[] hashBytes = sha256.ComputeHash(bytes);

                return Convert.ToHexString(hashBytes).ToLower();
            }
        }
    }
}
