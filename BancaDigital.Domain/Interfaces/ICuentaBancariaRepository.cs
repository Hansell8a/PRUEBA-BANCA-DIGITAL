using BancaDigital.Domain.Entities;

namespace BancaDigital.Domain.Interfaces
{
    public interface ICuentaBancariaRepository
    {
        Task<CuentaBancaria?> ObtenerPorIdAsync(Guid id);

        Task<CuentaBancaria?> ObtenerPorNumeroAsync(string numeroCuenta);

        Task AgregarAsync(CuentaBancaria cuentaBancaria);

        Task<bool> ExisteNumeroCuentaAsync(string numeroCuenta);

        Task GuardarCambiosAsync();
    }
}
