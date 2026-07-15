import { useCallback, useEffect, useState } from 'react'
import { api } from '../api'
import { useAuth } from '../AuthContext'

export default function Users() {
  const { user: currentUser } = useAuth()
  const [users, setUsers] = useState([])
  const [error, setError] = useState('')

  const loadUsers = useCallback(async () => {
    try {
      setUsers(await api('/users'))
    } catch (err) {
      setError(err.message)
    }
  }, [])

  useEffect(() => { loadUsers() }, [loadUsers])

  async function remove(user) {
    if (!window.confirm(`Excluir ${user.name}?`)) return
    try {
      await api(`/users/${user.id}`, { method: 'DELETE' })
      setUsers(users.filter((item) => item.id !== user.id))
    } catch (err) {
      setError(err.message)
    }
  }

  return (
    <section>
      <h1>Usuários cadastrados</h1>
      {error && <p className="error">{error}</p>}
      <div className="table-wrap"><table>
        <thead><tr><th>Nome</th><th>E-mail</th><th>CPF</th><th>Perfil</th><th>Ação</th></tr></thead>
        <tbody>{users.map((user) => <tr key={user.id}>
          <td>{user.name}</td><td>{user.email}</td><td>{user.cpf}</td><td>{user.role}</td>
          <td><button className="danger" disabled={user.id === currentUser.id} onClick={() => remove(user)}>Excluir</button></td>
        </tr>)}</tbody>
      </table></div>
    </section>
  )
}
