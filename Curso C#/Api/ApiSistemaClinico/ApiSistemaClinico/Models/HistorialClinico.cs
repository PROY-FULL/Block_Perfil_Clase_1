using System.ComponentModel.DataAnnotations;

namespace ApiSistemaClinico.Models
{
    public class HistorialClinico
    {
        [Key]
        public int IdHistorialClinico { get; set; }
        public int IdCita { get; set; }
        public DateTime FechaConsulta { get; set; }
        public string MotivoConsulta { get; set; }
        public string Sintomas { get; set; }
        public string Diagnostico { get; set; }
        public string Observaciones { get; set; }
    }
}
