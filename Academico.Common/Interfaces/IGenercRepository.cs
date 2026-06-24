using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Common.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> ObtenerTodosAsync();

        Task<T?> ObtenerPorIdAsync(int id);

        Task<T> CrearAsync(T entidad);

        Task<T> ActualizarAsync(T entidad);

        Task<bool> EliminarAsync(int id);
    }
}