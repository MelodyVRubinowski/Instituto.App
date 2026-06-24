using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel.DataAnnotations;

namespace Academico.Entities
{
    public class Matricula
    {
        public int Id { get; set; }
        [Required] public int EstudianteId { get; set; }
        [Required] public int CursoId { get; set; }
        public DateTime FechaMatricula { get; set; } = DateTime.Now;
        public bool Estado { get; set; } = true;

        public Estudiante Estudiante { get; set; } = null!;
        public Curso Curso { get; set; } = null!;
    }
}