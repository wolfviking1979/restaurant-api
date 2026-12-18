import { apiGet, apiPost, apiDelete } from './client'

export interface Reservation {
  id: number
  tableId: number
  guestName: string
  phone?: string
  datetime: string
  guestsCount: number
  deposit: number
  status: string
}

export const getReservations = () => apiGet<Reservation[]>('/Reservations')
export const createReservation = (r: Omit<Reservation, 'id' | 'status'>) =>
  apiPost<Reservation>('/Reservations', { ...r, status: 'new' })
export const cancelReservation = (id: number) => apiDelete(`/Reservations/${id}`)