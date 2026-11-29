using ApiSistemaClinico.DTOs;

namespace ApiSistemaClinico.Interfaz
{
    public interface IConsulta
    {
        Task<int> insertConsultas(ConsultaDTOs consulta);
    }
}
