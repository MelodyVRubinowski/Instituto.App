using System.ComponentModel.DataAnnotations;

using System.ComponentModel.DataAnnotations;

namespace Academico.Entities
{
    public class Curso
    {
        public int Id { get; set; }
        [Required][MaxLength(150)] public string Nombre { get; set; } = string.Empty;
        [Required][MaxLength(500)] public string Descripcion { get; set; } = string.Empty;
        [Required][Range(1, 1000)] public int CupoMaximo { get; set; }
        public bool Estado { get; set; } = true;
        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
    }
}