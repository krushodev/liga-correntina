var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

Equipo[] equipos =
[
    new Equipo("camba-cua", "Camba Cuá FC"),
    new Equipo("mandiyu", "Deportivo Mandiyú"),
    new Equipo("boca-unidos", "Boca Unidos"),
    new Equipo("alvear", "Alvear"),
    new Equipo("curupay", "Curupay"),
    new Equipo("sportivo", "Sportivo"),
    new Equipo("river", "River Plate"),
    new Equipo("boca", "Boca Juniors"),
];

// Partidos en memoria: se reinician al reiniciar la API.
List<Partido> partidos =
[
    new(1, 1, "camba-cua", "river", 2, 1),
    new(2, 1, "mandiyu", "boca", 1, 1),
    new(3, 1, "boca-unidos", "alvear", 3, 0),
    new(4, 1, "curupay", "sportivo", 0, 2),
    new(5, 2, "river", "mandiyu", 0, 1),
    new(6, 2, "boca", "camba-cua", 2, 2),
    new(7, 2, "alvear", "curupay", 1, 0),
    new(8, 2, "sportivo", "boca-unidos", 1, 1),
    new(9, 3, "camba-cua", "mandiyu", null, null),
    new(10, 3, "boca-unidos", "river", null, null),
    new(11, 3, "boca", "alvear", null, null),
    new(12, 3, "sportivo", "curupay", null, null),
];

const int FechaMinima = 1;
const int GolesMinimos = 0;

app.MapGet("/equipos", () => equipos);

app.MapGet("/equipos/{id}/partidos", (string id) =>
{
    if (!ExisteEquipo(id))
    {
        return Results.NotFound(new { error = "Equipo no encontrado" });
    }

    var partidosDelEquipo = partidos
        .Where(p => p.Local == id || p.Visitante == id)
        .OrderBy(p => p.Fecha);
    return Results.Ok(partidosDelEquipo);
});

app.MapPost("/partidos", (NuevoPartido nuevo) =>
{
    var error = ValidarPartido(nuevo);
    if (error is not null)
    {
        return Results.BadRequest(new { error });
    }

    var partido = new Partido(partidos.Max(p => p.Id) + 1, nuevo.Fecha, nuevo.Local!, nuevo.Visitante!, nuevo.GolesLocal, nuevo.GolesVisitante);
    partidos.Add(partido);
    return Results.Created($"/partidos/{partido.Id}", partido);
});

app.Run();

bool ExisteEquipo(string? id) => equipos.Any(e => e.Id == id);

// Devuelve el motivo del rechazo, o null si el partido es válido.
string? ValidarPartido(NuevoPartido nuevo)
{
    if (nuevo.Fecha < FechaMinima)
    {
        return "La fecha tiene que ser 1 o mayor";
    }
    if (!ExisteEquipo(nuevo.Local) || !ExisteEquipo(nuevo.Visitante))
    {
        return "El equipo local o visitante no existe";
    }
    if (nuevo.Local == nuevo.Visitante)
    {
        return "Un equipo no puede jugar contra sí mismo";
    }
    var hayGolesInvalidos = nuevo.GolesLocal is null or < GolesMinimos || nuevo.GolesVisitante is null or < GolesMinimos;
    return hayGolesInvalidos ? "Los goles son obligatorios y no pueden ser negativos" : null;
}

public record Equipo(string Id, string Nombre);

public record Partido(int Id, int Fecha, string Local, string Visitante, int? GolesLocal, int? GolesVisitante);

public record NuevoPartido(int Fecha, string? Local, string? Visitante, int? GolesLocal, int? GolesVisitante);

public partial class Program;
