import { useEffect, useState } from 'react'
import { api } from '../api'

export default function Home() {
  const [message, setMessage] = useState('')

  useEffect(() => {
    api('/home').then((data) => setMessage(data.message)).catch((err) => setMessage(err.message))
  }, [])

  return <section>
    <h1>{message || 'Carregando...'}</h1>
  </section>
}