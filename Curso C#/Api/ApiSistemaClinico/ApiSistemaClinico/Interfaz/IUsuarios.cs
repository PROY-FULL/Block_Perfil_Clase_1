using ApiSistemaClinico.DTOs;
using ApiSistemaClinico.Models;

namespace ApiSistemaClinico.Interfaz
{
    public interface IUsuarios
    {
        Task<List<Usuarios>> getUsuarios();
        Task<int> InsertUsuario(UsuarioDTOs usuario);
    }
}
