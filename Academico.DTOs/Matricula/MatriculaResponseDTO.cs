using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.DTOs
{
    public class MatriculaResponseDTO
    {
        public int Id { get; set; }
        public int EstudianteId { get; set; }
        public int CursoId { get; set; }
        public DateTime FechaMatricula { get; set; }
        public bool Estado { get; set; }
        public string NombreEstudiante { get; set; }
        public string CedulaEstudiante { get; set; }
        public string NombreCurso { get; set; }
    }
}