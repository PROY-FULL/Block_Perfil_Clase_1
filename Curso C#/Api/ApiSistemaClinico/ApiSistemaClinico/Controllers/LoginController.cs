using ApiSistemaClinico.DTOs;
using ApiSistemaClinico.Interfaz;
using ApiSistemaClinico.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiSistemaClinico.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class LoginController : ControllerBase
    {
        private readonly ILogin _login;
        public LoginController(ILogin login)
        {
            _login = login;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTOs usuario)
        {
            var idUsuario = User.FindFirst("IdUsuario")?.Value;
            /*
                 TAREA VALIDAR LA FECHA POR EJEMPLO SI LA FECHA DE HOY ES IGUAL A LA QUE FECHA DE ULTIMA ACTULIZACION 
                 */
            //  
            //feecha del dia de hoy  sea mayor a la fecha de ultima actulizacion
            var token = await _login.Login(usuario);
            //Validar que el correo o el usuario no exista 
            if (token == "")
            {
                return Unauthorized("Datos no validos");
            }

            return Ok(token);

            //Colocarlo aca
            //if((usuarioDb.FechaActualizacion < DateTime.Today) && usuarioDb.Intentos > 0)
            //{
            //    //hacer actulizacion 
            //}






        }
    }
}
