using VIALE_API.Models;

namespace VIALE_API.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse> AutenticarAsync(LoginRequest request);
    }
}
