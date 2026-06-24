using AutoMapper;
using Academico.DTOs;
using Academico.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Academico.Services.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<EstudianteCreateDTO, Estudiante>();
            CreateMap<EstudianteUpdateDTO, Estudiante>();

            CreateMap<Estudiante, EstudianteResponseDTO>();
            CreateMap<CursoCreateDTO, Curso>();
            CreateMap<CursoUpdateDTO, Curso>();

            CreateMap<Curso, CursoResponseDTO>();

            CreateMap<MatriculaCreateDTO, Matricula>();

            
            CreateMap<Matricula, MatriculaResponseDTO>()
                .ForMember(dest => dest.NombreEstudiante,
                           opt => opt.MapFrom(src => $"{src.Estudiante.Nombre} {src.Estudiante.PrimerApellido}"))
                .ForMember(dest => dest.NombreCurso,
                           opt => opt.MapFrom(src => src.Curso.Nombre));
        }
    }
}