namespace AuthService.Models.Requests
{
    public class DepartmentLoginRequest
    {
        public string UserId { get; set; } = string.Empty;   
        public string Password { get; set; } = string.Empty;
    }
}
