const API_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000/api'

export async function api(path, options = {}) {
  const token = localStorage.getItem('token')
  const response = await fetch(`${API_URL}${path}`, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...(token && { Authorization: `Bearer ${token}` }),
      ...options.headers,
    },
  })

  if (!response.ok) {
    const error = await response.json().catch(() => ({}))
    throw new Error(error.message || firstValidationError(error.errors) || 'Ocorreu um erro.')
  }

  return response.status === 204 ? null : response.json()
}

function firstValidationError(errors) {
  if (!errors) return null
  return Object.values(errors).flat()[0]
}
