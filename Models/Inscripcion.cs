using System;

namespace GestionCursos.Models
{
    public class Inscripcion
    {
        public int InscripcionId { get; set; }

        public int CursoId { get; set; }

        public int EstudianteId { get; set; }

        public DateTime FechaInscripcion { get; set; }
    }
}