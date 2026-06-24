using Academico.Common.Interfaces;
using Academico.Data;
using Academico.Repository;
using Academico.Services;
using Academico.Services.Mapping;
using Microsoft.EntityFrameworkCore;

namespace Academico.Api.Extensions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
             services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

          
            //.AddAutoMapper(typeof(MappingProfile));
            services.AddAutoMapper(cfg => { }, typeof(MappingProfile));

            services.AddScoped<IEstudianteRepository, EstudianteRepository>();
            services.AddScoped<ICursoRepository, CursoRepository>();
            services.AddScoped<IMatriculaRepository, MatriculaRepository>();

            services.AddScoped<IEstudianteService, EstudianteService>();
            services.AddScoped<ICursoService, CursoService>();
            services.AddScoped<IMatriculaService, MatriculaService>();

            return services;
        }
    }
}