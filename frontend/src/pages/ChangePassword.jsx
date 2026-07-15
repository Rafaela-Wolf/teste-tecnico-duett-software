import { useState } from 'react'
import { api } from '../api'

export default function ChangePassword() {
  const [form, setForm] = useState({ currentPassword: '', newPassword: '', confirmPassword: '' })
  const [message, setMessage] = useState('')
  const [error, setError] = useState('')

  async function handleSubmit(event) {
    event.preventDefault()
    setError('')
    setMessage('')
    if (form.newPassword !== form.confirmPassword) {
      setError('A confirmação da senha não confere.')
      return
    }
    try {
      await api('/users/me/password', { method: 'PUT', body: JSON.stringify(form) })
      setMessage('Senha alterada com sucesso.')
      setForm({ currentPassword: '', newPassword: '', confirmPassword: '' })
    } catch (err) {
      setError(err.message)
    }
  }

  function update(event) {
    setForm({ ...form, [event.target.name]: event.target.value })
  }

  return (
    <form className="card" onSubmit={handleSubmit}>
      <h1>Trocar minha senha</h1>
      {error && 
        <p className="error">{error}</p>
      }
      {message && 
      <p className="success">
        {message}</p>
      }
      <label>Senha atual
        <input name="currentPassword" type="password" required value={form.currentPassword} onChange={update} /></label>
      <label>Nova senha
        <input name="newPassword" type="password" minLength="6" required value={form.newPassword} onChange={update} /></label>
      <label>Confirmar nova senha
        <input name="confirmPassword" type="password" minLength="6" required value={form.confirmPassword} onChange={update} /></label>
      <button type="submit">Alterar senha</button>
    </form>
  )
}
