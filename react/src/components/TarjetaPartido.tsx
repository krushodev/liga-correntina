import type { Equipo, Partido } from '../types'

export type Resultado = 'local' | 'visitante' | 'empate' | 'por-jugar'

export function calcularResultado({ golesLocal, golesVisitante }: Partido): Resultado {
  if (golesLocal === null || golesVisitante === null) return 'por-jugar'
  if (golesLocal > golesVisitante) return 'local'
  if (golesVisitante > golesLocal) return 'visitante'
  return 'empate'
}

// Si el id no está en la lista, se muestra el id para no ocultar el partido.
function buscarNombre(equipos: Equipo[], id: string): string {
  return equipos.find((equipo) => equipo.id === id)?.nombre ?? id
}

function armarLeyenda(resultado: Resultado, local: string, visitante: string): string {
  if (resultado === 'local') return `Ganó ${local}`
  if (resultado === 'visitante') return `Ganó ${visitante}`
  if (resultado === 'empate') return 'Empate'
  return 'Por jugar'
}

type Props = { partido: Partido; equipos: Equipo[] }

export function TarjetaPartido({ partido, equipos }: Props) {
  const local = buscarNombre(equipos, partido.local)
  const visitante = buscarNombre(equipos, partido.visitante)
  const resultado = calcularResultado(partido)
  const marcador =
    resultado === 'por-jugar' ? 'vs' : `${partido.golesLocal} – ${partido.golesVisitante}`

  return (
    <article className="tarjeta-partido" aria-label={`${local} vs ${visitante}`}>
      <p>Fecha {partido.fecha}</p>
      <p>
        <span className={resultado === 'local' ? 'ganador' : undefined}>{local}</span> {marcador}{' '}
        <span className={resultado === 'visitante' ? 'ganador' : undefined}>{visitante}</span>
      </p>
      <p>{armarLeyenda(resultado, local, visitante)}</p>
    </article>
  )
}
