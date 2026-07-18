using BancaDigital.Application.DTOs.Requests;
using BancaDigital.Application.Services;
using BancaDigital.Domain.Entities;
using BancaDigital.Domain.Exceptions;
using BancaDigital.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace BancaDigital.Tests.Services
{
    public class CuentaBancariaServiceTests
    {
        private readonly Mock<ICuentaBancariaRepository> _cuentaRepositoryMock;
        private readonly Mock<IClienteRepository> _clienteRepositoryMock;
        private readonly CuentaBancariaService _cuentaService;

        public CuentaBancariaServiceTests()
        {
            _cuentaRepositoryMock =
                new Mock<ICuentaBancariaRepository>();

            _clienteRepositoryMock =
                new Mock<IClienteRepository>();

            _cuentaService = new CuentaBancariaService(
                _cuentaRepositoryMock.Object,
                _clienteRepositoryMock.Object);
        }

        [Fact]
        public async Task CrearAsync_ConDatosValidos_DebeCrearCuenta()
        {
            
            var clienteId = Guid.NewGuid();

            var request = new CrearCuentaRequest
            {
                ClienteId = clienteId,
                SaldoInicial = 1000
            };

            CuentaBancaria? cuentaGuardada = null;

            _clienteRepositoryMock
                .Setup(r => r.ExisteAsync(clienteId))
                .ReturnsAsync(true);

            _cuentaRepositoryMock
                .Setup(r => r.ExisteNumeroCuentaAsync(
                    It.IsAny<string>()))
                .ReturnsAsync(false);

            _cuentaRepositoryMock
                .Setup(r => r.AgregarAsync(
                    It.IsAny<CuentaBancaria>()))
                .Callback<CuentaBancaria>(
                    cuenta => cuentaGuardada = cuenta)
                .Returns(Task.CompletedTask);

            _cuentaRepositoryMock
                .Setup(r => r.GuardarCambiosAsync())
                .Returns(Task.CompletedTask);

            
            var numeroCuenta =
                await _cuentaService.CrearAsync(request);

            
            numeroCuenta.Should().NotBeNullOrWhiteSpace();
            numeroCuenta.Should().StartWith("ACC-");

            cuentaGuardada.Should().NotBeNull();
            cuentaGuardada!.NumeroCuenta.Should().Be(numeroCuenta);
            cuentaGuardada.ClienteId.Should().Be(clienteId);
            cuentaGuardada.Saldo.Should().Be(1000);
            cuentaGuardada.Id.Should().NotBe(Guid.Empty);

            _cuentaRepositoryMock.Verify(
                r => r.AgregarAsync(
                    It.IsAny<CuentaBancaria>()),
                Times.Once);

            _cuentaRepositoryMock.Verify(
                r => r.GuardarCambiosAsync(),
                Times.Once);
        }

        [Fact]
        public async Task CrearAsync_ClienteNoExiste_DebeLanzarNotFoundException()
        {
            
            var clienteId = Guid.NewGuid();

            var request = new CrearCuentaRequest
            {
                ClienteId = clienteId,
                SaldoInicial = 1000
            };

            _clienteRepositoryMock
                .Setup(r => r.ExisteAsync(clienteId))
                .ReturnsAsync(false);

            
            Func<Task> accion = async () =>
                await _cuentaService.CrearAsync(request);

            
            await accion.Should()
                .ThrowAsync<NotFoundException>()
                .WithMessage("El cliente indicado no existe.");

            _cuentaRepositoryMock.Verify(
                r => r.AgregarAsync(
                    It.IsAny<CuentaBancaria>()),
                Times.Never);

            _cuentaRepositoryMock.Verify(
                r => r.GuardarCambiosAsync(),
                Times.Never);
        }

        [Fact]
        public async Task CrearAsync_DebeGenerarNumeroCuentaConFormatoYUnicidadCorrectos()
        {
            var clienteId = Guid.NewGuid();

            var request = new CrearCuentaRequest
            {
                ClienteId = clienteId,
                SaldoInicial = 1000
            };

            var numerosGenerados = new HashSet<string>();

            _clienteRepositoryMock
                .Setup(r => r.ExisteAsync(clienteId))
                .ReturnsAsync(true);

            _cuentaRepositoryMock
                .Setup(r => r.ExisteNumeroCuentaAsync(It.IsAny<string>()))
                .ReturnsAsync((string numeroCuenta) =>
                    numerosGenerados.Contains(numeroCuenta));

            _cuentaRepositoryMock
                .Setup(r => r.AgregarAsync(It.IsAny<CuentaBancaria>()))
                .Callback<CuentaBancaria>(cuenta =>
                    numerosGenerados.Add(cuenta.NumeroCuenta))
                .Returns(Task.CompletedTask);

            _cuentaRepositoryMock
                .Setup(r => r.GuardarCambiosAsync())
                .Returns(Task.CompletedTask);

            var numeroCuenta1 = await _cuentaService.CrearAsync(request);
            var numeroCuenta2 = await _cuentaService.CrearAsync(request);

            var fechaHoy = DateTime.UtcNow.ToString("yyyyMMdd");

            numeroCuenta1.Should().HaveLength(17);
            numeroCuenta1.Should().StartWith("ACC-");
            numeroCuenta1.Should().Contain($"ACC-{fechaHoy}-");

            numeroCuenta2.Should().HaveLength(17);
            numeroCuenta2.Should().StartWith("ACC-");
            numeroCuenta2.Should().Contain($"ACC-{fechaHoy}-");

            numeroCuenta1.Should().NotBe(numeroCuenta2);
        }


    }
}
