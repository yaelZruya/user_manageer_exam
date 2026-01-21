import { ref } from 'vue'
import { useLoader } from './useLoader'

interface ApiResponse<T> {
  data: T
  success: boolean
  message?: string
}

export const useApi = () => {
  const { show: showLoader, hide: hideLoader } = useLoader()
  const baseUrl = import.meta.env.VITE_API_BASE_URL || 'https://localhost:7237'

  // Generic API call function
  const apiCall = async <T>(
    endpoint: string, 
    options: RequestInit = {}
  ): Promise<ApiResponse<T>> => {
    try {
      showLoader()
      
      const response = await fetch(`${baseUrl}${endpoint}`, {
        headers: {
          'Content-Type': 'application/json',
          ...options.headers
        },
        ...options
      })

      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`)
      }

      const data = await response.json()
      
      hideLoader()
      return {
        data,
        success: true
      }
    } catch (error) {
      hideLoader()
      console.error('API call failed:', error)
      return {
        data: null as any,
        success: false,
        message: error instanceof Error ? error.message : 'Unknown error'
      }
    }
  }

  // User-specific API functions
  const getUsers = () => {
    return apiCall<any[]>('/api/users')
  }

  const getUserById = (id: string) => {
    return apiCall<any>(`/api/users/${id}`)
  }

  const createUser = (userData: any) => {
    return apiCall<any>('/api/users', {
      method: 'POST',
      body: JSON.stringify(userData)
    })
  }

  const updateUser = (id: string, userData: any) => {
    return apiCall<any>(`/api/users/${id}`, {
      method: 'PUT',
      body: JSON.stringify(userData)
    })
  }

  const deleteUser = (id: string) => {
    return apiCall<any>(`/api/users/${id}`, {
      method: 'DELETE'
    })
  }

  // Search users
  const searchUsers = (searchParams: { userName?: string, positionName?: string }) => {
    const queryParams = new URLSearchParams()
    if (searchParams.userName) queryParams.append('userName', searchParams.userName)
    if (searchParams.positionName) queryParams.append('positionName', searchParams.positionName)
    
    const queryString = queryParams.toString()
    const endpoint = queryString ? `/api/users/search?${queryString}` : '/api/users'
    
    return apiCall<any[]>(endpoint)
  }

  const getRoles = () => {
  return apiCall<any[]>('/api/roles')
}


  return {
    apiCall,
    getUsers,
    getUserById,
    createUser,
    updateUser,
    deleteUser,
    searchUsers,
    getRoles
  }
}