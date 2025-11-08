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
    public class ClienteConfiguracion : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.Property(c => c.ClienteID)
                   .IsRequired();
            builder.Property(c => c.Nombre)
                   .IsRequired()
                   .HasMaxLength(100);
            builder.Property(c => c.Celular)
                   .IsRequired()
                   .HasMaxLength(10);
            builder.Property(c => c.Direccion)
                   .IsRequired()
                   .HasMaxLength(200);
            builder.Property(c => c.FechaRegistro)
                   .HasDefaultValueSql("GETDATE()");
        }
    }
}
