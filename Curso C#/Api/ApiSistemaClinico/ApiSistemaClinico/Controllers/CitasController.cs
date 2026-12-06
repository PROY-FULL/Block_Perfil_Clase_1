using ApiSistemaClinico.DTOs;
using ApiSistemaClinico.Interfaz;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiSistemaClinico.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[Controller]")]
    public class CitasController:ControllerBase
    {
        private readonly ICitas _citas;

        public CitasController(ICitas citas)
        {
            _citas = citas;
        }

        [HttpGet]
        public async Task<IActionResult> getCitas()
        {
            var idUsuario = User.FindFirst("IdUsuario")?.Value;
            var result = await _citas.getCitas();
            return Ok(result);
        }

        [HttpGet("totalcitas")]
        public async Task<IActionResult> getTotalCitas()
        {
            var result = await _citas.getTotalCitas();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> insertarCitas(CitasRegistrarDTOs cita)
        {
            int result = await _citas.insertarCitas(cita);

            if(result == 0)
            {
                BadRequest("Error no se registro la Cita");

            }

            return Ok();
        }

        [HttpGet("citas-medicas")]
        public async Task<IActionResult> getCitaMedicas()
        {
            var result = await _citas.getCitasMedicas();
            return Ok(result);
        }

    }
}
