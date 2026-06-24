using Academico.Common.Interfaces;
using Academico.Data;
using Academico.Entities;
using Microsoft.EntityFrameworkCore;

namespace Academico.Repository
{
    public class CursoRepository : ICursoRepository
    {
        private readonly ApplicationDbContext _context;

        public CursoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Curso>> ObtenerTodosAsync()
        {
            return await _context.Cursos
                .AsNoTracking()
                .Where(c => c.Estado == true)
                .ToListAsync();
        }

        public async Task<Curso> ObtenerPorIdAsync(int id)
        {
            return await _context.Cursos
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id && c.Estado == true);
        }

        public async Task<Curso> CrearAsync(Curso entity)
        {
            _context.Cursos.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<Curso> ActualizarAsync(Curso entity)
        {
            _context.Cursos.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var curso = await _context.Cursos.FindAsync(id);
            if (curso == null) return false;
            curso.Estado = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExisteNombreAsync(string nombre)
        {
            return await _context.Cursos
                .AnyAsync(c => c.Nombre == nombre && c.Estado == true);
        }

        public async Task<int> ObtenerMatriculadosAsync(int cursoId)
        {
            return await _context.Matriculas
                .CountAsync(m => m.CursoId == cursoId && m.Estado == true);
        }
    }
}