namespace AuthService.Models.Requests
{
    public class UpdateProfileRequest
    {
        public string FullName { get; set; } = string.Empty;

        public string UserName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string MobileNumber { get; set; } = string.Empty;
    }
}
