using System.ComponentModel.DataAnnotations;

namespace ApiSistemaClinico.Models
{
    public class Usuarios
    {
        [Key]
        public int IdUsuario { get; set; }
        public string Usuario { get; set; }
        public string NombreUsuario { get; set; }

        public string Correo { get; set; }

        public string Password { get; set; }

        public bool Activo { get; set; }

    }
}
