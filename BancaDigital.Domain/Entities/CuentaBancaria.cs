
using System.Transactions;

namespace BancaDigital.Domain.Entities
{
    public class CuentaBancaria
    {
        public Guid Id { get; set; }

        //Número único de la cuenta.
        //Formato: ACC-YYYYMMDD-XXXX
        public string NumeroCuenta { get; set; } = string.Empty;

        public decimal Saldo { get; set; }

        public DateTime FechaCreacion { get; set; }

        public Guid ClienteId { get; set; }

        public Cliente Cliente { get; set; } = null!;

        public ICollection<Transaccion> Transacciones { get; set; }
            = new List<Transaccion>();
    }
}
