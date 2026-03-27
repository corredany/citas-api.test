namespace CitasApi.Tests;

using CitasApi.Application.Controllers;
using CitasApi.Application.Logic;
using CitasApi.Domain.Entities;
using CitasApi.Domain.Exceptions;
using CitasApi.Domain.Interfaces.Repositories;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

public class ClientesControllerTests
{
    private readonly Mock<IClienteRepository> _clienteRepositoryMock;
    private readonly ClientesController _controller;

    public ClientesControllerTests()
    {
        _clienteRepositoryMock = new Mock<IClienteRepository>();

        var obtenerClientesUseCase = new ObtenerClientesUseCase(_clienteRepositoryMock.Object);
        var obtenerClientePorIdUseCase = new ObtenerClientePorIdUseCase(_clienteRepositoryMock.Object);

        _controller = new ClientesController(obtenerClientesUseCase, obtenerClientePorIdUseCase);
    }

    private Cliente CrearClienteMock(int id = 1) => new Cliente
    {
        Id = id,
        Nombre = "Juan Pérez",
        Email = "juan@test.com",
        Telefono = "6181234567",
        CreadoEn = DateTime.UtcNow,
    };

    [Fact]
    public async Task ObtenerTodos_DebeRetornarOk_CuandoExistenClientes()
    {
        // Arrange
        var clientes = new List<Cliente> { CrearClienteMock(1), CrearClienteMock(2) };
        _clienteRepositoryMock.Setup(r => r.ObtenerTodos()).ReturnsAsync(clientes);

        // Act
        var resultado = await _controller.ObtenerTodos();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(resultado);
        Assert.NotNull(okResult.Value);
    }

    [Fact]
    public async Task ObtenerTodos_DebeRetornarOk_CuandoNoHayClientes()
    {
        // Arrange
        _clienteRepositoryMock.Setup(r => r.ObtenerTodos())
            .ReturnsAsync(new List<Cliente>());

        // Act
        var resultado = await _controller.ObtenerTodos();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(resultado);
        Assert.NotNull(okResult.Value);
    }

    [Fact]
    public async Task ObtenerPorId_DebeRetornarOk_CuandoClienteExiste()
    {
        // Arrange
        var cliente = CrearClienteMock();
        _clienteRepositoryMock.Setup(r => r.ObtenerPorId(1)).ReturnsAsync(cliente);

        // Act
        var resultado = await _controller.ObtenerPorId(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(resultado);
        Assert.NotNull(okResult.Value);
    }

    [Fact]
    public async Task ObtenerPorId_DebeLanzarExcepcion_CuandoClienteNoExiste()
    {
        // Arrange
        _clienteRepositoryMock.Setup(r => r.ObtenerPorId(999))
            .ReturnsAsync((Cliente?)null);

        // Act & Assert
        await Assert.ThrowsAsync<ClienteNoEncontradoException>(() => _controller.ObtenerPorId(999));
    }
}