using ApiSistemaClinico.DTOs;

namespace ApiSistemaClinico.Interfaz
{
    public interface ICitas
    {
        Task<List<CitasDTOs>> getCitas();
        Task<List<CitasPendientesDTOs>> getTotalCitas();

        Task<int> insertarCitas(CitasRegistrarDTOs cita);

        Task<List<CitasDTOs>> getCitasMedicas();


    }
}
