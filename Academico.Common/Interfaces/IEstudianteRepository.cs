using System;
using System.Collections.Generic;
using System.Text;

using Academico.Entities;

namespace Academico.Common.Interfaces
{
    public interface IEstudianteRepository : IGenericRepository<Estudiante>
    {
        Task<bool> ExisteCedulaAsync(string cedula);
        Task<bool> ExisteCorreoAsync(string correo);
    }
}