using Academico.Common.Interfaces;
using Academico.Common.Responses;
using Academico.DTOs;
using Academico.Services;
using Microsoft.AspNetCore.Mvc;

namespace Academico.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstudiantesController : ControllerBase
    {
        private readonly IEstudianteService _service;
        public EstudiantesController(IEstudianteService service) => _service = service;

        [HttpGet] public async Task<IActionResult> Get() => Ok(await _service.ObtenerTodosAsync());
        [HttpGet("{id}")] public async Task<IActionResult> Get(int id) => Ok(await _service.ObtenerPorIdAsync(id));
        [HttpPost] public async Task<IActionResult> Post(EstudianteCreateDTO dto) => Ok(await _service.CrearAsync(dto));
        [HttpPut("{id}")] public async Task<IActionResult> Put(int id, EstudianteUpdateDTO dto) => Ok(await _service.ActualizarAsync(id, dto));
        [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) => Ok(await _service.EliminarAsync(id));
    }
}