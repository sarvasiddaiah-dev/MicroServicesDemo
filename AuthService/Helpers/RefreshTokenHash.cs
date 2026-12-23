using System.Security.Cryptography;
using System.Text;

namespace AuthService.Helpers
{
    public class RefreshTokenHash
    {
        public static string Hash(string token)
        {
            using var sha256 = SHA256.Create();

            byte[] bytes =
                Encoding.UTF8.GetBytes(token);

            byte[] hash =
                sha256.ComputeHash(bytes);

            return Convert.ToHexString(hash).ToLower();
        }
    }
}
