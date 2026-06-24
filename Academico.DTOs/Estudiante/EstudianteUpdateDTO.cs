using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.DTOs
{
    public class EstudianteUpdateDTO
    {
        public string Nombre { get; set; }
        public string PrimerApellido { get; set; }
        public string SegundoApellido { get; set; }
        public string CorreoElectronico { get; set; }
        public string Telefono { get; set; }
    }
}