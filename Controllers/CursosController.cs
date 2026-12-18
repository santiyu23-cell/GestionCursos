using GestionCursos.Data;
using GestionCursos.Models;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

namespace GestionCursos.Controllers
{
    public class CursosController : Controller
    {
        private readonly Conexion _conexion;

        public CursosController(Conexion conexion)
        {
            _conexion = conexion;
        }

        // LISTAR CURSOS
        public async Task<IActionResult> Index()
        {
            List<Curso> cursos = new List<Curso>();

            await using var conexion = _conexion.ObtenerConexion();

            await conexion.OpenAsync();

            string sql = @"SELECT curso_id, nombre, descripcion,
                           fecha_inicio, fecha_fin
                           FROM cursos
                           ORDER BY curso_id DESC";

            await using var comando = new MySqlCommand(sql, conexion);

            await using var lector = await comando.ExecuteReaderAsync();

            while (await lector.ReadAsync())
            {
                Curso curso = new Curso
                {
                    CursoId = lector.GetInt32("curso_id"),
                    Nombre = lector.GetString("nombre"),
                    Descripcion = lector.IsDBNull(2)
                        ? null
                        : lector.GetString("descripcion"),
                    FechaInicio = lector.GetDateTime("fecha_inicio"),
                    FechaFin = lector.GetDateTime("fecha_fin")
                };

                cursos.Add(curso);
            }

            return View(cursos);
        }

        // MOSTRAR FORMULARIO DE REGISTRO
        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        // GUARDAR CURSO EN MYSQL
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Curso curso)
        {
            if (string.IsNullOrWhiteSpace(curso.Nombre))
            {
                ModelState.AddModelError("Nombre",
                    "El nombre es obligatorio.");

                return View(curso);
            }

            if (curso.FechaFin < curso.FechaInicio)
            {
                ModelState.AddModelError("FechaFin",
                    "La fecha final no puede ser anterior a la fecha inicial.");

                return View(curso);
            }

            try
            {
                await using var conexion = _conexion.ObtenerConexion();

                await conexion.OpenAsync();

                string sql = @"INSERT INTO cursos
                    (nombre, descripcion, fecha_inicio, fecha_fin)
                    VALUES
                    (@nombre, @descripcion, @fecha_inicio, @fecha_fin)";

                await using var comando = new MySqlCommand(sql, conexion);

                comando.Parameters.AddWithValue("@nombre", curso.Nombre);

                comando.Parameters.AddWithValue("@descripcion",
                    string.IsNullOrWhiteSpace(curso.Descripcion)
                        ? DBNull.Value
                        : curso.Descripcion);

                comando.Parameters.AddWithValue("@fecha_inicio",
                    curso.FechaInicio);

                comando.Parameters.AddWithValue("@fecha_fin",
                    curso.FechaFin);

                await comando.ExecuteNonQueryAsync();

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("",
                    "Error al guardar: " + ex.Message);

                return View(curso);
            }
        }

       // MOSTRAR FORMULARIO PARA EDITAR
[HttpGet]
public async Task<IActionResult> Editar(int id)
{
    await using var conexion = _conexion.ObtenerConexion();

    await conexion.OpenAsync();

    string sql = @"SELECT * FROM cursos WHERE curso_id = @id";

    await using var comando = new MySqlCommand(sql, conexion);

    comando.Parameters.AddWithValue("@id", id);

    await using var lector = await comando.ExecuteReaderAsync();

    if (await lector.ReadAsync())
    {
        Curso curso = new Curso
        {
            CursoId = lector.GetInt32("curso_id"),
            Nombre = lector.GetString("nombre"),
            Descripcion = lector.IsDBNull(2)
                ? null
                : lector.GetString("descripcion"),
            FechaInicio = lector.GetDateTime("fecha_inicio"),
            FechaFin = lector.GetDateTime("fecha_fin")
        };

        return View(curso);
    }

    return NotFound();
}

// ACTUALIZAR CURSO
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Editar(Curso curso)
{
    if (curso.FechaFin < curso.FechaInicio)
    {
        ModelState.AddModelError("FechaFin",
            "La fecha final no puede ser anterior a la fecha inicial.");

        return View(curso);
    }

    try
    {
        await using var conexion = _conexion.ObtenerConexion();

        await conexion.OpenAsync();

        string sql = @"UPDATE cursos SET
                       nombre = @nombre,
                       descripcion = @descripcion,
                       fecha_inicio = @fecha_inicio,
                       fecha_fin = @fecha_fin
                       WHERE curso_id = @id";

        await using var comando = new MySqlCommand(sql, conexion);

        comando.Parameters.AddWithValue("@id", curso.CursoId);
        comando.Parameters.AddWithValue("@nombre", curso.Nombre);
        comando.Parameters.AddWithValue("@descripcion",
            string.IsNullOrWhiteSpace(curso.Descripcion)
                ? DBNull.Value
                : curso.Descripcion);
        comando.Parameters.AddWithValue("@fecha_inicio", curso.FechaInicio);
        comando.Parameters.AddWithValue("@fecha_fin", curso.FechaFin);

        await comando.ExecuteNonQueryAsync();

        return RedirectToAction("Index");
    }
    catch (Exception ex)
    {
        ModelState.AddModelError("", "Error al actualizar: " + ex.Message);

        return View(curso);
    }
} 
    // ELIMINAR CURSO
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Eliminar(int id)
{
    try
    {
        await using var conexion = _conexion.ObtenerConexion();

        await conexion.OpenAsync();

        string sql = "DELETE FROM cursos WHERE curso_id = @id";

        await using var comando = new MySqlCommand(sql, conexion);

        comando.Parameters.AddWithValue("@id", id);

        int filas = await comando.ExecuteNonQueryAsync();

        TempData["Mensaje"] = filas > 0
            ? "Curso eliminado correctamente."
            : "No se encontró el curso.";

    }
    catch (MySqlException ex) when (ex.Number == 1451)
    {
        TempData["Mensaje"] =
            "No se puede eliminar este curso porque tiene estudiantes inscritos.";
    }
    catch (Exception)
    {
        TempData["Mensaje"] = "Ocurrió un error al eliminar el curso.";
    }

    return RedirectToAction("Index");
}
    }
}