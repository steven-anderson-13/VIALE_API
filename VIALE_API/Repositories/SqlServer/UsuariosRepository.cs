using System.Data;
using System.Data.SqlClient;
using VIALE_API.Interfaces;
using VIALE_API.Models;

namespace VIALE_API.Repositories.SqlServer
{
    public class UsuariosRepository : IUsuariosRepository
    {
        private readonly string _connectionString;

        public UsuariosRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("SqlServer")
                ?? throw new InvalidOperationException("No se configuró la conexión SQL Server.");
        }

        public async Task<UsuarioApi?> ObtenerPorUsuarioAsync(string usuario)
        {
            const string sql = @"
                SELECT
                    Id,
                    Usuario,
                    PasswordHash,
                    Nombre,
                    Activo
                FROM dbo.VIA_API_Usuarios
                WHERE Usuario = @Usuario";

            await using var connection = new SqlConnection(_connectionString);

            await connection.OpenAsync();

            await using var command = new SqlCommand(sql, connection);

            command.Parameters.Add("@Usuario", SqlDbType.VarChar, 50).Value = usuario;

            await using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return null;

            return new UsuarioApi
            {
                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                Usuario = reader.GetString(reader.GetOrdinal("Usuario")),
                PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                Nombre = reader.GetString(reader.GetOrdinal("Nombre")),
                Activo = reader.GetBoolean(reader.GetOrdinal("Activo"))
            };
        }
    }
}

