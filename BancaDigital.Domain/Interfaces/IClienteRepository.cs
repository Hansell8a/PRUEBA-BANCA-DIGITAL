using BancaDigital.Domain.Entities;

namespace BancaDigital.Domain.Interfaces
{
    public interface IClienteRepository
    {
        Task<Cliente?> ObtenerPorIdAsync(Guid id);

        Task<IReadOnlyCollection<Cliente>> ObtenerTodosAsync();

        Task<bool> ExisteAsync(Guid id);

        Task AgregarAsync(Cliente cliente);

        Task GuardarCambiosAsync();
    }
}
