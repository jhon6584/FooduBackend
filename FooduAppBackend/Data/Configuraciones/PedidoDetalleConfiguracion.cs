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
    public class PedidoDetalleConfiguracion : IEntityTypeConfiguration<PedidoDetalle>
    {
        public void Configure(EntityTypeBuilder<PedidoDetalle> builder)
        {
            builder.Property(pd => pd.PedidoDetalleID)
                   .IsRequired();
            builder.Property(pd => pd.PedidoID)
                   .IsRequired();
            builder.Property(pd => pd.ProductoID)
                   .IsRequired();
            builder.Property(pd => pd.Cantidad)
                   .IsRequired();
            builder.Property(pd => pd.PrecioUnitario)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();
            builder.Property(pd => pd.Subtotal)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();
        }
    }
}
