using System;
using System.Collections.Generic;
using System.Text;

using Academico.Common.Interfaces;
using Academico.Data;
using Academico.Entities;
using Microsoft.EntityFrameworkCore;

namespace Academico.Repository
{
    public class EstudianteRepository : IEstudianteRepository
    {
        private readonly ApplicationDbContext _context;

        public EstudianteRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Estudiante>> ObtenerTodosAsync()
        {
            return await _context.Estudiantes
                .AsNoTracking()
                .Where(e => e.Estado == true)
                .ToListAsync();
        }

        public async Task<Estudiante> ObtenerPorIdAsync(int id)
        {
            return await _context.Estudiantes
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id && e.Estado == true);
        }

        public async Task<Estudiante> CrearAsync(Estudiante entity)
        {
            _context.Estudiantes.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Estudiante> ActualizarAsync(Estudiante entity)
        {
            _context.Estudiantes.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var estudiante = await _context.Estudiantes.FindAsync(id);
            if (estudiante == null) return false;
            estudiante.Estado = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExisteCedulaAsync(string cedula)
        {
            return await _context.Estudiantes
                .AnyAsync(e => e.Cedula == cedula && e.Estado == true);
        }

        public async Task<bool> ExisteCorreoAsync(string correo)
        {
            return await _context.Estudiantes
                .AnyAsync(e => e.CorreoElectronico == correo && e.Estado == true);
        }
    }
}