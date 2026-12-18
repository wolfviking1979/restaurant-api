import { Link, Outlet } from 'react-router-dom'

export default function Layout() {
  return (
    <div style={{ fontFamily: 'system-ui, sans-serif', maxWidth: 1100, margin: '0 auto', padding: 20 }}>
      <header style={{ display: 'flex', gap: 16, alignItems: 'center', borderBottom: '1px solid #ddd', paddingBottom: 12, marginBottom: 20 }}>
        <h1 style={{ margin: 0, fontSize: 22 }}>Ресторан «Северный двор»</h1>
        <nav style={{ display: 'flex', gap: 12 }}>
          <Link to="/reservations">Брони</Link>
          <Link to="/menu">Меню</Link>
          <Link to="/orders">Заказы</Link>
          <Link to="/stock">Склад</Link>
        </nav>
      </header>
      <Outlet />
    </div>
  )
}