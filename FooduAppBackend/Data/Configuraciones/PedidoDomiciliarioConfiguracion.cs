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
    public class PedidoDomiciliarioConfiguracion : IEntityTypeConfiguration<PedidoDomiciliario>
    {
        public void Configure(EntityTypeBuilder<PedidoDomiciliario> builder)
        {
            builder.Property(pd => pd.AsignacionID)
                   .IsRequired();
            builder.Property(pd => pd.PedidoID)
                   .IsRequired();
            builder.Property(pd => pd.DomiciliarioID)
                   .IsRequired();
            builder.Property(pd => pd.FechaAsignacion)
                   .IsRequired();
            builder.Property(pd => pd.Estado)
                     .HasMaxLength(50)
                     .IsRequired();
        }
    }
}
