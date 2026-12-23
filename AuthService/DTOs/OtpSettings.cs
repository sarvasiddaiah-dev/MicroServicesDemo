namespace AuthService.DTOs
{
    public class OtpSettings
    {
        public bool UseStaticOtp { get; set; }
        public string StaticOtp { get; set; } = "123456";
    }
}
