using ApiSistemaClinico.DTOs;
using ApiSistemaClinico.Interfaz;
using Microsoft.AspNetCore.Mvc;

namespace ApiSistemaClinico.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ConsultaController:ControllerBase
    {
        private readonly IConsulta _consultas;
        public ConsultaController(IConsulta consultas )
        {
            _consultas = consultas;

        }

        [HttpPost]
        public async Task<IActionResult> insertConsultas(ConsultaDTOs consulta)
        {
            int result = await _consultas.insertConsultas(consulta);
            if (result == 0)
                BadRequest("Error no se registro la consulta");

            return Ok(result);

        }
    }
}
