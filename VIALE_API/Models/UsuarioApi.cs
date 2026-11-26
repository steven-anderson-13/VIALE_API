namespace VIALE_API.Models
{
    public class UsuarioApi
    {
        public int Id { get; set; }

        public string Usuario { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string Nombre { get; set; } = string.Empty;

        public bool Activo { get; set; }
    }
}
