using VIALE_API.Interfaces;
using VIALE_API.Models;

namespace VIALE_API.Services
{
    public class FacturasService : IFacturasService
    {
        private readonly IFacturasRepository _facturasRepository;

        public FacturasService(IFacturasRepository facturasRepository)
        {
            _facturasRepository = facturasRepository;
        }
        public async Task<List<FacturaProveedor>> ObtenerFacturasAsync()
        {
            return await _facturasRepository.ObtenerFacturasAsync();
        }
        public async Task<List<FacturaProveedor>> ObtenerFacturasPorReferenciaAsync(string referencia, string ruc)
        {
            return await _facturasRepository.ObtenerFacturasPorReferenciaAsync(referencia,ruc);
        }
        public async Task<CrearFacturaProveedorResponse> CrearFacturaProveedorAsync(CrearFacturaProveedorRequest request)
        {
            if (request == null)
                throw new ArgumentException("Debe enviar los datos de la factura.");

            if (string.IsNullOrWhiteSpace(request.LicTradNum))
                throw new ArgumentException("Debe ingresar el ruc del proveedor.");

            if (request.Detalle == null || request.Detalle.Count == 0)
                throw new ArgumentException("La factura debe tener al menos una línea de detalle.");

            //if (request.Detalle.Any(x => x.Quantity <= 0))
            //    throw new ArgumentException("Todas las cantidades deben ser mayores a cero.");

            return await _facturasRepository.CrearFacturaProveedorAsync(request);
        }








    }
}
