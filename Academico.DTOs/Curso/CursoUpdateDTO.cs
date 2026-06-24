using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.DTOs
{
    public class CursoUpdateDTO
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int CupoMaximo { get; set; }
    }
}