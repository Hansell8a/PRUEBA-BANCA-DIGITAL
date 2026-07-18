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
    public class ClienteServiceTests
    {
        private readonly Mock<IClienteRepository> _clienteRepositoryMock;
        private readonly ClienteService _clienteService;

        public ClienteServiceTests()
        {
            _clienteRepositoryMock = new Mock<IClienteRepository>();

            _clienteService = new ClienteService(
                _clienteRepositoryMock.Object);
        }

        [Fact]
        public async Task CrearAsync_ConDatosValidos_DebeCrearCliente()
        {
           
            var request = new CrearClienteRequest
            {
                NombreCompleto = "Juan Pérez",
                FechaNacimiento = new DateTime(1990, 5, 15),
                Genero = (int)Genero.Masculino,
                IngresosMensuales = 2500
            };

            Cliente? clienteGuardado = null;

            _clienteRepositoryMock
                .Setup(r => r.AgregarAsync(It.IsAny<Cliente>()))
                .Callback<Cliente>(cliente => clienteGuardado = cliente)
                .Returns(Task.CompletedTask);

            _clienteRepositoryMock
                .Setup(r => r.GuardarCambiosAsync())
                .Returns(Task.CompletedTask);

            
            var clienteId = await _clienteService.CrearAsync(request);

            
            clienteId.Should().NotBe(Guid.Empty);

            clienteGuardado.Should().NotBeNull();
            clienteGuardado!.Id.Should().Be(clienteId);
            clienteGuardado.NombreCompleto.Should().Be("Juan Pérez");
            clienteGuardado.FechaNacimiento.Should().Be(request.FechaNacimiento);
            clienteGuardado.Genero.Should().Be(Genero.Masculino);
            clienteGuardado.IngresosMensuales.Should().Be(2500);

            _clienteRepositoryMock.Verify(
                r => r.AgregarAsync(It.IsAny<Cliente>()),
                Times.Once);

            _clienteRepositoryMock.Verify(
                r => r.GuardarCambiosAsync(),
                Times.Once);
        }

        [Fact]
        public async Task CrearAsync_ConNombreVacio_DebeLanzarBusinessException()
        {
            
            var request = new CrearClienteRequest
            {
                NombreCompleto = "   ",
                FechaNacimiento = new DateTime(1990, 5, 15),
                Genero = (int)Genero.Masculino,
                IngresosMensuales = 2500
            };

            
            Func<Task> accion = async () =>
                await _clienteService.CrearAsync(request);

            
            await accion.Should()
                .ThrowAsync<BusinessException>()
                .WithMessage("El nombre completo es obligatorio.");

            _clienteRepositoryMock.Verify(
                r => r.AgregarAsync(It.IsAny<Cliente>()),
                Times.Never);

            _clienteRepositoryMock.Verify(
                r => r.GuardarCambiosAsync(),
                Times.Never);
        }
    }
}
