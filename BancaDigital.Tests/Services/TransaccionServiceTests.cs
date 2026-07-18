using BancaDigital.Application.DTOs.Requests;
using BancaDigital.Application.Services;
using BancaDigital.Domain.Entities;
using BancaDigital.Domain.Enums;
using BancaDigital.Domain.Exceptions;
using BancaDigital.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace BancaDigital.Tests.Services
{
    public class TransaccionServiceTests
    {
        private readonly Mock<ICuentaBancariaRepository> _cuentaRepositoryMock;
        private readonly Mock<ITransaccionRepository> _transaccionRepositoryMock;
        private readonly TransaccionService _transaccionService;

        public TransaccionServiceTests()
        {
            _cuentaRepositoryMock = new Mock<ICuentaBancariaRepository>();
            _transaccionRepositoryMock = new Mock<ITransaccionRepository>();

            _transaccionService = new TransaccionService(
                _cuentaRepositoryMock.Object,
                _transaccionRepositoryMock.Object);
        }

        [Fact]
        public async Task DepositarAsync_ConDatosValidos_DebeActualizarSaldoYRegistrarTransaccion()
        {
            
            var cuenta = new CuentaBancaria
            {
                Id = Guid.NewGuid(),
                NumeroCuenta = "ACC-20260717-0001",
                Saldo = 1000
            };

            var request = new DepositoRequest
            {
                NumeroCuenta = cuenta.NumeroCuenta,
                Monto = 500
            };

            Transaccion? transaccionGuardada = null;

            _cuentaRepositoryMock
                .Setup(r => r.ObtenerPorNumeroAsync(cuenta.NumeroCuenta))
                .ReturnsAsync(cuenta);

            _transaccionRepositoryMock
                .Setup(r => r.AgregarAsync(It.IsAny<Transaccion>()))
                .Callback<Transaccion>(t => transaccionGuardada = t)
                .Returns(Task.CompletedTask);

            _transaccionRepositoryMock
                .Setup(r => r.GuardarCambiosAsync())
                .Returns(Task.CompletedTask);

            
            await _transaccionService.DepositarAsync(request);

            
            cuenta.Saldo.Should().Be(1500);

            transaccionGuardada.Should().NotBeNull();
            transaccionGuardada!.Tipo.Should().Be(TipoTransaccion.Deposito);
            transaccionGuardada.Monto.Should().Be(500);
            transaccionGuardada.SaldoResultante.Should().Be(1500);

            _transaccionRepositoryMock.Verify(
                r => r.AgregarAsync(It.IsAny<Transaccion>()),
                Times.Once);

            _transaccionRepositoryMock.Verify(
                r => r.GuardarCambiosAsync(),
                Times.Once);
        }

        [Fact]
        public async Task RetirarAsync_ConSaldoSuficiente_DebeActualizarSaldoYRegistrarTransaccion()
        {
            
            var cuenta = new CuentaBancaria
            {
                Id = Guid.NewGuid(),
                NumeroCuenta = "ACC-20260717-0001",
                Saldo = 1000
            };

            var request = new RetiroRequest
            {
                NumeroCuenta = cuenta.NumeroCuenta,
                Monto = 400
            };

            Transaccion? transaccionGuardada = null;

            _cuentaRepositoryMock
                .Setup(r => r.ObtenerPorNumeroAsync(cuenta.NumeroCuenta))
                .ReturnsAsync(cuenta);

            _transaccionRepositoryMock
                .Setup(r => r.AgregarAsync(It.IsAny<Transaccion>()))
                .Callback<Transaccion>(t => transaccionGuardada = t)
                .Returns(Task.CompletedTask);

            _transaccionRepositoryMock
                .Setup(r => r.GuardarCambiosAsync())
                .Returns(Task.CompletedTask);

            
            await _transaccionService.RetirarAsync(request);

            
            cuenta.Saldo.Should().Be(600);

            transaccionGuardada.Should().NotBeNull();
            transaccionGuardada!.Tipo.Should().Be(TipoTransaccion.Retiro);
            transaccionGuardada.Monto.Should().Be(400);
            transaccionGuardada.SaldoResultante.Should().Be(600);

            _transaccionRepositoryMock.Verify(
                r => r.AgregarAsync(It.IsAny<Transaccion>()),
                Times.Once);

            _transaccionRepositoryMock.Verify(
                r => r.GuardarCambiosAsync(),
                Times.Once);
        }

        [Fact]
        public async Task RetirarAsync_SinSaldoSuficiente_DebeLanzarBusinessException()
        {
            
            var cuenta = new CuentaBancaria
            {
                Id = Guid.NewGuid(),
                NumeroCuenta = "ACC-20260717-0001",
                Saldo = 200
            };

            var request = new RetiroRequest
            {
                NumeroCuenta = cuenta.NumeroCuenta,
                Monto = 500
            };

            _cuentaRepositoryMock
                .Setup(r => r.ObtenerPorNumeroAsync(cuenta.NumeroCuenta))
                .ReturnsAsync(cuenta);

            
            Func<Task> accion = async () =>
                await _transaccionService.RetirarAsync(request);

            
            await accion.Should()
                .ThrowAsync<BusinessException>()
                .WithMessage("La cuenta no tiene saldo suficiente.");

            cuenta.Saldo.Should().Be(200);

            _transaccionRepositoryMock.Verify(
                r => r.AgregarAsync(It.IsAny<Transaccion>()),
                Times.Never);

            _transaccionRepositoryMock.Verify(
                r => r.GuardarCambiosAsync(),
                Times.Never);
        }
    }
}
