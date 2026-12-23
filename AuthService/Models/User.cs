namespace AuthService.Models
{
    public class User
    {
        public int Id { get; set; }                        // కొత్త IDENTITY Primary Key
        public string UserId { get; set; } = string.Empty; // int నుండి string కి మార్చాలి ('kurn_jc13')
        public string FullName { get; set; } = string.Empty;
        public string RoleId { get; set; } = string.Empty; // పాత Role బదులు RoleId
        public string? Email { get; set; }                 // NULL ఉండే అవకాశం ఉంది కాబట్టి nullable
        public string PasswordHash { get; set; } = string.Empty;
        public bool IsRegister { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? MobileNumber { get; set; }
        public int? DepartmentId { get; set; }
    }
}
