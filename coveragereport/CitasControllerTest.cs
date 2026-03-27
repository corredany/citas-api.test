namespace CitasApi.Tests;

using CitasApi.Application.Controllers;
using CitasApi.Application.Logic;
using CitasApi.Domain.DTOs;
using CitasApi.Domain.Entities;
using CitasApi.Domain.Exceptions;
using CitasApi.Domain.Interfaces.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

public class CitasControllerTests
{
    private readonly Mock<ICitaRepository> _citaRepositoryMock;
    private readonly Mock<IClienteRepository> _clienteRepositoryMock;
    private readonly CitasController _controller;

    public CitasControllerTests()
    {
        _citaRepositoryMock = new Mock<ICitaRepository>();
        _clienteRepositoryMock = new Mock<IClienteRepository>();

        var crearCitaUseCase = new CrearCitaUseCase(_citaRepositoryMock.Object, _clienteRepositoryMock.Object);
        var obtenerCitasUseCase = new ObtenerCitasUseCase(_citaRepositoryMock.Object);
        var obtenerCitaPorIdUseCase = new ObtenerCitaPorIdUseCase(_citaRepositoryMock.Object);
        var actualizarCitaUseCase = new ActualizarCitaUseCase(_citaRepositoryMock.Object);
        var eliminarCitaUseCase = new EliminarCitaUseCase(_citaRepositoryMock.Object);

        _controller = new CitasController(
            crearCitaUseCase,
            obtenerCitasUseCase,
            obtenerCitaPorIdUseCase,
            actualizarCitaUseCase,
            eliminarCitaUseCase
        );
    }

    private Cita CrearCitaMock(int id = 1, string estado = "pendiente") => new Cita
    {
        Id = id,
        ClienteId = 1,
        Cliente = new Cliente { Id = 1, Nombre = "Juan", Email = "juan@test.com", Telefono = "618" },
        Fecha = new DateTime(2026, 3, 30),
        Hora = TimeSpan.FromHours(9),
        Estado = estado,
        CreadoEn = DateTime.UtcNow,
        ActualizadoEn = DateTime.UtcNow,
    };

    private Cliente CrearClienteMock() => new Cliente
    {
        Id = 1,
        Nombre = "Juan",
        Email = "juan@test.com",
        Telefono = "618",
        CreadoEn = DateTime.UtcNow,
    };

    [Fact]
    public async Task ObtenerTodas_DebeRetornarOk_CuandoExistenCitas()
    {
        // Arrange
        var citas = new List<Cita> { CrearCitaMock() };
        _citaRepositoryMock.Setup(r => r.ObtenerTodas()).ReturnsAsync(citas);

        // Act
        var resultado = await _controller.ObtenerTodas();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(resultado);
        Assert.NotNull(okResult.Value);
    }

    [Fact]
    public async Task ObtenerPorId_DebeRetornarOk_CuandoCitaExiste()
    {
        // Arrange
        var cita = CrearCitaMock();
        _citaRepositoryMock.Setup(r => r.ObtenerPorId(1)).ReturnsAsync(cita);

        // Act
        var resultado = await _controller.ObtenerPorId(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(resultado);
        Assert.NotNull(okResult.Value);
    }

    [Fact]
    public async Task Crear_DebeRetornarCreated_CuandoDatosValidos()
    {
        // Arrange
        var dto = new CrearCitaDto
        {
            Nombre = "Juan",
            Email = "juan@test.com",
            Telefono = "618",
            Fecha = new DateTime(2026, 3, 30),
            Hora = TimeSpan.FromHours(9),
        };

        var citaNueva = CrearCitaMock();
        _citaRepositoryMock.Setup(r => r.ExisteEnHorario(It.IsAny<DateTime>(), It.IsAny<TimeSpan>()))
            .ReturnsAsync(false);
        _clienteRepositoryMock.Setup(r => r.ObtenerPorEmail(It.IsAny<string>()))
            .ReturnsAsync((Cliente?)null);
        _clienteRepositoryMock.Setup(r => r.Crear(It.IsAny<Cliente>()))
            .ReturnsAsync(CrearClienteMock());
        _citaRepositoryMock.Setup(r => r.Crear(It.IsAny<Cita>()))
            .ReturnsAsync(citaNueva);

        // Act
        var resultado = await _controller.Crear(dto);

        // Assert
        Assert.IsType<CreatedAtActionResult>(resultado);
    }

    [Fact]
    public async Task Actualizar_DebeRetornarOk_CuandoDatosValidos()
    {
        // Arrange
        var cita = CrearCitaMock();
        var citaActualizada = CrearCitaMock(estado: "confirmada");
        _citaRepositoryMock.Setup(r => r.ObtenerPorId(1)).ReturnsAsync(cita);
        _citaRepositoryMock.Setup(r => r.Actualizar(It.IsAny<Cita>())).ReturnsAsync(citaActualizada);

        // Act
        var resultado = await _controller.Actualizar(1, new ActualizarCitaDto { Estado = "confirmada" });

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(resultado);
        Assert.NotNull(okResult.Value);
    }

    [Fact]
    public async Task Eliminar_DebeRetornarOk_CuandoCitaExiste()
    {
        // Arrange
        var cita = CrearCitaMock();
        _citaRepositoryMock.Setup(r => r.ObtenerPorId(1)).ReturnsAsync(cita);
        _citaRepositoryMock.Setup(r => r.Eliminar(1)).Returns(Task.CompletedTask);

        // Act
        var resultado = await _controller.Eliminar(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(resultado);
        Assert.NotNull(okResult.Value);
    }
}