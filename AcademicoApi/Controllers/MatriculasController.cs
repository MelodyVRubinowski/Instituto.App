using Academico.Common.Interfaces;
using Academico.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace AcademicoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatriculasController : ControllerBase
    {
        private readonly IMatriculaService _service;
        public MatriculasController(IMatriculaService service) => _service = service;

        [HttpGet] public async Task<IActionResult> Get() => Ok(await _service.ObtenerTodosAsync());
        [HttpGet("{id}")] public async Task<IActionResult> Get(int id) => Ok(await _service.ObtenerPorIdAsync(id));
        [HttpPost] public async Task<IActionResult> Post(MatriculaCreateDTO dto) => Ok(await _service.CrearAsync(dto));
    }
    
}
