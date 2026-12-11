# Plan: Tarjeta de resultado de un partido

**Módulo:** react
**Spec:** `spec.md`

## Archivo de código
- `src/components/TarjetaPartido.tsx` (test al lado). Cableado de 3 líneas en `src/App.tsx` (lo pide el README) y la clase `.ganador` en `src/estilos.css`.

## Enfoque
- Función pura exportada `calcularResultado(partido)` → `'local' | 'visitante' | 'empate' | 'por-jugar'`.
- Componente con props `{ partido, equipos }`: busca nombres, calcula el resultado y arma el `article`.
- `App.tsx` recorre `partidos.json` con `key={partido.id}`.

## Estándares que aplican
- Componente < 60 líneas, props ≤ 5, `import type`, sin `any`, clases `kebab-case`, sin estilos inline.
- Ganador comunicado con texto además del color; búsqueda por rol en tests.

## Riesgos y casos borde
- Goles `null` (4 partidos de la fecha 3), empate, id de equipo desconocido.
