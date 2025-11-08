using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models.Entidades
{
    public class Pedido
    {
        public int PedidoID { get; set; }
        public int ClienteID { get; set; }
        public string TipoPedido { get; set; }
        public string DireccionEntrega { get; set; }
        public decimal CostoDomicilio { get; set; }
        public string Observaciones { get; set; }
        public string TiempoProgramado { get; set; }
        public string Estado { get; set; }
        public string MedioPago { get; set; }
        public decimal Total { get; set; }
        public DateTime FechaPedido { get; set; }

        // Relaciones (opcional si usas EF Core)
        public Cliente Cliente { get; set; }
        public List<PedidoDetalle> Detalles { get; set; }
    }
}
