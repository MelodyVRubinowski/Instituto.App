using System;
using System.Collections.Generic;
using System.Text;
using Academico.Common.Interfaces;
using Academico.Common.Responses;
using Academico.DTOs;
using Academico.Entities;

namespace Academico.Services
{
    public class MatriculaService : IMatriculaService
    {
        private readonly IMatriculaRepository _matriculaRepository;
        private readonly IEstudianteRepository _estudianteRepository;
        private readonly ICursoRepository _cursoRepository;

        public MatriculaService(
            IMatriculaRepository matriculaRepository,
            IEstudianteRepository estudianteRepository,
            ICursoRepository cursoRepository)
        {
            _matriculaRepository = matriculaRepository;
            _estudianteRepository = estudianteRepository;
            _cursoRepository = cursoRepository;
        }

        public async Task<Response<IEnumerable<MatriculaResponseDTO>>> ObtenerTodosAsync()
        {
            var matriculas = await _matriculaRepository.ObtenerTodosAsync();
            var dto = matriculas.Select(m => new MatriculaResponseDTO
            {
                Id = m.Id,
                EstudianteId = m.EstudianteId,
                CursoId = m.CursoId,
                FechaMatricula = m.FechaMatricula,
                Estado = m.Estado,
                NombreEstudiante = m.Estudiante.Nombre + " " + m.Estudiante.PrimerApellido,
                CedulaEstudiante = m.Estudiante.Cedula,
                NombreCurso = m.Curso.Nombre
            });
            return new Response<IEnumerable<MatriculaResponseDTO>>
            {
                Success = true,
                Message = "Consulta realizada correctamente.",
                Data = dto
            };
        }

        public async Task<Response<MatriculaResponseDTO>> ObtenerPorIdAsync(int id)
        {
            var matricula = await _matriculaRepository.ObtenerPorIdAsync(id);
            if (matricula == null)
                return new Response<MatriculaResponseDTO>
                {
                    Success = false,
                    Message = "Matrícula no encontrada."
                };

            return new Response<MatriculaResponseDTO>
            {
                Success = true,
                Message = "Consulta realizada correctamente.",
                Data = new MatriculaResponseDTO
                {
                    Id = matricula.Id,
                    EstudianteId = matricula.EstudianteId,
                    CursoId = matricula.CursoId,
                    FechaMatricula = matricula.FechaMatricula,
                    Estado = matricula.Estado,
                    NombreEstudiante = matricula.Estudiante.Nombre + " " + matricula.Estudiante.PrimerApellido,
                    CedulaEstudiante = matricula.Estudiante.Cedula,
                    NombreCurso = matricula.Curso.Nombre
                }
            };
        }

        public async Task<Response<MatriculaResponseDTO>> CrearAsync(MatriculaCreateDTO dto)
        {
            var estudiante = await _estudianteRepository.ObtenerPorIdAsync(dto.EstudianteId);
            if (estudiante == null)
                return new Response<MatriculaResponseDTO>
                {
                    Success = false,
                    Message = "El estudiante no existe."
                };

            if (!estudiante.Estado)
                return new Response<MatriculaResponseDTO>
                {
                    Success = false,
                    Message = "El estudiante no está activo."
                };

            var curso = await _cursoRepository.ObtenerPorIdAsync(dto.CursoId);
            if (curso == null)
                return new Response<MatriculaResponseDTO>
                {
                    Success = false,
                    Message = "El curso no existe."
                };

            if (!curso.Estado)
                return new Response<MatriculaResponseDTO>
                {
                    Success = false,
                    Message = "El curso no está activo."
                };

            if (await _matriculaRepository.ExisteMatriculaAsync(dto.EstudianteId, dto.CursoId))
                return new Response<MatriculaResponseDTO>
                {
                    Success = false,
                    Message = "El estudiante ya está matriculado en este curso."
                };

            var matriculados = await _cursoRepository.ObtenerMatriculadosAsync(dto.CursoId);
            if (matriculados >= curso.CupoMaximo)
                return new Response<MatriculaResponseDTO>
                {
                    Success = false,
                    Message = "El curso ha alcanzado su cupo máximo."
                };

            var matricula = new Matricula
            {
                EstudianteId = dto.EstudianteId,
                CursoId = dto.CursoId
            };

            var creada = await _matriculaRepository.CrearAsync(matricula);
            return new Response<MatriculaResponseDTO>
            {
                Success = true,
                Message = "Matrícula creada correctamente.",
                Data = new MatriculaResponseDTO
                {
                    Id = creada.Id,
                    EstudianteId = creada.EstudianteId,
                    CursoId = creada.CursoId,
                    FechaMatricula = creada.FechaMatricula,
                    Estado = creada.Estado,
                    NombreEstudiante = estudiante.Nombre + " " + estudiante.PrimerApellido,
                    CedulaEstudiante = estudiante.Cedula,
                    NombreCurso = curso.Nombre
                }
            };
        }
    }
}