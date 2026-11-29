using System.ComponentModel.DataAnnotations;

namespace ApiSistemaClinico.Models
{
    public class DetalleRecetas
    {

        [Key]
        public int IdDetalleReceta { get; set; }
        public int IdReceta { get; set; }
        public string NombreMedicamento { get; set; }
        public string Dosis { get; set; }
        public string Frecuencia { get; set; }
        public string IndicacionesEspeciales { get; set; }
    }
}
