# Resultados y partidos de un equipo

**Módulo:** dotnet
**Estado:** implementada

## Problema
El organizador no puede cargar el resultado de un partido ni ver los partidos de un equipo: la API solo lista equipos.

## Decisiones
- `POST /partidos`: el servidor asigna el `id` (máximo actual + 1). Si el body trae `id`, se ignora.
- Body válido: `fecha` ≥ 1, `local` y `visitante` existen y son distintos, goles enteros ≥ 0 y obligatorios. Si no, 400 con `{ "error": "..." }`.
- Alta correcta: 201 con el partido creado y `Location: /partidos/{id}`.
- `GET /equipos/{id}/partidos`: partidos donde el equipo es local o visitante, ordenados por fecha, incluidos los pendientes (goles `null`).
- Equipo inexistente: 404 con `{ "error": "Equipo no encontrado" }`. Equipo sin partidos: 200 con `[]`.
- Supuesto: no se controlan duplicados; cada POST crea un partido nuevo.
- Un solo E2E (general.md y README): cargar un resultado y verlo al consultar el equipo.

## Historias de usuario

| ID | Como | Quiero | Para |
|---|---|---|---|
| HU-1 | organizador de la liga | cargar el resultado de un partido y consultar los partidos de un equipo | tener al día lo que jugó cada equipo |

## Criterios de aceptación

| ID | Historia | Dado | Cuando | Entonces |
|---|---|---|---|---|
| CA-1 | HU-1 | un body válido | hago `POST /partidos` | 201, el partido con `id` nuevo y header `Location` |
| CA-2 | HU-1 | un body inválido (equipo inexistente, mismo equipo, goles negativos o faltantes, fecha 0) | hago `POST /partidos` | 400 con `{ "error": "..." }` |
| CA-3 | HU-1 | el equipo `river` | hago `GET /equipos/river/partidos` | 200 con sus partidos de local y visitante, ordenados por fecha |
| CA-4 | HU-1 | un id de equipo que no existe | hago `GET /equipos/xyz/partidos` | 404 con `{ "error": "Equipo no encontrado" }` |

## Fuera de alcance
- Editar o borrar partidos, `GET /partidos/{id}`, tabla de posiciones, persistencia (todo en memoria).
