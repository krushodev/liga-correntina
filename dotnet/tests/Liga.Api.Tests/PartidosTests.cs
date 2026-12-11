using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace Liga.Api.Tests;

public class PartidosTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private record ErrorRespuesta(string Error);

    [Fact]
    public async Task CA1_cargar_un_resultado_valido_devuelve_201_con_id_y_location()
    {
        var body = new { fecha = 4, local = "sportivo", visitante = "alvear", golesLocal = 2, golesVisitante = 0 };

        var respuesta = await factory.CreateClient().PostAsJsonAsync("/partidos", body);

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var partido = await respuesta.Content.ReadFromJsonAsync<Partido>();
        Assert.True(partido!.Id > 12);
        Assert.Equal($"/partidos/{partido.Id}", respuesta.Headers.Location!.ToString());
    }

    [Theory]
    [InlineData("""{ "fecha": 4, "local": "xyz", "visitante": "alvear", "golesLocal": 1, "golesVisitante": 0 }""")]
    [InlineData("""{ "fecha": 4, "local": "alvear", "visitante": "alvear", "golesLocal": 1, "golesVisitante": 0 }""")]
    [InlineData("""{ "fecha": 4, "local": "sportivo", "visitante": "alvear", "golesLocal": -1, "golesVisitante": 0 }""")]
    [InlineData("""{ "fecha": 4, "local": "sportivo", "visitante": "alvear", "golesLocal": 1 }""")]
    [InlineData("""{ "fecha": 0, "local": "sportivo", "visitante": "alvear", "golesLocal": 1, "golesVisitante": 0 }""")]
    public async Task CA2_cargar_un_resultado_invalido_devuelve_400_con_error(string json)
    {
        var contenido = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

        var respuesta = await factory.CreateClient().PostAsync("/partidos", contenido);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var error = await respuesta.Content.ReadFromJsonAsync<ErrorRespuesta>();
        Assert.False(string.IsNullOrWhiteSpace(error!.Error));
    }

    [Fact]
    public async Task CA3_partidos_de_un_equipo_trae_local_y_visitante_ordenados_por_fecha()
    {
        var partidos = await factory.CreateClient().GetFromJsonAsync<Partido[]>("/equipos/river/partidos");

        Assert.Equal([1, 5, 10], partidos!.Select(p => p.Id));
    }

    [Fact]
    public async Task CA4_partidos_de_un_equipo_inexistente_devuelve_404()
    {
        var respuesta = await factory.CreateClient().GetAsync("/equipos/xyz/partidos");

        Assert.Equal(HttpStatusCode.NotFound, respuesta.StatusCode);
        var error = await respuesta.Content.ReadFromJsonAsync<ErrorRespuesta>();
        Assert.Equal("Equipo no encontrado", error!.Error);
    }
}
