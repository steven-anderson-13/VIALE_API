using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VIALE_API.Interfaces;
using VIALE_API.Models;

namespace VIALE_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Usuario) || string.IsNullOrWhiteSpace(request.Password))
            {
                return BadRequest(new
                {
                    success = false,
                    mensaje = "Debe ingresar usuario y contraseña."
                });
            }

            var resultado = await _authService.AutenticarAsync(request);

            if (!resultado.Success)
                return Unauthorized(resultado);

            return Ok(resultado);
        }
    }











}
