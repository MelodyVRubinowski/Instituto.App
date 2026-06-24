using System;
using System.Collections.Generic;
using System.Text;
using Academico.Common.Interfaces;
using Academico.Common.Responses;
using Academico.DTOs;
using Academico.Entities;

namespace Academico.Services
{
    public class EstudianteService : IEstudianteService
    {
        private readonly IEstudianteRepository _repository;

        public EstudianteService(IEstudianteRepository repository)
        {
            _repository = repository;
        }

        public async Task<Response<IEnumerable<EstudianteResponseDTO>>> ObtenerTodosAsync()
        {
            var estudiantes = await _repository.ObtenerTodosAsync();
            var dto = estudiantes.Select(e => new EstudianteResponseDTO
            {
                Id = e.Id,
                Cedula = e.Cedula,
                Nombre = e.Nombre,
                PrimerApellido = e.PrimerApellido,
                SegundoApellido = e.SegundoApellido,
                CorreoElectronico = e.CorreoElectronico,
                Telefono = e.Telefono,
                Estado = e.Estado,
                FechaCreacion = e.FechaCreacion
            });
            return new Response<IEnumerable<EstudianteResponseDTO>>
            {
                Success = true,
                Message = "Consulta realizada correctamente.",
                Data = dto
            };
        }

        public async Task<Response<EstudianteResponseDTO>> ObtenerPorIdAsync(int id)
        {
            var estudiante = await _repository.ObtenerPorIdAsync(id);
            if (estudiante == null)
                return new Response<EstudianteResponseDTO>
                {
                    Success = false,
                    Message = "Estudiante no encontrado."
                };

            var dto = new EstudianteResponseDTO
            {
                Id = estudiante.Id,
                Cedula = estudiante.Cedula,
                Nombre = estudiante.Nombre,
                PrimerApellido = estudiante.PrimerApellido,
                SegundoApellido = estudiante.SegundoApellido,
                CorreoElectronico = estudiante.CorreoElectronico, 
                Telefono = estudiante.Telefono,
                Estado = estudiante.Estado,
                FechaCreacion = estudiante.FechaCreacion
            };
            return new Response<EstudianteResponseDTO>
            {
                Success = true,
                Message = "Consulta realizada correctamente.",
                Data = dto
            };
        }

        public async Task<Response<EstudianteResponseDTO>> CrearAsync(EstudianteCreateDTO dto)
        {
            if (await _repository.ExisteCedulaAsync(dto.Cedula))
                return new Response<EstudianteResponseDTO>
                {
                    Success = false,
                    Message = "La cédula ya está registrada."
                };

            if (await _repository.ExisteCorreoAsync(dto.CorreoElectronico))
                return new Response<EstudianteResponseDTO>
                {
                    Success = false,
                    Message = "El correo electrónico ya está registrado."
                };

            var estudiante = new Estudiante
            {
                Cedula = dto.Cedula,
                Nombre = dto.Nombre,
                PrimerApellido = dto.PrimerApellido,
                SegundoApellido = dto.SegundoApellido,
                CorreoElectronico = dto.CorreoElectronico,
                Telefono = dto.Telefono
            };

            var creado = await _repository.CrearAsync(estudiante);
            return new Response<EstudianteResponseDTO>
            {
                Success = true,
                Message = "Estudiante creado correctamente.",
                Data = new EstudianteResponseDTO
                {
                    Id = creado.Id,
                    Cedula = creado.Cedula,
                    Nombre = creado.Nombre,
                    PrimerApellido = creado.PrimerApellido,
                    SegundoApellido = creado.SegundoApellido,
                    CorreoElectronico = creado.CorreoElectronico,
                    Telefono = creado.Telefono,
                    Estado = creado.Estado,
                    FechaCreacion = creado.FechaCreacion
                }
            };
        }

        public async Task<Response<EstudianteResponseDTO>> ActualizarAsync(int id, EstudianteUpdateDTO dto)
        {
            var estudiante = await _repository.ObtenerPorIdAsync(id);
            if (estudiante == null)
                return new Response<EstudianteResponseDTO>
                {
                    Success = false,
                    Message = "Estudiante no encontrado."
                };

            if (await _repository.ExisteCorreoAsync(dto.CorreoElectronico)
                && estudiante.CorreoElectronico != dto.CorreoElectronico)
                return new Response<EstudianteResponseDTO>
                {
                    Success = false,
                    Message = "El correo electrónico ya está registrado."
                };

            estudiante.Nombre = dto.Nombre;
            estudiante.PrimerApellido = dto.PrimerApellido;
            estudiante.SegundoApellido = dto.SegundoApellido;
            estudiante.CorreoElectronico = dto.CorreoElectronico;
            estudiante.Telefono = dto.Telefono;

            var actualizado = await _repository.ActualizarAsync(estudiante);
            return new Response<EstudianteResponseDTO>
            {
                Success = true,
                Message = "Estudiante actualizado correctamente.",
                Data = new EstudianteResponseDTO
                {
                    Id = actualizado.Id,
                    Cedula = actualizado.Cedula,
                    Nombre = actualizado.Nombre,
                    PrimerApellido = actualizado.PrimerApellido,
                    SegundoApellido = actualizado.SegundoApellido,
                    CorreoElectronico = actualizado.CorreoElectronico,
                    Telefono = actualizado.Telefono,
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
                    Message = "Estudiante no encontrado."
                };

            return new Response<bool>
            {
                Success = true,
                Message = "Estudiante eliminado correctamente.",
                Data = true
            };
        }
    }
}