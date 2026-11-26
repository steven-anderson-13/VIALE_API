namespace VIALE_API.Models
{
    public class LoginResponse
    {
        public bool Success { get; set; }

        public string Mensaje { get; set; } = string.Empty;

        public string? Token { get; set; }

        public string TokenType { get; set; } = "Bearer";

        public DateTime? Expira { get; set; }
    }
}
