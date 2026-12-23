namespace AuthService.DTOs
{
    public class LoginResponse
    {
        public int Id { get; set; }                        // కొత్త IDENTITY Primary Key
        public string UserId { get; set; } = string.Empty; // int నుండి string కి మార్చాలి ('kurn_jc13')
        public string FullName { get; set; } = string.Empty;
        public string RoleId { get; set; } = string.Empty; // 'JC', 'Webland', 'PDCMRO' etc.
        public string? Email { get; set; }                 // Email NULL ఉండే అవకాశం ఉంది కాబట్టి nullable
        public string MobileNumber { get; set; } = string.Empty;
        public int? DepartmentId { get; set; }
        public bool IsRegister { get; set; }
        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }
}
