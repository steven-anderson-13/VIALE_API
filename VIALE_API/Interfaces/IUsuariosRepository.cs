using VIALE_API.Models;

namespace VIALE_API.Interfaces
{
    public interface IUsuariosRepository
    {
        Task<UsuarioApi?> ObtenerPorUsuarioAsync(string usuario);
    }
}
