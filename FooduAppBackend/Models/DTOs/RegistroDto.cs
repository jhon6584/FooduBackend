using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.DTOs
{
    public class RegistroDto
    {
        public string NombreNegocio { get; set; }
        [Required(ErrorMessage = "Usuario es Requerido")]
        public string Usuario { get; set; }
        public string Email { get; set; }
        [Required(ErrorMessage = "Telefono es Requerido")]
        public string Telefono { get; set; }
        [Required(ErrorMessage = "Contraseña es Requerido")]
        [StringLength(8, MinimumLength = 3, ErrorMessage = "La contraseña debe tener entre 3 y 8 caracteres")]
        public string Contrasena { get; set; }
    }
}
