import { useEffect, useState } from 'react'
import { getMenu, getCategories, toggleStopList } from '../api/menu'
import type { MenuItem, MenuCategory } from '../api/menu'

export default function MenuPage() {
  const [items, setItems] = useState<MenuItem[]>([])
  const [categories, setCategories] = useState<MenuCategory[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  const load = () => {
    setLoading(true)
    Promise.all([getMenu(), getCategories()])
      .then(([menu, cats]) => {
        setItems(menu)
        setCategories(cats)
      })
      .catch(e => setError(e.message))
      .finally(() => setLoading(false))
  }

  useEffect(load, [])

  const handleToggle = async (id: number) => {
    try {
      await toggleStopList(id)
      load()
    } catch (e: any) {
      alert(e.message)
    }
  }

  if (loading) return <p>Загрузка...</p>
  if (error) return <p style={{ color: 'red' }}>Ошибка: {error}</p>

  const categoryName = (id: number) => categories.find(c => c.id === id)?.name ?? '—'

  return (
    <div>
      <h2>Меню ({items.length})</h2>
      <table border={1} cellPadding={6} style={{ borderCollapse: 'collapse', width: '100%', marginTop: 12 }}>
        <thead>
          <tr>
            <th>ID</th><th>Категория</th><th>Название</th><th>Цена</th><th>Себестоимость</th><th>Стоп-лист</th><th></th>
          </tr>
        </thead>
        <tbody>
          {items.map(i => (
            <tr key={i.id} style={{ opacity: i.isStopList ? 0.6 : 1 }}>
              <td>{i.id}</td>
              <td>{categoryName(i.categoryId)}</td>
              <td>{i.name}</td>
              <td>{i.price} ₽</td>
              <td>{i.cost} ₽</td>
              <td>{i.isStopList ? 'Да' : 'Нет'}</td>
              <td>
                <button onClick={() => handleToggle(i.id)}>
                  {i.isStopList ? 'Убрать из стоп-листа' : 'В стоп-лист'}
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}