using System.Text.RegularExpressions;
namespace AuthService.Helpers
{
    public static class PasswordValidator
    {
        public static bool IsValid(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            // Minimum 8 characters
            if (password.Length < 8)
                return false;

            // At least one uppercase
            if (!Regex.IsMatch(password, "[A-Z]"))
                return false;

            // At least one lowercase
            if (!Regex.IsMatch(password, "[a-z]"))
                return false;

            // At least one number
            if (!Regex.IsMatch(password, "[0-9]"))
                return false;

            // At least one special character
            if (!Regex.IsMatch(password, @"[!@#$%^&*]"))
                return false;

            return true;
        }
        public static string GetValidationMessage(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return "Password is required";

            if (password.Length < 8)
                return "Password must contain at least 8 characters";

            if (!Regex.IsMatch(password, "[A-Z]"))
                return "Password must contain at least one uppercase letter";

            if (!Regex.IsMatch(password, "[a-z]"))
                return "Password must contain at least one lowercase letter";

            if (!Regex.IsMatch(password, "[0-9]"))
                return "Password must contain at least one number";

            if (!Regex.IsMatch(password, @"[!@#$%^&*]"))
                return "Password must contain at least one special character";

            return string.Empty;
        }
    }
}
