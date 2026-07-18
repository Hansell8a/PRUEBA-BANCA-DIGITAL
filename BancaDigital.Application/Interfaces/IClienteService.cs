using BancaDigital.Application.DTOs.Requests;

namespace BancaDigital.Application.Interfaces
{
    public interface IClienteService
    {
        Task<Guid> CrearAsync(CrearClienteRequest request);
    }
}
