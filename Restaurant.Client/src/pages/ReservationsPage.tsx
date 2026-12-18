import { useEffect, useState } from 'react'
import { getReservations, createReservation, cancelReservation } from '../api/reservations'
import type { Reservation } from '../api/reservations'

export default function ReservationsPage() {
  const [items, setItems] = useState<Reservation[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  const load = () => {
    setLoading(true)
    getReservations()
      .then(setItems)
      .catch(e => setError(e.message))
      .finally(() => setLoading(false))
  }

  useEffect(load, [])

  const handleCancel = async (id: number) => {
    try {
      await cancelReservation(id)
      load()
    } catch (e: any) {
      alert(e.message)
    }
  }

  const handleCreate = async () => {
    const guestName = prompt('Имя гостя')
    if (!guestName) return
    const tableId = Number(prompt('Столик (id)') || 1)
    const guestsCount = Number(prompt('Гостей') || 2)
    try {
      await createReservation({
        tableId,
        guestName,
        phone: '',
        datetime: new Date().toISOString(),
        guestsCount,
        deposit: 0,
      })
      load()
    } catch (e: any) {
      alert(e.message)
    }
  }

  if (loading) return <p>Загрузка...</p>
  if (error) return <p style={{ color: 'red' }}>Ошибка: {error}</p>

  return (
    <div>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
        <h2>Брони ({items.length})</h2>
        <button onClick={handleCreate}>+ Новая бронь</button>
      </div>
      <table border={1} cellPadding={6} style={{ borderCollapse: 'collapse', width: '100%', marginTop: 12 }}>
        <thead>
          <tr>
            <th>ID</th><th>Гость</th><th>Столик</th><th>Дата</th><th>Гостей</th><th>Статус</th><th></th>
          </tr>
        </thead>
        <tbody>
          {items.map(r => (
            <tr key={r.id}>
              <td>{r.id}</td>
              <td>{r.guestName}</td>
              <td>{r.tableId}</td>
              <td>{new Date(r.datetime).toLocaleString('ru-RU')}</td>
              <td>{r.guestsCount}</td>
              <td>{r.status}</td>
              <td>
                {r.status !== 'cancelled' && (
                  <button onClick={() => handleCancel(r.id)}>Отменить</button>
                )}
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}