using ApiSistemaClinico.Data;
using ApiSistemaClinico.DTOs;
using ApiSistemaClinico.Interfaz;
using ApiSistemaClinico.Models;
using Microsoft.AspNet.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ApiSistemaClinico.Servicios
{
    public class LoginServices: ILogin
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IConfiguration _config;
        public LoginServices(ApplicationDbContext context, IPasswordHasher passwordHasher, IConfiguration config)
        {
            _context = context;
            _passwordHasher = passwordHasher;
            _config = config;
        }

        public async Task<string> Login(LoginDTOs usuario)
        {
            var usuarioDb = await _context.Usuarios.Where(u => u.Correo == usuario.Email && u.Activo == true).FirstOrDefaultAsync(); //10

            var resultado = _passwordHasher.VerifyHashedPassword(
              usuarioDb.Password,
              usuario.Password);

            if (resultado == PasswordVerificationResult.Success)
            {
                return  GenerarToken(usuario.Email, usuarioDb.IdUsuario, usuarioDb.NombreUsuario);

                //return new token;
            }
            /*else
            {



                _context.Entry(usuarioDb).State = EntityState.Modified;
                _context.SaveChangesAsync();


            }*/


            return "";
        }

        public string GenerarToken(string Email, int IdUSuario, string Nombre)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim("Email",Email),
                new Claim("IdUsuario",IdUSuario.ToString()),
                new Claim("Nombre",Nombre)
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: creds
                );


            return new JwtSecurityTokenHandler().WriteToken(token);

        }
    }
}
