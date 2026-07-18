using BancaDigital.Application.DTOs.Requests;
using BancaDigital.Application.Interfaces;
using BancaDigital.Domain.Entities;
using BancaDigital.Domain.Enums;
using BancaDigital.Domain.Exceptions;
using BancaDigital.Domain.Interfaces;

namespace BancaDigital.Application.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _clienteRepository;

        public ClienteService(IClienteRepository clienteRepository)
        {
            _clienteRepository = clienteRepository;
        }

        public async Task<Guid> CrearAsync(CrearClienteRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.NombreCompleto))
            {
                throw new BusinessException("El nombre completo es obligatorio.");
            }

            if (request.FechaNacimiento >= DateTime.Today)
            {
                throw new BusinessException(
                    "La fecha de nacimiento debe ser anterior a la fecha actual.");
            }

            if (!Enum.IsDefined(typeof(Genero), request.Genero))
            {
                throw new BusinessException("El género indicado no es válido.");
            }

            if (request.IngresosMensuales < 0)
            {
                throw new BusinessException(
                    "Los ingresos mensuales no pueden ser negativos.");
            }

            var cliente = new Cliente
            {
                Id = Guid.NewGuid(),
                NombreCompleto = request.NombreCompleto.Trim(),
                FechaNacimiento = request.FechaNacimiento,
                Genero = (Genero)request.Genero,
                IngresosMensuales = request.IngresosMensuales
            };

            await _clienteRepository.AgregarAsync(cliente);
            await _clienteRepository.GuardarCambiosAsync();

            return cliente.Id;
        }
    }
}
