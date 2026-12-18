using MySqlConnector;

namespace GestionCursos.Data
{
    public class Conexion
    {
        private readonly string _connectionString;

        public Conexion(IConfiguration configuration)
        {
            _connectionString = configuration
                .GetConnectionString("MySqlConnection")
                ?? throw new Exception("No se encontró la conexión a MySQL");
        }

        public MySqlConnection ObtenerConexion()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}