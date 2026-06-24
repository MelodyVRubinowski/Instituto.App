using Academico.Common.Interfaces;
using Academico.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace AcademicoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CursosController : ControllerBase
    {
        private readonly ICursoService _service;
        public CursosController(ICursoService service) => _service = service;

        [HttpGet] public async Task<IActionResult> Get() => Ok(await _service.ObtenerTodosAsync());
        [HttpGet("{id}")] public async Task<IActionResult> Get(int id) => Ok(await _service.ObtenerPorIdAsync(id));
        [HttpPost] public async Task<IActionResult> Post(CursoCreateDTO dto) => Ok(await _service.CrearAsync(dto));
        [HttpPut("{id}")] public async Task<IActionResult> Put(int id, CursoUpdateDTO dto) => Ok(await _service.ActualizarAsync(id, dto));
        [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) => Ok(await _service.EliminarAsync(id));
    }
    public class CursoController
    {
    }
}
