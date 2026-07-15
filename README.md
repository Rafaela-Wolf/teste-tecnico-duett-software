# Teste técnico Duett Software

Sistema simples de cadastro e autenticação de usuários, feito com ASP.NET Core, React, JWT e banco de dados em memória.

## Funcionalidades

- Cadastro público com nome, e-mail, senha, CPF e perfil
- Validação de e-mail e CPF duplicados e validação dos dígitos do CPF
- Login com JWT e senhas armazenadas com hash
- Home protegida com a mensagem `Hola Mundo`
- Troca da própria senha com confirmação
- Lista e exclusão de usuários somente para administradores
- Rotas protegidas no backend e no frontend
- Seed de um usuário administrador
- Swagger em `/swagger` e arquivo [swagger.json](swagger.json)

## Tecnologias

- .NET 10 e Entity Framework Core InMemory
- JWT Bearer e `PasswordHasher`
- Swagger / OpenAPI
- React 18, Context API, React Router e Vite

## Como executar

Pré-requisitos: SDK .NET 10 e Node.js 20 ou superior.

### Backend

```bash
dotnet restore
dotnet run --project backend/DuettUsers.Api --urls http://localhost:5000
```

A API ficará em `http://localhost:5000` e o Swagger em `http://localhost:5000/swagger`.

### Frontend

Em outro terminal:

```bash
cd frontend
npm install
npm run dev
```

Abra `http://localhost:5173`.

## Usuário criado pelo seed

- E-mail: `admin@duett.com`
- Senha: `Admin123!`
- Perfil: `Administrator`

O banco InMemory é recriado sempre que a API reinicia. A chave JWT presente no `appsettings.json` serve somente para desenvolvimento; em produção ela deve ser fornecida por variável de ambiente ou gerenciador de segredos.

## Endpoints principais

| Método | Rota | Acesso |
| --- | --- | --- |
| POST | `/api/auth/register` | Público |
| POST | `/api/auth/login` | Público |
| GET | `/api/home` | Autenticado |
| PUT | `/api/users/me/password` | Autenticado |
| GET | `/api/users` | Administrador |
| DELETE | `/api/users/{id}` | Administrador |