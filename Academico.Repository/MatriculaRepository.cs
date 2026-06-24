using System;
using System.Collections.Generic;
using System.Text;
using Academico.Common.Interfaces;
using Academico.Data;
using Academico.Entities;
using Microsoft.EntityFrameworkCore;

namespace Academico.Repository
{
    public class MatriculaRepository : IMatriculaRepository
    {
        private readonly ApplicationDbContext _context;

        public MatriculaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Matricula>> ObtenerTodosAsync()
        {
            return await _context.Matriculas
                .AsNoTracking()
                .Include(m => m.Estudiante)
                .Include(m => m.Curso)
                .Where(m => m.Estado == true)
                .ToListAsync();
        }

        public async Task<Matricula> ObtenerPorIdAsync(int id)
        {
            return await _context.Matriculas
                .AsNoTracking()
                .Include(m => m.Estudiante)
                .Include(m => m.Curso)
                .FirstOrDefaultAsync(m => m.Id == id && m.Estado == true);
        }

        public async Task<Matricula> CrearAsync(Matricula entity)
        {
            _context.Matriculas.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Matricula> ActualizarAsync(Matricula entity)
        {
            _context.Matriculas.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var matricula = await _context.Matriculas.FindAsync(id);
            if (matricula == null) return false;
            matricula.Estado = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExisteMatriculaAsync(int estudianteId, int cursoId)
        {
            return await _context.Matriculas
                .AnyAsync(m => m.EstudianteId == estudianteId
                            && m.CursoId == cursoId
                            && m.Estado == true);
        }
    }
}