using BancaDigital.Domain.Enums;

namespace BancaDigital.Domain.Entities
{
    public class Transaccion
    {
        public Guid Id { get; set; }

        public TipoTransaccion Tipo { get; set; }

        public decimal Monto { get; set; }

        public DateTime FechaHora { get; set; }

        public decimal SaldoResultante { get; set; }

        public Guid CuentaBancariaId { get; set; }

        public CuentaBancaria CuentaBancaria { get; set; } = null!;
    }
}
