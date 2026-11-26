namespace VIALE_API.Models
{
    public class CrearFacturaProveedorResponse
    {
        public bool Success { get; set; }
        public string Mensaje { get; set; } = "";
        public int DocEntry { get; set; }
        public int DocNum { get; set; }
    }
}
