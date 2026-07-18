using BancaDigital.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BancaDigital.Infrastructure.Configurations
{
    public class TransaccionConfiguration : IEntityTypeConfiguration<Transaccion>
    {
        public void Configure(EntityTypeBuilder<Transaccion> builder)
        {
            builder.ToTable("Transacciones");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Tipo)
                .IsRequired();

            builder.Property(t => t.Monto)
                .HasPrecision(18, 2);

            builder.Property(t => t.FechaHora)
                .IsRequired();

            builder.Property(t => t.SaldoResultante)
                .HasPrecision(18, 2);

            builder.Property(t => t.CuentaBancariaId)
                .IsRequired();
        }
    }
}
