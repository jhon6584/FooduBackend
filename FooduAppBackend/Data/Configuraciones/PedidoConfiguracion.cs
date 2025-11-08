using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data.Configuraciones
{
    public class PedidoConfiguracion : IEntityTypeConfiguration<Pedido>
    {
        public void Configure(EntityTypeBuilder<Pedido> builder)
        {
            builder.Property(p => p.PedidoID)
                   .IsRequired();
            builder.Property(p => p.ClienteID)
                   .IsRequired();
            builder.Property(p => p.TipoPedido)
                     .HasMaxLength(50)
                     .IsRequired();
            builder.Property(p => p.DireccionEntrega)
                     .HasMaxLength(200)
                     .IsRequired();
            builder.Property(p => p.CostoDomicilio)
                     .HasColumnType("decimal(18,2)")
                     .IsRequired();
            builder.Property(p => p.Observaciones)
                        .HasMaxLength(500);
            builder.Property(p => p.TiempoProgramado)
                        .HasMaxLength(50);
            builder.Property(p => p.Estado)
                  .HasMaxLength(50)
                  .IsRequired();
            builder.Property(p => p.MedioPago)
                        .HasMaxLength(50)
                        .IsRequired();
            builder.Property(p => p.Total)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();
            builder.Property(p => p.FechaPedido)
                   .HasDefaultValueSql("GETDATE()");
           
        }
    }
}
