# Revisión: dotnet / resultados-partidos

- **HU-1:** cumplida. La prueba `HU1_E2E_cargar_un_resultado_y_verlo_en_los_partidos_del_equipo`. Es el único E2E de esta tarea. El otro E2E del 11/11 es de `EquiposTests` y ya existía.
- **CA-1:** cumplido (`CA1_cargar_un_resultado_valido_devuelve_201_con_id_y_location`). **CA-2:** cumplido (`CA2_..._devuelve_400_con_error`, Theory que cubre los 5 casos de la spec). **CA-3:** cumplido (`CA3_..._ordenados_por_fecha`, ids [1,5,10], incluye un partido pendiente). **CA-4:** cumplido (`CA4_..._devuelve_404`).
- **T3:** está marcada, pero no puedo confirmar que se marcó antes de escribir los E2E. `tasks.md` no guarda cuándo se marcó cada tarea y no revisé el historial de git de ese archivo. El orden de los commits (tests en rojo, después la implementación, después el E2E) es coherente, pero no prueba que hubo OK humano.
- **Tareas:** las 5 están marcadas y coinciden con lo hecho. El README tiene la sección "Implementado" y la spec está en `implementada`.
- **Casos borde sin test:** (1) si el body trae `id`, se ignora (es una decisión de la spec y no tiene test). (2) Un equipo sin partidos devuelve 200 con `[]`, pero no se puede probar: todos los equipos de los datos iniciales tienen partidos. (3) Con JSON mal formado, body vacío o goles no enteros (`1.5`), el framework responde 400 con su propio formato, no con `{ "error": ... }`, y no hay test.
- **Código solo para que pase un test:** no hay. `public partial class Program;` es lo normal para usar `WebApplicationFactory`.
- **Fuera de alcance:** se agregaron 12 partidos iniciales en memoria (`Program.cs:17-31`) que no figuran ni en la spec ni en el plan. CA-3 los necesita, pero es una decisión que no quedó documentada.

## Incumplimientos de estándares
- dotnet.md "un tipo público = un archivo" y la carpeta `Modelos/`: los records `Partido` y `NuevoPartido` se declararon como públicos dentro de `Program.cs:89-91`. El plan no lo justifica.
- general.md "datos inventados": los partidos nuevos usan equipos reales (`river` "River Plate", `boca` "Boca Juniors", `boca-unidos`, `mandiyu`). La lista de equipos ya existía, pero esta tarea la amplía con partidos.
- general.md "sin números mágicos": el mensaje `"La fecha tiene que ser 1 o mayor"` (`Program.cs:73`) escribe el 1 a mano en vez de usar `FechaMinima`. En el test CA-1, `partido!.Id > 12` (`PartidosTests.cs:22`) es un número sin nombre.
- general.md "sin textos mágicos": los mensajes de error están escritos directamente en el código (`Program.cs:42,73,77,81,84`), sin constantes. `"Equipo no encontrado"` aparece repetido en el test.
- general.md "booleanos con prefijo es/tiene/hay": la función booleana se llama `ExisteEquipo` (`Program.cs:66`). Según la regla, sería `HayEquipo` o `EsEquipoExistente`.
- general.md "un test prueba una sola cosa": CA-2 es un solo Theory con 5 causas de rechazo distintas (es discutible).
- Límites de líneas (funciones, endpoints, archivos) y anidamiento: se cumplen. `Program.cs:59` tiene unos 140 caracteres; no hay una regla de largo de línea, pero conviene partirla.

## Notas sobre la revisión (verificadas contra `git log`)
- Los 12 partidos iniciales, los equipos y el record `Partido` ya estaban en el repo base (commit `7eece3e`); esta tarea no los agregó. Lo único nuevo en `Program.cs` es `NuevoPartido`, los dos endpoints, `ExisteEquipo` y `ValidarPartido`.
- T3: el OK humano se dio en el chat antes de escribir el E2E; el commit del E2E (`ab51a0d`) es posterior al de la implementación (`7b78b06`).
- Records en `Program.cs`: decisión tomada al ajustar `dotnet.md` (API chica en un solo archivo), aunque el estándar todavía menciona `Modelos/`.
