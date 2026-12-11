# Revisión: react/specs/tarjeta-partido

- **HU-1** cumplida. La prueba el E2E `react/e2e/partidos.spec.ts` ("HU-1: …"): verifica 12 tarjetas y el ganador con texto y clase. No verifica el orden del JSON ni que las tarjetas estén debajo de la lista, aunque son decisiones de la spec y no criterios.
- **CA-1 a CA-4** cumplidos. Cada uno tiene su test con el ID en el nombre en `react/src/components/TarjetaPartido.test.tsx`: CA-1 fecha, nombres y goles; CA-2 `.ganador` y "Ganó"; CA-3 "Empate" sin `.ganador`; CA-4 "vs", "Por jugar" y sin `.ganador`. El resultado de 5/5 incluye el test de `ListaEquipos` que ya existía. El de 2/2 incluye `e2e/inicio.spec.ts`, que también ya existía.
- **T3 antes del E2E**: no se puede verificar desde el repo. `tasks.md` solo muestra el estado final con todo en `[x]`. Lo doy por bueno según lo que me dijiste del OK en el chat. El orden de commits (rojo, verde, e2e, docs) es coherente con eso.
- **tasks.md**: T1 a T5 están marcadas y coinciden con lo hecho. El README tiene el agregado y `spec.md` está en `implementada`.
- **Casos borde sin test**: ganador visitante (las ramas `'visitante'` de `calcularResultado` y `armarLeyenda` no se ejecutan en ningún test), id de equipo desconocido (sin test por decisión de la spec) y un solo gol `null` (el tipo lo permite y el código lo trata como "por jugar").
- **Código solo para un test**: no encontré.
- **Fuera de alcance**: nada. La tarea agregó `TarjetaPartido.tsx` y su test, el cableado en `App.tsx`, las clases `.tarjeta-partido` y `.ganador` en `estilos.css`, `e2e/partidos.spec.ts`, la sección "Implementado" del README y la carpeta de spec. Ya existían: `equipos.json`, `partidos.json`, `types.ts`, `ListaEquipos` y su test, `inicio.spec.ts`, el resto de `estilos.css` y la primera parte del README.

## Incumplimientos de estándares

- `react.md` (Tests, buscar por rol y no por clase CSS): el unitario usa `querySelector('.ganador')` en CA-2, CA-3 y CA-4, y el E2E usa `locator('.ganador')`. Lo pide la spec ("tiene la clase `ganador`"), así que la spec y el estándar chocan. Lo agregó esta tarea.
- `general.md` (sin textos mágicos): en `TarjetaPartido.tsx` los textos `'Ganó'`, `'Empate'`, `'Por jugar'`, `'vs'`, `'–'` y `'Fecha'` están escritos directo, sin constantes con nombre. Lo agregó esta tarea. Es leve.
- `general.md` (un archivo de código por tarea): se tocaron 3 archivos (`TarjetaPartido.tsx`, `App.tsx`, `estilos.css`). Está justificado en `plan.md` como cableado mínimo, pero sin permiso explícito para salirse de la regla. Lo agregó esta tarea.
- `general.md` (datos inventados): `equipos.json` usa nombres de clubes reales (River Plate, Boca Juniors, Boca Unidos, Deportivo Mandiyú). El archivo ya existía, pero esta tarea copió "River Plate" en el fixture del test y en el E2E.
