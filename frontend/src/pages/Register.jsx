import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { api } from '../api'

export default function Register() {
  const navigate = useNavigate()
  const [form, setForm] = useState({ name: '', email: '', password: '', cpf: '', role: 'User' })
  const [error, setError] = useState('')

  async function handleSubmit(event) {
    event.preventDefault()
    setError('')
    try {
      await api('/auth/register', { method: 'POST', body: JSON.stringify(form) })
      navigate('/login', { replace: true })
    } catch (err) {
      setError(err.message)
    }
  }

  function update(event) {
    setForm({ ...form, [event.target.name]: event.target.value })
  }

  return (
    <main className="centered">
      <form className="card" onSubmit={handleSubmit}>
        <h1>Criar conta</h1>
        {error && <p className="error">{error}</p>}
        <label>Nome<input name="name" minLength="2" maxLength="100" required value={form.name} onChange={update} /></label>
        <label>E-mail<input name="email" type="email" required value={form.email} onChange={update} /></label>
        <label>CPF<input name="cpf" required placeholder="Somente números" value={form.cpf} onChange={update} /></label>
        <label>Senha<input name="password" type="password" minLength="6" required value={form.password} onChange={update} /></label>
        <label>Perfil<select name="role" value={form.role} onChange={update}><option value="User">Usuário</option><option value="Administrator">Administrador</option></select></label>
        <button type="submit">Cadastrar</button>
        <p>Já tem conta? <Link to="/login">Entrar</Link></p>
      </form>
    </main>
  )
}
