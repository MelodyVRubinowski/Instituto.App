using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel.DataAnnotations;

namespace Academico.Entities
{
    public class Estudiante
    {
        public int Id { get; set; }
        [Required][MaxLength(20)] public string Cedula { get; set; } = string.Empty;
        [Required][MaxLength(100)] public string Nombre { get; set; } = string.Empty;
        [Required][MaxLength(100)] public string PrimerApellido { get; set; } = string.Empty;
        [MaxLength(100)] public string SegundoApellido { get; set; } = string.Empty;
        [Required][EmailAddress][MaxLength(150)] public string CorreoElectronico { get; set; } = string.Empty;
        [MaxLength(20)] public string Telefono { get; set; } = string.Empty;
        public bool Estado { get; set; } = true;
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
    }
}