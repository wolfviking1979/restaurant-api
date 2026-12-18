import { useEffect, useState } from 'react'
import { getOrders, getOrder, createOrder, addOrderItem, closeOrder } from '../api/orders'
import type { Order, OrderWithItems } from '../api/orders'
import { getMenu } from '../api/menu'
import type { MenuItem } from '../api/menu'

export default function OrdersPage() {
  const [orders, setOrders] = useState<Order[]>([])
  const [selected, setSelected] = useState<OrderWithItems | null>(null)
  const [menu, setMenu] = useState<MenuItem[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  const loadOrders = () => {
    setLoading(true)
    getOrders()
      .then(setOrders)
      .catch(e => setError(e.message))
      .finally(() => setLoading(false))
  }

  useEffect(() => {
    loadOrders()
    getMenu().then(setMenu).catch(() => {})
  }, [])

  const openOrder = async (id: number) => {
    try {
      const data = await getOrder(id)
      setSelected(data)
    } catch (e: any) {
      alert(e.message)
    }
  }

  const handleCreate = async () => {
    const tableId = Number(prompt('Столик (id)') || 1)
    try {
      await createOrder({ tableId, channel: 'hall' })
      loadOrders()
    } catch (e: any) {
      alert(e.message)
    }
  }

  const handleAddItem = async () => {
    if (!selected) return
    const menuItemId = Number(prompt('ID блюда (из меню)') || 1)
    const qty = Number(prompt('Количество') || 1)
    try {
      await addOrderItem(selected.order.id, { menuItemId, qty })
      openOrder(selected.order.id)
    } catch (e: any) {
      alert(e.message)
    }
  }

  const handleClose = async () => {
    if (!selected) return
    if (!confirm('Закрыть заказ? Будет выполнено автосписание продуктов.')) return
    try {
      const result = await closeOrder(selected.order.id)
      alert(`Заказ закрыт. Сумма: ${result.total} ₽, позиций: ${result.itemsCount}`)
      setSelected(null)
      loadOrders()
    } catch (e: any) {
      alert(e.message)
    }
  }

  if (loading) return <p>Загрузка...</p>
  if (error) return <p style={{ color: 'red' }}>Ошибка: {error}</p>

  const menuName = (id: number) => menu.find(m => m.id === id)?.name ?? `#${id}`

  return (
    <div style={{ display: 'flex', gap: 20 }}>
      <div style={{ flex: 1 }}>
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
          <h2>Заказы ({orders.length})</h2>
          <button onClick={handleCreate}>+ Новый заказ</button>
        </div>
        <table border={1} cellPadding={6} style={{ borderCollapse: 'collapse', width: '100%', marginTop: 12 }}>
          <thead>
            <tr>
              <th>ID</th><th>Столик</th><th>Канал</th><th>Статус</th><th>Создан</th><th></th>
            </tr>
          </thead>
          <tbody>
            {orders.map(o => (
              <tr key={o.id} style={{ background: selected?.order.id === o.id ? '#eef' : undefined }}>
                <td>{o.id}</td>
                <td>{o.tableId ?? '—'}</td>
                <td>{o.channel}</td>
                <td>{o.status}</td>
                <td>{new Date(o.createdAt).toLocaleString('ru-RU')}</td>
                <td><button onClick={() => openOrder(o.id)}>Открыть</button></td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {selected && (
        <div style={{ flex: 1, border: '1px solid #ccc', padding: 12 }}>
          <h3>Заказ #{selected.order.id} ({selected.order.status})</h3>
          <button onClick={handleAddItem} disabled={selected.order.status === 'closed'}>
            + Добавить позицию
          </button>
          <table border={1} cellPadding={6} style={{ borderCollapse: 'collapse', width: '100%', marginTop: 12 }}>
            <thead>
              <tr><th>Блюдо</th><th>Кол-во</th><th>Цена</th><th>Сумма</th><th>Комментарий</th></tr>
            </thead>
            <tbody>
              {selected.items.map(i => (
                <tr key={i.id}>
                  <td>{menuName(i.menuItemId)}</td>
                  <td>{i.qty}</td>
                  <td>{i.price} ₽</td>
                  <td>{i.price * i.qty} ₽</td>
                  <td>{i.comment ?? '—'}</td>
                </tr>
              ))}
            </tbody>
          </table>
          {selected.order.status !== 'closed' && (
            <button onClick={handleClose} style={{ marginTop: 12 }}>
              Закрыть заказ (автосписание)
            </button>
          )}
        </div>
      )}
    </div>
  )
}