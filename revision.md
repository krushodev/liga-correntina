# Revisión — Aplicación de SDD (Bootcamp Devlights 2026)

Fork de [felix-toledo/liga-correntina](https://github.com/felix-toledo/liga-correntina). Hice dos tareas con el flujo `/sdd-mini`: **dotnet** y **react**. Cada tarea pasó por las mismas etapas: preguntas (grill), spec aprobada, tests en rojo, código en verde, prueba a mano con mi OK, E2E y cierre.

| Módulo | Tarea | Spec | Tests | Revisión completa |
|---|---|---|---|---|
| dotnet | `POST /partidos` y `GET /equipos/{id}/partidos` | [spec](dotnet/specs/resultados-partidos/spec.md) | 9 unitarios + 2 E2E en verde | [revision.md](dotnet/specs/resultados-partidos/revision.md) |
| react | Tarjeta de resultado de un partido | [spec](react/specs/tarjeta-partido/spec.md) | 5 unitarios + 2 E2E en verde | [revision.md](react/specs/tarjeta-partido/revision.md) |

## Estándares que cambié

- **dotnet.md:** los endpoints pueden vivir en `Program.cs` mientras la API sea chica, y agregué una sección API con status, formato de error `{ "error": ... }` y validación de la entrada.
- **react.md:** la lógica pura puede quedar en el archivo del componente hasta que tenga un segundo uso, los estilos van en `estilos.css` sin inline, y agregué una sección de accesibilidad (no comunicar solo con color, elementos semánticos con nombre).

## dotnet: resultados y partidos

Resumen del revisor:

- **HU-1:** cumplida, con `HU1_E2E_cargar_un_resultado_y_verlo_en_los_partidos_del_equipo`.
- **CA-1 a CA-4:** cumplidos, cada uno con su test.
- **Tareas T1 a T5:** marcadas y coinciden con lo hecho.
- **Código solo para que pase un test:** ninguno.
- **Casos borde sin test:** si el body trae `id`, se ignora; un equipo sin partidos devuelve `[]`; con JSON mal formado, el framework responde 400 con su propio formato en vez de `{ "error": ... }`.
- **Observaciones de estándares:**
  - Los mensajes de error están escritos directo en el código, sin constantes.
  - El mensaje de la fecha escribe el "1" a mano en vez de usar `FechaMinima`.
  - `ExisteEquipo` no lleva el prefijo `es`/`hay`/`tiene`.
  - Los records quedaron en `Program.cs` y no en `Modelos/`.
  - CA-2 es un solo test (un Theory) que cubre 5 casos.

## react: tarjeta de resultado

Resumen del revisor:

- **HU-1:** cumplida, con el E2E `e2e/partidos.spec.ts` (12 tarjetas y el ganador marcado con texto y clase).
- **CA-1 a CA-4:** cumplidos, cada uno con su test en `TarjetaPartido.test.tsx`.
- **Tareas T1 a T5:** marcadas y coinciden con lo hecho.
- **Código solo para que pase un test:** ninguno.
- **Fuera de alcance:** nada.
- **Casos borde sin test:** el ganador visitante, un id de equipo desconocido (decisión de la spec) y un partido con un solo gol en `null`.
- **Observaciones de estándares:**
  - Los tests buscan por la clase `.ganador` y no por rol: la spec y el estándar chocan en este punto.
  - Los textos ("Ganó", "Empate", "Por jugar") están escritos directo, sin constantes.
  - Se tocaron 3 archivos: el componente, más el cableado en `App.tsx` y `estilos.css`, justificado en el plan.
  - `equipos.json` ya traía nombres de clubes reales, y los tests los reutilizan.

## Proceso

- En react apareció trabajo hecho por otra sesión del agente: una spec marcada como aprobada sin que yo la aprobara, y código escrito sin pasar por los tests en rojo. Lo borré y rehice el flujo completo para respetar "sin spec aprobada no hay código" y "sin test en rojo tampoco".
- El revisor de dotnet dijo que la tarea agregaba los 12 partidos iniciales, y en realidad ya estaban en el repo base. Lo verifiqué con `git log` y lo dejé anotado en su revisión.
- Los commits los hice yo, en Conventional Commits y en inglés.

## Comentarios para la clase

- **El grill fue lo que más me sirvió.** El pedido parecía cerrado, pero aparecieron decisiones que no había pensado: qué pasa con un partido sin jugar, cómo se marca un empate, quién asigna el `id`. Al tenerlas escritas en la spec, después nadie discutía qué había que hacer.
- **Las tres pausas me dieron control sin frenar el trabajo.** Mi parte fue responder `ok`, aprobar la spec y probar a mano; el resto corrió solo. En la prueba a mano me equivoqué de carpeta al correr `dotnet run`, y estuvo bien que el flujo esperara mi OK en vez de asumirlo.
- **El agente también hace cosas por su cuenta.** En react, otra sesión dejó una spec marcada "aprobada" y código escrito sin tests en rojo antes. Si no lo revisaba, lo entregaba así. Me quedó claro que el harness ayuda, pero alguien tiene que mirar el `git status`.
- **El revisor es útil, pero no es infalible.** En dotnet afirmó que la tarea había agregado datos que ya estaban en el repo base; lo verifiqué con `git log` y lo corregí. Sus observaciones hay que contrastarlas igual que las del código.
- **Los estándares chocan entre sí o con la spec.** El estándar de dotnet pedía `Endpoints/` y el README pedía `Program.cs`; en react, la spec pedía la clase `ganador` y el estándar pide buscar por rol. Ajustar los estándares antes de arrancar resolvió el primer choque; el segundo lo marcó el revisor. Sería bueno que la plantilla de spec tenga un lugar para "excepciones al estándar".
- **Propuesta:** que el revisor también mire `git log` para chequear el orden rojo → verde → E2E, porque `tasks.md` solo muestra el estado final y no puede probar que la prueba humana fue antes del E2E.
