using System;
using System.Collections.Generic;
using System.Text;

using Academico.Common.Responses;
using Academico.DTOs;

namespace Academico.Common.Interfaces
{
    public interface IMatriculaService
    {
        Task<Response<IEnumerable<MatriculaResponseDTO>>> ObtenerTodosAsync();
        Task<Response<MatriculaResponseDTO>> ObtenerPorIdAsync(int id);
        Task<Response<MatriculaResponseDTO>> CrearAsync(MatriculaCreateDTO dto);
    }
}