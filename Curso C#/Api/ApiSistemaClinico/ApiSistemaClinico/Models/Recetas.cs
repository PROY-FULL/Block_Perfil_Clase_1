using System.ComponentModel.DataAnnotations;

namespace ApiSistemaClinico.Models
{
    public class Recetas
    {
        [Key]
        public int IdReceta { get; set; }
        public int IdHistorialClinico { get; set; }
        public DateTime FechaEmision { get; set; }
        public string InstruccionesGenerales { get; set; }
    }
}
