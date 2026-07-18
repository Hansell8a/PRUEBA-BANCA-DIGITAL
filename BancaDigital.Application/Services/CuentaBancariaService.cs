using BancaDigital.Application.DTOs.Requests;
using BancaDigital.Application.DTOs.Responses;
using BancaDigital.Application.Interfaces;
using BancaDigital.Domain.Entities;
using BancaDigital.Domain.Exceptions;
using BancaDigital.Domain.Interfaces;

namespace BancaDigital.Application.Services
{
    public class CuentaBancariaService : ICuentaBancariaService
    {
        private readonly ICuentaBancariaRepository _cuentaRepository;
        private readonly IClienteRepository _clienteRepository;

        public CuentaBancariaService(
            ICuentaBancariaRepository cuentaRepository,
            IClienteRepository clienteRepository)
        {
            _cuentaRepository = cuentaRepository;
            _clienteRepository = clienteRepository;
        }

        public async Task<string> CrearAsync(CrearCuentaRequest request)
        {
            if (request.ClienteId == Guid.Empty)
            {
                throw new BusinessException(
                    "El identificador del cliente es obligatorio.");
            }

            if (request.SaldoInicial < 0)
            {
                throw new BusinessException(
                    "El saldo inicial no puede ser negativo.");
            }

            var clienteExiste = await _clienteRepository
                .ExisteAsync(request.ClienteId);

            if (!clienteExiste)
            {
                throw new NotFoundException(
                    "El cliente indicado no existe.");
            }

            var numeroCuenta = await GenerarNumeroCuentaAsync();

            var cuenta = new CuentaBancaria
            {
                Id = Guid.NewGuid(),
                NumeroCuenta = numeroCuenta,
                Saldo = request.SaldoInicial,
                FechaCreacion = DateTime.UtcNow,
                ClienteId = request.ClienteId
            };

            await _cuentaRepository.AgregarAsync(cuenta);
            await _cuentaRepository.GuardarCambiosAsync();

            return cuenta.NumeroCuenta;
        }

        public async Task<CuentaResponse> ObtenerAsync(string numeroCuenta)
        {
            if (string.IsNullOrWhiteSpace(numeroCuenta))
            {
                throw new BusinessException(
                    "El número de cuenta es obligatorio.");
            }

            var cuenta = await _cuentaRepository
                .ObtenerPorNumeroAsync(numeroCuenta.Trim());

            if (cuenta is null)
            {
                throw new NotFoundException(
                    "La cuenta bancaria no existe.");
            }

            return new CuentaResponse
            {
                NumeroCuenta = cuenta.NumeroCuenta,
                Saldo = cuenta.Saldo,
                FechaCreacion = cuenta.FechaCreacion,
                NombreCliente = cuenta.Cliente.NombreCompleto
            };
        }

        private async Task<string> GenerarNumeroCuentaAsync()
        {
            string numeroCuenta;
            bool existe;

            do
            {
                var fecha = DateTime.UtcNow.ToString("yyyyMMdd");
                var numeroAleatorio = Random.Shared.Next(0, 10000);

                numeroCuenta = $"ACC-{fecha}-{numeroAleatorio:D4}";

                existe = await _cuentaRepository
                    .ExisteNumeroCuentaAsync(numeroCuenta);

            } while (existe);

            return numeroCuenta;
        }
    }
}
