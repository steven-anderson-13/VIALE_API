using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using VIALE_API.Interfaces;
using VIALE_API.Models;

namespace VIALE_API.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUsuariosRepository _repository;
        private readonly IPasswordHasher<UsuarioApi> _passwordHasher;
        private readonly IConfiguration _configuration;

        public AuthService(IUsuariosRepository repository, IPasswordHasher<UsuarioApi> passwordHasher, IConfiguration configuration)
        {
            _repository = repository;
            _passwordHasher = passwordHasher;
            _configuration = configuration;
        }

        public async Task<LoginResponse> AutenticarAsync(LoginRequest request)
        {
            var usuario = await _repository.ObtenerPorUsuarioAsync(request.Usuario.Trim());

            if (usuario == null || !usuario.Activo)
            {
                return new LoginResponse
                {
                    Success = false,
                    Mensaje = "Usuario o contraseña incorrectos"
                };
            }

            var resultado = _passwordHasher.VerifyHashedPassword(usuario, usuario.PasswordHash, request.Password);

            if (resultado == PasswordVerificationResult.Failed)
            {
                return new LoginResponse
                {
                    Success = false,
                    Mensaje = "Usuario o contraseña incorrectos"
                };
            }

            // Generar JWT
            var jwt = _configuration.GetSection("Jwt");

            var expirationMinutes = Convert.ToDouble(jwt["ExpirationMinutes"]);
            var expiration = DateTime.UtcNow.AddMinutes(expirationMinutes);
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),

                new Claim(ClaimTypes.Name, usuario.Usuario),

                new Claim("nombre", usuario.Nombre),

                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: jwt["Issuer"],
                audience: jwt["Audience"],
                claims: claims,
                expires: expiration,
                signingCredentials: credentials
            );

            var tokenGenerado = new JwtSecurityTokenHandler().WriteToken(token);

            return new LoginResponse
            {
                Success = true,
                Mensaje = "Autenticación exitosa",
                Token = tokenGenerado,
                TokenType = "Bearer",
                Expira = expiration
            };
        }
    }
}
