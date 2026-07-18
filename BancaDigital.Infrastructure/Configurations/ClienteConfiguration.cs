using BancaDigital.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BancaDigital.Infrastructure.Configurations
{
    public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.ToTable("Clientes");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.NombreCompleto)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(c => c.FechaNacimiento)
                .IsRequired();

            builder.Property(c => c.Genero)
                .IsRequired();

            builder.Property(c => c.IngresosMensuales)
                .HasPrecision(18, 2);

            builder.HasMany(c => c.CuentasBancarias)
                .WithOne(c => c.Cliente)
                .HasForeignKey(c => c.ClienteId);
        }

    }
}
