using GestionCursos.Data;
using GestionCursos.Models;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

namespace GestionCursos.Controllers
{
    public class InscripcionesController : Controller
    {
        private readonly Conexion _conexion;

        public InscripcionesController(Conexion conexion)
        {
            _conexion = conexion;
        }

        // LISTAR INSCRIPCIONES
        public async Task<IActionResult> Index()
        {
            List<dynamic> inscripciones = new List<dynamic>();

            await using var conexion = _conexion.ObtenerConexion();
            await conexion.OpenAsync();

            string sql = @"SELECT i.inscripcion_id,
                           e.nombre, e.apellido,
                           c.nombre AS curso,
                           i.fecha_inscripcion
                           FROM inscripciones i
                           INNER JOIN estudiantes e
                           ON i.estudiante_id = e.estudiante_id
                           INNER JOIN cursos c
                           ON i.curso_id = c.curso_id
                           ORDER BY i.inscripcion_id DESC";

            await using var comando = new MySqlCommand(sql, conexion);
            await using var lector = await comando.ExecuteReaderAsync();

            while (await lector.ReadAsync())
            {
                inscripciones.Add(new
                {
                    Id = lector.GetInt32("inscripcion_id"),
                    Estudiante = lector.GetString("nombre") + " " +
                                 lector.GetString("apellido"),
                    Curso = lector.GetString("curso"),
                    Fecha = lector.GetDateTime("fecha_inscripcion")
                });
            }

            return View(inscripciones);
        }

        // MOSTRAR FORMULARIO
        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            await CargarListas();
            return View();
        }

        // CARGAR CURSOS Y ESTUDIANTES
        private async Task CargarListas()
        {
            using var conexion = _conexion.ObtenerConexion();
            await conexion.OpenAsync();

            List<Curso> cursos = new List<Curso>();
            List<Estudiante> estudiantes = new List<Estudiante>();

            string sqlCursos = "SELECT curso_id, nombre FROM cursos";

            using var comandoCursos = new MySqlCommand(sqlCursos, conexion);
            using var lectorCursos = await comandoCursos.ExecuteReaderAsync();

            while (await lectorCursos.ReadAsync())
            {
                cursos.Add(new Curso
                {
                    CursoId = lectorCursos.GetInt32("curso_id"),
                    Nombre = lectorCursos.GetString("nombre")
                });
            }

            await lectorCursos.CloseAsync();

            string sqlEstudiantes =
                "SELECT estudiante_id, nombre, apellido FROM estudiantes";

            using var comandoEstudiantes =
                new MySqlCommand(sqlEstudiantes, conexion);

            using var lectorEstudiantes =
                await comandoEstudiantes.ExecuteReaderAsync();

            while (await lectorEstudiantes.ReadAsync())
            {
                estudiantes.Add(new Estudiante
                {
                    EstudianteId = lectorEstudiantes.GetInt32("estudiante_id"),
                    Nombre = lectorEstudiantes.GetString("nombre"),
                    Apellido = lectorEstudiantes.GetString("apellido")
                });
            }

            await lectorEstudiantes.CloseAsync();

            ViewBag.Cursos = cursos;
            ViewBag.Estudiantes = estudiantes;
        }

        // REGISTRAR INSCRIPCION
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(int CursoId, int EstudianteId)
        {
            try
            {
                await using var conexion = _conexion.ObtenerConexion();
                await conexion.OpenAsync();

                string sql = @"INSERT INTO inscripciones
                    (curso_id, estudiante_id, fecha_inscripcion)
                    VALUES (@curso, @estudiante, NOW())";

                await using var comando = new MySqlCommand(sql, conexion);

                comando.Parameters.AddWithValue("@curso", CursoId);
                comando.Parameters.AddWithValue("@estudiante", EstudianteId);

                await comando.ExecuteNonQueryAsync();

                TempData["Mensaje"] = "Inscripción registrada correctamente.";

                return RedirectToAction("Index");
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                await CargarListas();
                ModelState.AddModelError("",
                    "El estudiante ya está inscrito en este curso.");
                return View();
            }
            catch (Exception ex)
            {
                await CargarListas();
                ModelState.AddModelError("", "Error: " + ex.Message);
                return View();
            }
        }
    
// ELIMINAR INSCRIPCION
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Eliminar(int id)
{
    try
    {
        await using var conexion = _conexion.ObtenerConexion();

        await conexion.OpenAsync();

        string sql = @"DELETE FROM inscripciones
                       WHERE inscripcion_id = @id";

        await using var comando = new MySqlCommand(sql, conexion);

        comando.Parameters.AddWithValue("@id", id);

        int filas = await comando.ExecuteNonQueryAsync();

        TempData["Mensaje"] = filas > 0
            ? "Inscripción eliminada correctamente."
            : "No se encontró la inscripción.";
    }
    catch (Exception)
    {
        TempData["Mensaje"] = "Error al eliminar la inscripción.";
    }

    return RedirectToAction("Index");
}


    }
}
