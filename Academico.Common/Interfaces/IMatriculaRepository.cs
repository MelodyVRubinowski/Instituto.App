using System;
using System.Collections.Generic;
using System.Text;

using Academico.Entities;

namespace Academico.Common.Interfaces
{
    public interface IMatriculaRepository : IGenericRepository<Matricula>
    {
        Task<bool> ExisteMatriculaAsync(int estudianteId, int cursoId);
    }
}