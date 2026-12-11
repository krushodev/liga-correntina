# Plan: Resultados y partidos de un equipo

**Módulo:** dotnet
**Spec:** `spec.md`

## Archivo de código
- `dotnet/src/Liga.Api/Program.cs` (tests en `tests/Liga.Api.Tests/PartidosTests.cs`)

## Enfoque
- Un record `NuevoPartido` con goles `int?` para detectar faltantes.
- Una función local `ValidarPartido` que devuelve el mensaje de error o `null`.
- Los dos endpoints en `Program.cs`: validan, llaman a la función y responden.

## Estándares que aplican
- Endpoints ≤ 15 líneas, funciones ≤ 20, sin números mágicos (`FechaMinima`, `GolesMinimos`).
- Status 201/400/404, error `{ "error": ... }`, JSON en camelCase.
- Tests `CA1_...` con `WebApplicationFactory<Program>`; E2E con `[Trait("Category", "E2E")]`.

## Riesgos y casos borde
- Estado en memoria compartido entre tests de la clase: los POST usan equipos que no consulta CA-3.
- Goles ausentes en el JSON llegan como `null`: se rechazan.
