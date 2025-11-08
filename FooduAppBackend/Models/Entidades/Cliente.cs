using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Entidades
{
    public class Cliente
    {
        public int ClienteID { get; set; }
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "El número de celular es obligatorio.")]
        [RegularExpression("^[0-9]*$", ErrorMessage = "El número de celular solo puede contener dígitos.")]
        [StringLength(10, ErrorMessage = "El número de celular no puede tener más de 10 caracteres.")]
        public string Celular { get; set; }
        [Required(ErrorMessage = "La Direccion es Requerida.")]
        public string Direccion { get; set; }
        public DateTime FechaRegistro { get; set; }
    }
}
