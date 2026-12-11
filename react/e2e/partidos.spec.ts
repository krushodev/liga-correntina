import { expect, test } from '@playwright/test'

const PARTIDOS_EN_JSON = 12

test('HU-1: la portada muestra una tarjeta por partido y se nota quién ganó', async ({ page }) => {
  await page.goto('/')

  await expect(page.getByRole('article')).toHaveCount(PARTIDOS_EN_JSON)
  const tarjeta = page.getByRole('article', { name: 'Camba Cuá FC vs River Plate' })
  await expect(tarjeta).toContainText('Ganó Camba Cuá FC')
  await expect(tarjeta.locator('.ganador')).toHaveText('Camba Cuá FC')
})
