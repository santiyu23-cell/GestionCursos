using GestionCursos.Data;
using GestionCursos.Models;
using Microsoft.AspNetCore.Mvc;
using MySqlConnector;

namespace GestionCursos.Controllers
{
    public class EstudiantesController : Controller
    {
        private readonly Conexion _conexion;

        public EstudiantesController(Conexion conexion)
        {
            _conexion = conexion;
        }

        // LISTAR ESTUDIANTES
        public async Task<IActionResult> Index()
        {
            List<Estudiante> estudiantes = new List<Estudiante>();

            await using var conexion = _conexion.ObtenerConexion();
            await conexion.OpenAsync();

            string sql = @"SELECT estudiante_id, nombre, apellido,
                           email, fecha_nacimiento
                           FROM estudiantes
                           ORDER BY estudiante_id DESC";

            await using var comando = new MySqlCommand(sql, conexion);
            await using var lector = await comando.ExecuteReaderAsync();

            while (await lector.ReadAsync())
            {
                Estudiante estudiante = new Estudiante
                {
                    EstudianteId = lector.GetInt32("estudiante_id"),
                    Nombre = lector.GetString("nombre"),
                    Apellido = lector.GetString("apellido"),
                    Email = lector.GetString("email"),
                    FechaNacimiento = lector.GetDateTime("fecha_nacimiento")
                };

                estudiantes.Add(estudiante);
            }

            return View(estudiantes);
        }

        // MOSTRAR FORMULARIO DE REGISTRO
        [HttpGet]
        public IActionResult Crear()
        {
            return View();
        }

        // GUARDAR ESTUDIANTE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Estudiante estudiante)
        {
            if (string.IsNullOrWhiteSpace(estudiante.Nombre) ||
                string.IsNullOrWhiteSpace(estudiante.Apellido) ||
                string.IsNullOrWhiteSpace(estudiante.Email))
            {
                ModelState.AddModelError("", "Todos los campos son obligatorios.");
                return View(estudiante);
            }

            try
            {
                await using var conexion = _conexion.ObtenerConexion();
                await conexion.OpenAsync();

                string sql = @"INSERT INTO estudiantes
                    (nombre, apellido, email, fecha_nacimiento)
                    VALUES
                    (@nombre, @apellido, @email, @fecha_nacimiento)";

                await using var comando = new MySqlCommand(sql, conexion);

                comando.Parameters.AddWithValue("@nombre", estudiante.Nombre);
                comando.Parameters.AddWithValue("@apellido", estudiante.Apellido);
                comando.Parameters.AddWithValue("@email", estudiante.Email);
                comando.Parameters.AddWithValue("@fecha_nacimiento",
                    estudiante.FechaNacimiento);

                await comando.ExecuteNonQueryAsync();

                return RedirectToAction("Index");
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                ModelState.AddModelError("Email",
                    "Este correo ya está registrado.");
                return View(estudiante);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error: " + ex.Message);
                return View(estudiante);
            }
        }

        // MOSTRAR FORMULARIO PARA EDITAR
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            await using var conexion = _conexion.ObtenerConexion();
            await conexion.OpenAsync();

            string sql = "SELECT * FROM estudiantes WHERE estudiante_id = @id";

            await using var comando = new MySqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@id", id);

            await using var lector = await comando.ExecuteReaderAsync();

            if (await lector.ReadAsync())
            {
                Estudiante estudiante = new Estudiante
                {
                    EstudianteId = lector.GetInt32("estudiante_id"),
                    Nombre = lector.GetString("nombre"),
                    Apellido = lector.GetString("apellido"),
                    Email = lector.GetString("email"),
                    FechaNacimiento = lector.GetDateTime("fecha_nacimiento")
                };

                return View(estudiante);
            }

            return NotFound();
        }

        // ACTUALIZAR ESTUDIANTE
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(Estudiante estudiante)
        {
            if (string.IsNullOrWhiteSpace(estudiante.Nombre) ||
                string.IsNullOrWhiteSpace(estudiante.Apellido) ||
                string.IsNullOrWhiteSpace(estudiante.Email))
            {
                ModelState.AddModelError("", "Todos los campos son obligatorios.");
                return View(estudiante);
            }

            try
            {
                await using var conexion = _conexion.ObtenerConexion();
                await conexion.OpenAsync();

                string sql = @"UPDATE estudiantes SET
                    nombre = @nombre,
                    apellido = @apellido,
                    email = @email,
                    fecha_nacimiento = @fecha_nacimiento
                    WHERE estudiante_id = @id";

                await using var comando = new MySqlCommand(sql, conexion);

                comando.Parameters.AddWithValue("@id", estudiante.EstudianteId);
                comando.Parameters.AddWithValue("@nombre", estudiante.Nombre);
                comando.Parameters.AddWithValue("@apellido", estudiante.Apellido);
                comando.Parameters.AddWithValue("@email", estudiante.Email);
                comando.Parameters.AddWithValue("@fecha_nacimiento",
                    estudiante.FechaNacimiento);

                await comando.ExecuteNonQueryAsync();

                return RedirectToAction("Index");
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                ModelState.AddModelError("Email",
                    "Este correo ya pertenece a otro estudiante.");
                return View(estudiante);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar: " + ex.Message);
                return View(estudiante);
            }
        }
   
     

// ELIMINAR ESTUDIANTE
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Eliminar(int id)
{
    try
    {
        await using var conexion = _conexion.ObtenerConexion();

        await conexion.OpenAsync();

        string sql = "DELETE FROM estudiantes WHERE estudiante_id = @id";

        await using var comando = new MySqlCommand(sql, conexion);

        comando.Parameters.AddWithValue("@id", id);

        int filas = await comando.ExecuteNonQueryAsync();

        TempData["Mensaje"] = filas > 0
            ? "Estudiante eliminado correctamente."
            : "No se encontró el estudiante.";
    }
    catch (MySqlException ex) when (ex.Number == 1451)
    {
        TempData["Mensaje"] =
            "No se puede eliminar este estudiante porque tiene inscripciones registradas.";
    }
    catch (Exception)
    {
        TempData["Mensaje"] =
            "Ocurrió un error al eliminar el estudiante.";
    }

    return RedirectToAction("Index");
}

    }
}