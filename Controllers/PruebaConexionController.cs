using GestionCursos.Data;
using Microsoft.AspNetCore.Mvc;

namespace GestionCursos.Controllers
{
    public class PruebaConexionController : Controller
    {
        private readonly Conexion _conexion;

        public PruebaConexionController(Conexion conexion)
        {
            _conexion = conexion;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                await using var conexion = _conexion.ObtenerConexion();

                await conexion.OpenAsync();

                return Content("CONEXION EXITOSA: C# esta conectado a MySQL.");
            }
            catch (Exception ex)
            {
                return Content("ERROR DE CONEXION: " + ex.Message);
            }
        }
    }
}