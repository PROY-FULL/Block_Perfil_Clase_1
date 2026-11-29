namespace ApiSistemaClinico.DTOs
{
    public class ConsultaDTOs
    {
        public int IdCita { get; set; }
        public int IdPaciente { get; set; }
        public int IdDoctor { get; set; }
        public string Sintomas { get; set; }
        public string MotivoConsulta { get; set; }
        public string Diagnostico { get; set; }
        public string Observaciones { get; set; }
        public string InstruccionesGenerales { get; set; }

        public List<DetalleRecetaDTOs> Detalles { get; set; }

    }
}
