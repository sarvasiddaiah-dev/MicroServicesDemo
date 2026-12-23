namespace AuthService.Models.Response
{
    public class ForgotPasswordResponse
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public string? OTP { get; set; }
    }
}
