using BancaDigital.Domain.Enums;

namespace BancaDigital.Domain.Entities
{
    public class Cliente
    {
        public Guid Id { get; set; }

        public string NombreCompleto { get; set; } = string.Empty;

        public DateTime FechaNacimiento { get; set; }

        public Genero Genero { get; set; }

        public decimal IngresosMensuales { get; set; }

        public ICollection<CuentaBancaria> CuentasBancarias { get; set; }
            = new List<CuentaBancaria>();
    }
}
