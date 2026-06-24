using System;
using System.Collections.Generic;
using System.Text;

using Academico.Common.Responses;
using Academico.DTOs;

namespace Academico.Common.Interfaces
{
    public interface ICursoService
    {
        Task<Response<IEnumerable<CursoResponseDTO>>> ObtenerTodosAsync();
        Task<Response<CursoResponseDTO>> ObtenerPorIdAsync(int id);
        Task<Response<CursoResponseDTO>> CrearAsync(CursoCreateDTO dto);
        Task<Response<CursoResponseDTO>> ActualizarAsync(int id, CursoUpdateDTO dto);
        Task<Response<bool>> EliminarAsync(int id);
    }
}