namespace AuthService.Models.Requests
{
    public class ResetPasswordRequest
    {
        public string MobileNumber { get; set; } = string.Empty;

        public string OTP { get; set; } = string.Empty;

        public string NewPassword { get; set; } = string.Empty;

        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
