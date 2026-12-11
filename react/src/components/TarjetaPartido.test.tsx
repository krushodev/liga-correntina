import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import type { Equipo, Partido } from '../types'
import { TarjetaPartido } from './TarjetaPartido'

const EQUIPOS: Equipo[] = [
  { id: 'camba-cua', nombre: 'Camba Cuá FC' },
  { id: 'river', nombre: 'River Plate' },
]

const PARTIDO_JUGADO: Partido = {
  id: 1,
  fecha: 1,
  local: 'camba-cua',
  visitante: 'river',
  golesLocal: 2,
  golesVisitante: 1,
}

const NOMBRE_TARJETA = 'Camba Cuá FC vs River Plate'

describe('TarjetaPartido', () => {
  it('CA-1: un partido jugado muestra la fecha, los nombres y los goles', () => {
    render(<TarjetaPartido partido={PARTIDO_JUGADO} equipos={EQUIPOS} />)

    const tarjeta = screen.getByRole('article', { name: NOMBRE_TARJETA })
    expect(tarjeta).toHaveTextContent('Fecha 1')
    expect(tarjeta).toHaveTextContent('Camba Cuá FC 2 – 1 River Plate')
  })

  it('CA-2: el ganador tiene la clase ganador y la tarjeta dice quién ganó', () => {
    render(<TarjetaPartido partido={PARTIDO_JUGADO} equipos={EQUIPOS} />)

    const tarjeta = screen.getByRole('article', { name: NOMBRE_TARJETA })
    expect(tarjeta.querySelector('.ganador')).toHaveTextContent('Camba Cuá FC')
    expect(tarjeta).toHaveTextContent('Ganó Camba Cuá FC')
  })

  it('CA-3: un empate dice Empate y nadie tiene la clase ganador', () => {
    const empate = { ...PARTIDO_JUGADO, golesLocal: 1, golesVisitante: 1 }

    render(<TarjetaPartido partido={empate} equipos={EQUIPOS} />)

    const tarjeta = screen.getByRole('article', { name: NOMBRE_TARJETA })
    expect(tarjeta).toHaveTextContent('Empate')
    expect(tarjeta.querySelector('.ganador')).toBeNull()
  })

  it('CA-4: un partido sin goles dice vs y Por jugar, sin ganador', () => {
    const porJugar = { ...PARTIDO_JUGADO, golesLocal: null, golesVisitante: null }

    render(<TarjetaPartido partido={porJugar} equipos={EQUIPOS} />)

    const tarjeta = screen.getByRole('article', { name: NOMBRE_TARJETA })
    expect(tarjeta).toHaveTextContent('Camba Cuá FC vs River Plate')
    expect(tarjeta).toHaveTextContent('Por jugar')
    expect(tarjeta.querySelector('.ganador')).toBeNull()
  })
})
