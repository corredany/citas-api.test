namespace CitasApi.Tests;

using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using CitasApi.Infrastructure.Database;
using CitasApi.Domain.Entities;
using CitasApi.Domain.DTOs;
using System.Net;
using System.Net.Http.Json;
using Xunit;

public class CitasControllerTests : BaseIntegrationTest
{
    public CitasControllerTests(WebApplicationFactory<Program> factory) : base(factory) { }

    private async Task SeedData()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        context.Clientes.Add(new Cliente
        {
            Id = 1,
            Nombre = "Juan Pérez",
            Email = "juan@test.com",
            Telefono = "6181234567",
            CreadoEn = DateTime.UtcNow,
        });

        context.Citas.Add(new Cita
        {
            Id = 1,
            ClienteId = 1,
            Fecha = new DateTime(2026, 3, 30),
            Hora = TimeSpan.FromHours(9),
            Estado = "pendiente",
            CreadoEn = DateTime.UtcNow,
            ActualizadoEn = DateTime.UtcNow,
        });

        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task POST_Citas_DebeRetornar201_CuandoDatosValidos()
    {
        var dto = new CrearCitaDto
        {
            Nombre = "Ana García",
            Email = "ana@test.com",
            Telefono = "6189876543",
            Fecha = new DateTime(2026, 3, 31),
            Hora = TimeSpan.FromHours(10),
            Notas = "Me interesa un closet",
        };

        var response = await _client.PostAsJsonAsync("/api/citas", dto);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task POST_Citas_DebeRetornar400_CuandoFechaEsFinDeSemana()
    {
        var dto = new CrearCitaDto
        {
            Nombre = "Ana García",
            Email = "ana@test.com",
            Telefono = "6189876543",
            Fecha = new DateTime(2026, 3, 28),
            Hora = TimeSpan.FromHours(9),
        };

        var response = await _client.PostAsJsonAsync("/api/citas", dto);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task POST_Citas_DebeRetornar400_CuandoHoraFueraDeRango()
    {
        var dto = new CrearCitaDto
        {
            Nombre = "Ana García",
            Email = "ana@test.com",
            Telefono = "6189876543",
            Fecha = new DateTime(2026, 3, 30),
            Hora = TimeSpan.FromHours(15),
        };

        var response = await _client.PostAsJsonAsync("/api/citas", dto);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GET_Citas_DebeRetornar401_SinToken()
    {
        var response = await _client.GetAsync("/api/citas");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GET_Citas_DebeRetornar401_ConTokenInvalido()
    {
        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", "token_invalido");

        var response = await _client.GetAsync("/api/citas");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);

        _client.DefaultRequestHeaders.Authorization = null;
    }

    [Fact]
    public async Task GET_Citas_DebeRetornar200_ConTokenValido()
    {
        await SeedData();
        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", GenerarTokenValido());

        var response = await _client.GetAsync("/api/citas");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        _client.DefaultRequestHeaders.Authorization = null;
    }

    [Fact]
    public async Task GET_Citas_PorId_DebeRetornar404_CuandoNoExiste()
    {
        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", GenerarTokenValido());

        var response = await _client.GetAsync("/api/citas/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

        _client.DefaultRequestHeaders.Authorization = null;
    }
}