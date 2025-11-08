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
    public class DomiciliarioConfiguracion : IEntityTypeConfiguration<Domiciliario>
    {
        public void Configure(EntityTypeBuilder<Domiciliario> builder) 
        {
            builder.Property(d => d.DomiciliarioID)
                   .IsRequired();
            builder.Property(d => d.Nombre)
                   .IsRequired()
                   .HasMaxLength(100);
            builder.Property(d => d.Celular)
                   .IsRequired()
                   .HasMaxLength(10);
            builder.Property(d => d.Tipo)
                     .HasMaxLength(20);
            builder.Property(d => d.Activo)
                   .HasDefaultValue(true);

        }
    }
}
