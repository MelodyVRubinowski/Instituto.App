using System;
using System.Collections.Generic;
using System.Text;

using Academico.Common.Responses;
using Academico.DTOs;

namespace Academico.Common.Interfaces
{
    public interface IEstudianteService
    {
        Task<Response<IEnumerable<EstudianteResponseDTO>>> ObtenerTodosAsync();
        Task<Response<EstudianteResponseDTO>> ObtenerPorIdAsync(int id);
        Task<Response<EstudianteResponseDTO>> CrearAsync(EstudianteCreateDTO dto);
        Task<Response<EstudianteResponseDTO>> ActualizarAsync(int id, EstudianteUpdateDTO dto);
        Task<Response<bool>> EliminarAsync(int id);
    }
}