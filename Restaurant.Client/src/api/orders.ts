import { apiGet, apiPost } from './client'

export interface Order {
  id: number
  reservationId: number | null
  tableId: number | null
  channel: string
  status: string
  createdAt: string
  closedAt: string | null
}

export interface OrderItem {
  id: number
  orderId: number
  menuItemId: number
  qty: number
  price: number
  modifiers: string | null
  comment: string | null
}

export interface OrderWithItems {
  order: Order
  items: OrderItem[]
}

export const getOrders = () => apiGet<Order[]>('/Orders')
export const getOrder = (id: number) => apiGet<OrderWithItems>(`/Orders/${id}`)
export const createOrder = (o: { tableId?: number; channel?: string }) =>
  apiPost<Order>('/Orders', { tableId: o.tableId, channel: o.channel ?? 'hall' })
export const addOrderItem = (orderId: number, item: { menuItemId: number; qty: number; comment?: string }) =>
  apiPost<OrderItem>(`/Orders/${orderId}/items`, item)
export const closeOrder = (orderId: number) =>
  apiPost<{ order: Order; total: number; itemsCount: number }>(`/Orders/${orderId}/close`)