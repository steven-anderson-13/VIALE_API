using VIALE_API.Models;

namespace VIALE_API.Interfaces
{
    public interface IFacturasRepository
    {
        Task<List<FacturaProveedor>> ObtenerFacturasAsync();
        Task<List<FacturaProveedor>> ObtenerFacturasPorReferenciaAsync(string referencia, string ruc);
        Task<CrearFacturaProveedorResponse> CrearFacturaProveedorAsync(CrearFacturaProveedorRequest request);
    }
}
