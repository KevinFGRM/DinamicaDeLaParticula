using DinamicaDeLaParticula.Models.DTOs;
using DinamicaDeLaParticula.Services;
using Microsoft.AspNetCore.Mvc;

namespace DinamicaDeLaParticula.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SimulacionesController : ControllerBase
    {
        private readonly SimulacionesService _service;

        public SimulacionesController(SimulacionesService service)
        {
            _service = service;
        }
        [HttpGet]
        public IActionResult GetAllSimulaciones()
        {
            var simulaciones = _service.ObtenerTodasSimulaciones();
            return Ok(simulaciones);
        }
        [HttpPost]
        public IActionResult GuardarSimulacion(SimulacionDTO sim)
        {
            _service.GuardarConfiguracion(sim);
            return Ok();
        }
        [HttpPut]
        public IActionResult ObtenerGraficas(SimulacionDTO dto)
        {
            var graficas = _service.ObtenerResultados(dto);
            return Ok(graficas);
        }
    }
}
