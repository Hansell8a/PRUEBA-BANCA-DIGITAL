
namespace BancaDigital.Application.DTOs.Requests
{
    public class DepositoRequest
    {
        public string NumeroCuenta { get; set; } = string.Empty;

        public decimal Monto { get; set; }
    }
}
