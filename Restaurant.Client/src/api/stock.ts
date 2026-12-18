import { apiGet, apiPost } from './client'

export interface Stock {
  id: number
  ingredientId: number
  qty: number
  unit: string
  expiryDate: string | null
  batch: string | null
}

export interface WriteOff {
  id: number
  orderId: number | null
  ingredientId: number
  qty: number
  reason: string
  date: string
}

export const getStock = () => apiGet<Stock[]>('/Stock')
export const getExpiring = () => apiGet<Stock[]>('/Stock/expiring')
export const getWriteOffs = () => apiGet<WriteOff[]>('/Stock/writeoffs')
export const manualWriteOff = (data: { ingredientId: number; qty: number; reason: string }) =>
  apiPost<WriteOff>('/Stock/writeoff', data)