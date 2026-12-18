import { apiGet, apiPost, apiPut, apiDelete } from './client'

export interface MenuItem {
  id: number
  categoryId: number
  name: string
  price: number
  cost: number
  isStopList: boolean
}

export interface MenuCategory {
  id: number
  name: string
}

export const getMenu = () => apiGet<MenuItem[]>('/Menu')
export const getCategories = () => apiGet<MenuCategory[]>('/Menu/categories')
export const createMenuItem = (item: Omit<MenuItem, 'id'>) => apiPost<MenuItem>('/Menu', item)
export const updateMenuItem = (id: number, item: MenuItem) => apiPut<MenuItem>(`/Menu/${id}`, item)
export const deleteMenuItem = (id: number) => apiDelete(`/Menu/${id}`)
export const toggleStopList = (id: number) => apiPut<MenuItem>(`/Menu/${id}/stop-list`)