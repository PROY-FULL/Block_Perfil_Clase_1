using ApiSistemaClinico.DTOs;
using ApiSistemaClinico.Interfaz;
using ApiSistemaClinico.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ApiSistemaClinico.Controllers
{

    [ApiController]
    [Route("api/[Controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly IUsuarios _usuarios;
        public UsuariosController(IUsuarios usuario)
        {
            _usuarios = usuario;
        }
        [HttpGet]
        public async Task<IActionResult> getUsuarios()
        {
            var usuario = await _usuarios.getUsuarios(); //Select *from usuarios
            return Ok(usuario);
        }

        [HttpPost]
        public async Task<IActionResult> insertUsuario(UsuarioDTOs usuarioDTO)
        {
            int result = await _usuarios.InsertUsuario(usuarioDTO);

            if (result == 0)
            {
                BadRequest("Error no se registro la Cita");

            }

            return Ok();

        }
    }
}
