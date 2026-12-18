import { useEffect, useState } from 'react'
import { getStock, getExpiring, getWriteOffs, manualWriteOff } from '../api/stock'
import type { Stock, WriteOff } from '../api/stock'

export default function StockPage() {
  const [stocks, setStocks] = useState<Stock[]>([])
  const [expiring, setExpiring] = useState<Stock[]>([])
  const [writeOffs, setWriteOffs] = useState<WriteOff[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  const load = () => {
    setLoading(true)
    Promise.all([getStock(), getExpiring(), getWriteOffs()])
      .then(([s, e, w]) => {
        setStocks(s)
        setExpiring(e)
        setWriteOffs(w)
      })
      .catch(e => setError(e.message))
      .finally(() => setLoading(false))
  }

  useEffect(load, [])

  const handleWriteOff = async () => {
    const ingredientId = Number(prompt('ID ингредиента') || 1)
    const qty = Number(prompt('Количество') || 1)
    const reason = prompt('Причина', 'истёк срок') || 'истёк срок'
    try {
      await manualWriteOff({ ingredientId, qty, reason })
      load()
    } catch (e: any) {
      alert(e.message)
    }
  }

  if (loading) return <p>Загрузка...</p>
  if (error) return <p style={{ color: 'red' }}>Ошибка: {error}</p>

  return (
    <div>
      <h2>Склад</h2>

      <h3>Остатки ({stocks.length})</h3>
      <table border={1} cellPadding={6} style={{ borderCollapse: 'collapse', width: '100%', marginBottom: 20 }}>
        <thead>
          <tr><th>ID</th><th>Ингредиент</th><th>Кол-во</th><th>Ед.</th><th>Срок годности</th><th>Партия</th></tr>
        </thead>
        <tbody>
          {stocks.map(s => (
            <tr key={s.id}>
              <td>{s.id}</td>
              <td>{s.ingredientId}</td>
              <td>{s.qty}</td>
              <td>{s.unit}</td>
              <td>{s.expiryDate ? new Date(s.expiryDate).toLocaleDateString('ru-RU') : '—'}</td>
              <td>{s.batch ?? '—'}</td>
            </tr>
          ))}
        </tbody>
      </table>

      <h3>Истекающие (≤ 3 дней) ({expiring.length})</h3>
      <table border={1} cellPadding={6} style={{ borderCollapse: 'collapse', width: '100%', marginBottom: 20 }}>
        <thead>
          <tr><th>ID</th><th>Ингредиент</th><th>Кол-во</th><th>Срок годности</th><th>Партия</th></tr>
        </thead>
        <tbody>
          {expiring.map(s => (
            <tr key={s.id} style={{ background: '#fff3cd' }}>
              <td>{s.id}</td>
              <td>{s.ingredientId}</td>
              <td>{s.qty}</td>
              <td>{s.expiryDate ? new Date(s.expiryDate).toLocaleDateString('ru-RU') : '—'}</td>
              <td>{s.batch ?? '—'}</td>
            </tr>
          ))}
        </tbody>
      </table>

      <h3>История списаний ({writeOffs.length})</h3>
      <button onClick={handleWriteOff} style={{ marginBottom: 12 }}>+ Ручное списание</button>
      <table border={1} cellPadding={6} style={{ borderCollapse: 'collapse', width: '100%' }}>
        <thead>
          <tr><th>ID</th><th>Заказ</th><th>Ингредиент</th><th>Кол-во</th><th>Причина</th><th>Дата</th></tr>
        </thead>
        <tbody>
          {writeOffs.map(w => (
            <tr key={w.id}>
              <td>{w.id}</td>
              <td>{w.orderId ?? '—'}</td>
              <td>{w.ingredientId}</td>
              <td>{w.qty}</td>
              <td>{w.reason}</td>
              <td>{new Date(w.date).toLocaleDateString('ru-RU')}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}