using BancaDigital.Application.DTOs.Requests;
using BancaDigital.Application.DTOs.Responses;

namespace BancaDigital.Application.Interfaces
{
    public interface ITransaccionService
    {
        Task DepositarAsync(DepositoRequest request);

        Task RetirarAsync(RetiroRequest request);

        Task<IReadOnlyCollection<TransaccionResponse>> ObtenerHistorialAsync(
            string numeroCuenta);
    }
}
