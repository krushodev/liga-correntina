# Tarjeta de resultado de un partido

**Módulo:** react
**Estado:** implementada

## Problema
La portada solo lista equipos. Se quiere ver cada partido en una tarjeta y que se note quién ganó.

## Decisiones
- La tarjeta muestra "Fecha N" y `Local golesLocal – golesVisitante Visitante`, con los nombres de `equipos.json`.
- Ganador: su nombre lleva la clase `ganador` (negrita y verde) y la tarjeta dice "Ganó <nombre>" (no solo color).
- Empate: dice "Empate" y nadie se resalta.
- Por jugar (goles `null`): muestra "vs" en lugar de los goles y dice "Por jugar".
- Cada tarjeta es un `<article>` con `aria-label` "Local vs Visitante".
- `App.tsx` muestra las 12 tarjetas debajo de la lista, en el orden del JSON.
- Supuesto: si un id no está en `equipos.json`, se muestra el id (sin test).
- Un solo E2E (general.md).

## Historias de usuario

| ID | Como | Quiero | Para |
|---|---|---|---|
| HU-1 | hincha | ver cada partido en una tarjeta y que se note quién ganó | entender los resultados de un vistazo |

## Criterios de aceptación

| ID | Historia | Dado | Cuando | Entonces |
|---|---|---|---|---|
| CA-1 | HU-1 | un partido jugado | se muestra su tarjeta | se ven "Fecha N", los dos nombres y los goles |
| CA-2 | HU-1 | un partido con ganador | se muestra su tarjeta | el ganador tiene la clase `ganador` y dice "Ganó <nombre>" |
| CA-3 | HU-1 | un partido empatado | se muestra su tarjeta | dice "Empate" y nadie tiene la clase `ganador` |
| CA-4 | HU-1 | un partido con goles `null` | se muestra su tarjeta | dice "vs" y "Por jugar", y nadie tiene la clase `ganador` |

## Fuera de alcance
- Agrupar por fecha, filtros, tabla de posiciones, cambios en la lista de equipos.
