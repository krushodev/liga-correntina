# React: tarjeta de resultado

**Pedido:** "Quiero ver cada partido en una tarjeta, y que se note quién ganó."

- Datos: `src/data/partidos.json` y `src/data/equipos.json`.
- Dónde: un componente nuevo `src/components/TarjetaPartido.tsx`, mostrado en `src/App.tsx`.
- Ejemplo a seguir: `src/components/ListaEquipos.tsx` y su test.
- E2E: en `e2e/`.

El pedido está incompleto a propósito: descubrí qué falta decidir.

Probar a mano: `npm run dev`

## Implementado: tarjeta de resultado

- `TarjetaPartido` muestra cada partido de `partidos.json` con fecha, nombres y goles. El ganador va en verde y negrita, y la tarjeta dice "Ganó …"; los empates dicen "Empate" y los partidos sin goles, "vs" y "Por jugar".
- Spec: `specs/tarjeta-partido/`. Tests: `npm test` (CA-1…CA-4) y `npm run e2e` (HU-1).
- A mano: `npm run dev` y mirar las 12 tarjetas debajo de la lista de equipos.
