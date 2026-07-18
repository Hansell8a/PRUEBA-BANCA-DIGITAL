using BancaDigital.Domain.Entities;

namespace BancaDigital.Domain.Interfaces
{
    public interface ITransaccionRepository
    {
        Task AgregarAsync(Transaccion transaccion);

        Task<IReadOnlyCollection<Transaccion>> ObtenerPorCuentaAsync(
            Guid cuentaBancariaId);

        Task GuardarCambiosAsync();
    }
}
