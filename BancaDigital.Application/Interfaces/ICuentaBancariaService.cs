using BancaDigital.Application.DTOs.Requests;
using BancaDigital.Application.DTOs.Responses;

namespace BancaDigital.Application.Interfaces
{
    public interface ICuentaBancariaService
    {
        Task<string> CrearAsync(CrearCuentaRequest request);

        Task<CuentaResponse> ObtenerAsync(string numeroCuenta);
    }
}
