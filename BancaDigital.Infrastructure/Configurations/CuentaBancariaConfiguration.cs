using BancaDigital.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BancaDigital.Infrastructure.Configurations
{
    public class CuentaBancariaConfiguration : IEntityTypeConfiguration<CuentaBancaria>
    {
        public void Configure(EntityTypeBuilder<CuentaBancaria> builder)
        {
            builder.ToTable("CuentasBancarias");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.NumeroCuenta)
                .IsRequired()
                .HasMaxLength(25);

            builder.HasIndex(c => c.NumeroCuenta)
                .IsUnique();

            builder.Property(c => c.Saldo)
                .HasPrecision(18, 2);

            builder.Property(c => c.FechaCreacion)
                .IsRequired();

            builder.Property(c => c.ClienteId)
                .IsRequired();

            builder.HasMany(c => c.Transacciones)
                .WithOne(t => t.CuentaBancaria)
                .HasForeignKey(t => t.CuentaBancariaId);
        }
    }
}
