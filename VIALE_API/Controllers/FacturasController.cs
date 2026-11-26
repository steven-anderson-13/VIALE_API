using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VIALE_API.Interfaces;
using VIALE_API.Models;

namespace VIALE_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FacturasController : ControllerBase
    {
        private readonly IFacturasService _facturasService;

        public FacturasController(IFacturasService facturasService)
        {
            _facturasService = facturasService;
        }

        //[HttpGet]
        //public async Task<IActionResult> ObtenerFacturas()
        //{
        //    try
        //    {
        //        var facturas = await _facturasService.ObtenerFacturasAsync();

        //        return Ok(new
        //        {
        //            Success = true,
        //            Total = facturas.Count,
        //            Data = facturas
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, new
        //        {
        //            Success = false,
        //            Mensaje = "Error al consultar las facturas.",
        //            Detalle = ex.Message
        //        });
        //    }
        //}

        [HttpGet("NumeroComprobante")]
        public async Task<IActionResult> ObtenerFacturasPorReferencia([FromQuery] string referencia, string ruc)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(referencia) || string.IsNullOrWhiteSpace(ruc))
                {
                    return BadRequest(new
                    {
                        Success = false,
                        Mensaje = "Debe ingresar la referencia y/o el proveedor."
                    });
                }

                var facturas = await _facturasService.ObtenerFacturasPorReferenciaAsync(referencia,ruc);

                return Ok(new
                {
                    Success = true,
                    Total = facturas.Count,
                    Data = facturas
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Success = false,
                    Mensaje = "Error al consultar facturas.",
                    Detalle = ex.Message
                });
            }
        }

        [HttpPost("Crear")]
        [Authorize]
        public async Task<IActionResult> CrearFacturaProveedor([FromBody] CrearFacturaProveedorRequest request)
        {
            try
            {
                var resultado = await _facturasService.CrearFacturaProveedorAsync(request);
                return Ok(resultado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    Success = false,
                    Mensaje = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Success = false,
                    Mensaje = ex.Message
                });
            }
        }












    }














}
