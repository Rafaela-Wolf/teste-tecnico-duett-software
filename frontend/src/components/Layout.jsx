import { Link, useNavigate } from 'react-router-dom'
import { useAuth } from '../AuthContext'

export default function Layout({ children }) {
  const { user, logout } = useAuth()
  const navigate = useNavigate()

  function handleLogout() {
    logout()
    navigate('/login')
  }

  return (
    <>
      <header>
        <strong>Duett Usuários</strong>
        <nav>
          <Link to="/">Home</Link>
          <Link to="/trocar-senha">Trocar senha</Link>
          {user.role === 'Administrator' && <Link to="/usuarios">Usuários</Link>}
          <button className="link-button" onClick={handleLogout}>Sair</button>
        </nav>
      </header>
      <main>{children}</main>
    </>
  )
}
