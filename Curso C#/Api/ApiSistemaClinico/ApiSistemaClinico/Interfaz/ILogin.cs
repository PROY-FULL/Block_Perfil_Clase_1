using ApiSistemaClinico.DTOs;
using ApiSistemaClinico.Models;

namespace ApiSistemaClinico.Interfaz
{
    public interface ILogin
    {
        Task<string> Login(LoginDTOs usuario);
    }
}
