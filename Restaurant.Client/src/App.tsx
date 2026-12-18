import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom'
import Layout from './components/Layout'
import ReservationsPage from './pages/ReservationsPage'
import MenuPage from './pages/MenuPage'
import OrdersPage from './pages/OrdersPage'
import StockPage from './pages/StockPage'

export default function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route element={<Layout />}>
          <Route index element={<Navigate to="/reservations" replace />} />
          <Route path="/reservations" element={<ReservationsPage />} />
          <Route path="/menu" element={<MenuPage />} />
          <Route path="/orders" element={<OrdersPage />} />
          <Route path="/stock" element={<StockPage />} />
        </Route>
      </Routes>
    </BrowserRouter>
  )
}