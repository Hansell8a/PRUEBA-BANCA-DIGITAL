
namespace BancaDigital.Application.DTOs.Requests
{
    public class CrearCuentaRequest
    {
        public Guid ClienteId { get; set; }

        public decimal SaldoInicial { get; set; }
    }
}
