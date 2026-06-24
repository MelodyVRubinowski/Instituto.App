using System;
using System.Collections.Generic;
using System.Text;
using Academico.Common.Interfaces;
using Academico.Common.Responses;
using Academico.DTOs;
using Academico.Entities;

namespace Academico.Services
{
    public class CursoService : ICursoService
    {
        private readonly ICursoRepository _repository;

        public CursoService(ICursoRepository repository)
        {
            _repository = repository;
        }

        public async Task<Response<IEnumerable<CursoResponseDTO>>> ObtenerTodosAsync()
        {
            var cursos = await _repository.ObtenerTodosAsync();
            var dto = cursos.Select(c => new CursoResponseDTO
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Descripcion = c.Descripcion,
                CupoMaximo = c.CupoMaximo,
                Estado = c.Estado,
                FechaCreacion = c.FechaCreacion
            });
            return new Response<IEnumerable<CursoResponseDTO>>
            {
                Success = true,
                Message = "Consulta realizada correctamente.",
                Data = dto
            };
        }

        public async Task<Response<CursoResponseDTO>> ObtenerPorIdAsync(int id)
        {
            var curso = await _repository.ObtenerPorIdAsync(id);
            if (curso == null)
                return new Response<CursoResponseDTO>
                {
                    Success = false,
                    Message = "Curso no encontrado."
                };

            return new Response<CursoResponseDTO>
            {
                Success = true,
                Message = "Consulta realizada correctamente.",
                Data = new CursoResponseDTO
                {
                    Id = curso.Id,
                    Nombre = curso.Nombre,
                    Descripcion = curso.Descripcion,
                    CupoMaximo = curso.CupoMaximo,
                    Estado = curso.Estado,
                    FechaCreacion = curso.FechaCreacion
                }
            };
        }

        public async Task<Response<CursoResponseDTO>> CrearAsync(CursoCreateDTO dto)
        {
            if (dto.CupoMaximo <= 0)
                return new Response<CursoResponseDTO>
                {
                    Success = false,
                    Message = "El cupo máximo debe ser mayor que cero."
                };

            if (await _repository.ExisteNombreAsync(dto.Nombre))
                return new Response<CursoResponseDTO>
                {
                    Success = false,
                    Message = "Ya existe un curso con ese nombre."
                };

            var curso = new Curso
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                CupoMaximo = dto.CupoMaximo
            };

            var creado = await _repository.CrearAsync(curso);
            return new Response<CursoResponseDTO>
            {
                Success = true,
                Message = "Curso creado correctamente.",
                Data = new CursoResponseDTO
                {
                    Id = creado.Id,
                    Nombre = creado.Nombre,
                    Descripcion = creado.Descripcion,
                    CupoMaximo = creado.CupoMaximo,
                    Estado = creado.Estado,
                    FechaCreacion = creado.FechaCreacion
                }
            };
        }

        public async Task<Response<CursoResponseDTO>> ActualizarAsync(int id, CursoUpdateDTO dto)
        {
            var curso = await _repository.ObtenerPorIdAsync(id);
            if (curso == null)
                return new Response<CursoResponseDTO>
                {
                    Success = false,
                    Message = "Curso no encontrado."
                };

            if (dto.CupoMaximo <= 0)
                return new Response<CursoResponseDTO>
                {
                    Success = false,
                    Message = "El cupo máximo debe ser mayor que cero."
                };

            if (await _repository.ExisteNombreAsync(dto.Nombre) && curso.Nombre != dto.Nombre)
                return new Response<CursoResponseDTO>
                {
                    Success = false,
                    Message = "Ya existe un curso con ese nombre."
                };

            curso.Nombre = dto.Nombre;
            curso.Descripcion = dto.Descripcion;
            curso.CupoMaximo = dto.CupoMaximo;

            var actualizado = await _repository.ActualizarAsync(curso);
            return new Response<CursoResponseDTO>
            {
                Success = true,
                Message = "Curso actualizado correctamente.",
                Data = new CursoResponseDTO
                {
                    Id = actualizado.Id,
                    Nombre = actualizado.Nombre,
                    Descripcion = actualizado.Descripcion,
                    CupoMaximo = actualizado.CupoMaximo,
                    Estado = actualizado.Estado,
                    FechaCreacion = actualizado.FechaCreacion
                }
            };
        }

        public async Task<Response<bool>> EliminarAsync(int id)
        {
            var resultado = await _repository.EliminarAsync(id);
            if (!resultado)
                return new Response<bool>
                {
                    Success = false,
                    Message = "Curso no encontrado."
                };

            return new Response<bool>
            {
                Success = true,
                Message = "Curso eliminado correctamente.",
                Data = true
            };
        }
    }
}