namespace AuthService.DTOs
{
    public class RegisterResponse
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty; // int నుండి string కి మార్చండి
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
