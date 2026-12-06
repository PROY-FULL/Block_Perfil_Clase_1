using ApiSistemaClinico.Data;
using ApiSistemaClinico.DTOs;
using ApiSistemaClinico.Interfaz;
using ApiSistemaClinico.Models;
using Microsoft.AspNet.Identity;
using Microsoft.EntityFrameworkCore;

namespace ApiSistemaClinico.Servicios
{
    public class UsuariosServices : IUsuarios
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _config;
        private readonly IPasswordHasher _passwordHasher;
        public UsuariosServices(ApplicationDbContext context,  IConfiguration config, IPasswordHasher passwordHasher)
        {
            _context = context;
            _config = config;
            _passwordHasher = passwordHasher;
        }

        public async Task<List<Usuarios>> getUsuarios()
        {
            var usuario = await _context.Usuarios.ToListAsync(); //Select *from usuarios
            return usuario;
        }

        public async Task<int> InsertUsuario(UsuarioDTOs usuarioDTO)
        {
            try
            {
                Usuarios usuario = new Usuarios();

 
                usuario.NombreUsuario = usuarioDTO.Nombre;
                usuario.Correo = usuarioDTO.Email;
                usuario.Usuario = usuarioDTO.Usuario;
                usuario.Activo = true;

                usuario.Password = _passwordHasher.HashPassword(usuarioDTO.Password);
                _context.Usuarios.Add(usuario);
                await _context.SaveChangesAsync();

                return usuario.IdUsuario;
            }
            catch (Exception ex)
            {
                 throw new Exception("Hubo un error al realizar la busqueda de doctores");
            }
        }
    }
}
