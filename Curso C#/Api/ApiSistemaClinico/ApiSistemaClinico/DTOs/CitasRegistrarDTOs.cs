namespace ApiSistemaClinico.DTOs
{
    public class CitasRegistrarDTOs
    {
        public int IdCita { get; set; }
        public int IdPaciente { get; set; }
        public int IdDoctor { get; set; }
        public DateTime FechaHoraCita { get; set; }
        public string Estado { get; set; }
        public string MotivoConsulta { get; set; }

    }
}
