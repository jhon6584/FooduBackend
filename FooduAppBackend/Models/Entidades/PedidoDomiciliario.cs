using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Entidades
{
    public class PedidoDomiciliario
    {
        [Key]
        public int AsignacionID { get; set; }
        public int PedidoID { get; set; }
        public int DomiciliarioID { get; set; }
        public DateTime FechaAsignacion { get; set; }
        public string Estado { get; set; }

        // Relaciones
        public Pedido Pedido { get; set; }
        public Domiciliario Domiciliario { get; set; }
    }
}
