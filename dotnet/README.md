# .NET: resultados y partidos

**Pedido:** "Quiero cargar resultados y consultar los partidos de un equipo."

## Los 2 endpoints

| Endpoint | Para qué |
|---|---|
| `POST /partidos` | Cargar el resultado de un partido |
| `GET /equipos/{id}/partidos` | Ver los partidos de un equipo |

Forma de un partido:

```json
{ "id": 1, "fecha": 1, "local": "camba-cua", "visitante": "river", "golesLocal": 2, "golesVisitante": 1 }
```

Los datos se guardan en memoria.

- Dónde: los dos endpoints en `src/Liga.Api/Program.cs`.
- Ejemplo a seguir: `GET /equipos` y `tests/Liga.Api.Tests/EquiposTests.cs`.
- E2E: un test con `[Trait("Category", "E2E")]`. Una sola prueba: cargar un resultado y verlo al consultar el equipo.

El pedido está incompleto a propósito: descubrí qué falta decidir.

Probar a mano: `dotnet run --project src/Liga.Api` (puerto 5080)

## Implementado: resultados y partidos

- `POST /partidos` carga un resultado: valida fecha ≥ 1, equipos existentes y distintos, y goles ≥ 0. Devuelve 201 con el partido y `Location`, o 400 con `{ "error": "..." }`.
- `GET /equipos/{id}/partidos` devuelve los partidos del equipo (local y visitante, incluidos los pendientes) ordenados por fecha, o 404 si el equipo no existe.
- Spec: `specs/resultados-partidos/`. Tests: `dotnet test` (E2E: `--filter "Category=E2E"`).
- A mano: `dotnet run --project src/Liga.Api` y `Invoke-RestMethod http://localhost:5080/equipos/river/partidos`.
