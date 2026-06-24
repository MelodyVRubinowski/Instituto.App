using System;
using System.Collections.Generic;
using System.Text;
using Academico.Entities;

namespace Academico.Common.Interfaces
{
    public interface ICursoRepository : IGenericRepository<Curso>
    {
        Task<bool> ExisteNombreAsync(string nombre);
        Task<int> ObtenerMatriculadosAsync(int cursoId);
    }
}