using BancaDigital.Application.DTOs.Requests;
using BancaDigital.Application.DTOs.Responses;
using BancaDigital.Application.Interfaces;
using BancaDigital.Domain.Entities;
using BancaDigital.Domain.Enums;
using BancaDigital.Domain.Exceptions;
using BancaDigital.Domain.Interfaces;

namespace BancaDigital.Application.Services
{
    public class TransaccionService : ITransaccionService
    {
        private readonly ICuentaBancariaRepository _cuentaRepository;
        private readonly ITransaccionRepository _transaccionRepository;

        public TransaccionService(
            ICuentaBancariaRepository cuentaRepository,
            ITransaccionRepository transaccionRepository)
        {
            _cuentaRepository = cuentaRepository;
            _transaccionRepository = transaccionRepository;
        }

        public async Task DepositarAsync(DepositoRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.NumeroCuenta))
            {
                throw new BusinessException(
                    "El número de cuenta es obligatorio.");
            }

            if (request.Monto <= 0)
            {
                throw new BusinessException(
                    "El monto del depósito debe ser mayor que cero.");
            }

            var cuenta = await _cuentaRepository
                .ObtenerPorNumeroAsync(request.NumeroCuenta.Trim());

            if (cuenta is null)
            {
                throw new NotFoundException(
                    "La cuenta bancaria no existe.");
            }

            cuenta.Saldo += request.Monto;

            var transaccion = new Transaccion
            {
                Id = Guid.NewGuid(),
                Tipo = TipoTransaccion.Deposito,
                Monto = request.Monto,
                FechaHora = DateTime.UtcNow,
                SaldoResultante = cuenta.Saldo,
                CuentaBancariaId = cuenta.Id
            };

            await _transaccionRepository.AgregarAsync(transaccion);
            await _transaccionRepository.GuardarCambiosAsync();
        }

        public async Task RetirarAsync(RetiroRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.NumeroCuenta))
            {
                throw new BusinessException(
                    "El número de cuenta es obligatorio.");
            }

            if (request.Monto <= 0)
            {
                throw new BusinessException(
                    "El monto del retiro debe ser mayor que cero.");
            }

            var cuenta = await _cuentaRepository
                .ObtenerPorNumeroAsync(request.NumeroCuenta.Trim());

            if (cuenta is null)
            {
                throw new NotFoundException(
                    "La cuenta bancaria no existe.");
            }

            if (cuenta.Saldo < request.Monto)
            {
                throw new BusinessException(
                    "La cuenta no tiene saldo suficiente.");
            }

            cuenta.Saldo -= request.Monto;

            var transaccion = new Transaccion
            {
                Id = Guid.NewGuid(),
                Tipo = TipoTransaccion.Retiro,
                Monto = request.Monto,
                FechaHora = DateTime.UtcNow,
                SaldoResultante = cuenta.Saldo,
                CuentaBancariaId = cuenta.Id
            };

            await _transaccionRepository.AgregarAsync(transaccion);
            await _transaccionRepository.GuardarCambiosAsync();
        }

        public async Task<IReadOnlyCollection<TransaccionResponse>>
            ObtenerHistorialAsync(string numeroCuenta)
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

            var transacciones = await _transaccionRepository
                .ObtenerPorCuentaAsync(cuenta.Id);

            return transacciones
                .Select(t => new TransaccionResponse
                {
                    Tipo = t.Tipo.ToString(),
                    Monto = t.Monto,
                    FechaHora = t.FechaHora,
                    SaldoResultante = t.SaldoResultante
                })
                .ToList();
        }
    }
}
