# Task API (.NET 8)

API RESTful desenvolvida com ASP.NET Core para gerenciamento de tarefas com autenticação JWT,
persistência em banco de dados e documentação interativa via Swagger.

## 🚀 Tecnologias

- ASP.NET Core 8
- Entity Framework Core
- SQLite
- Swagger
- JWT Authentication
- BCrypt Password Hashing
- C#

---

## 📌 Funcionalidades

### 🔐 Autenticação

- Registro de usuário
- Login com JWT
- Proteção de rotas com Bearer Token

### ✅ Gerenciamento de tarefas

- Criar tarefas
- Listar tarefas
- Buscar tarefa por ID
- Atualizar tarefas
- Remover tarefas

### 📊 Controle de status

As tarefas possuem status automático:
- Peding
- InProgress
- Done

Regras:
- Ao criar -> Pending
- Ao atualizar:
    - isCompleted - false -> InProgress
    - isCompleted - true -> Done

---

## 🧠 Conceitos aplicados

- RESTful APIs
- Service Layer Pattern
- DTOs
- Dependency Injection
- Authentication & Authorization
- JWT Tokens
- Entity Framework Core
- SQLite Persistence
- Data Validation com DataAnnotations
- Swagger/OpenAPI
- Migrations

---

## ▶️ Como executar o projeto

1. Clonar o repositório

```
git clone <repository-url>
```

2. Restaurar dependências

```
dotnet restore
```

3. Aplicar migrations

```
dotnet ef database update
```

4. Executar a aplicação

```
dotnet run
```

A API será iniciada em:

```
http://localhost:8080
```

---

## ⚙️ Configuração JWT

No appsettings.json:

```
{
    "Jwt": {
        "Key": "YOUR_SUPER_SECRET_KEY"
    }
}
```

---

## 📷 Swagger

Acesse:

```
https://localhost:xxxx/swagger
```
A documentação possui suporte a autenticação JWT via botão Authorize.

---

## 🔐 Fluxo de autenticação

### Register usuário

#### Endpoint

```
POST /api/auth/register
```

#### Body

```
{
    "email": "user@email.com",
    "password": "123456"
}
```

---

### Login

#### Endpoint

```
POST /api/auth/login
```

#### Body

```
{
    "email": "user@email.com",
    "password": "123456"
}
```

#### Resposta

```
{
    "token": "jwt-token"
}
```

---

## 🔑 Autorização no Swagger

1. Faça login
2. Copie o token JWT
3. Clique em **Authorize**
4. Digite:

```
Bearer SEU_TOKEN
```
5. Agora os endpoints protegidos funcionarão

---

## 📋 Endpoints de Tasks

### 🔍 Listar tarefas

```
GET /api/tasks
```

---

### ➕ Criar tarefa

```
POST /api/tasks
```

#### Body

```
{
    "title": "Estudar JWT"
}
```

---

### ✏️ Atualizar tarefa

```
PUT /api/tasks/{id}
```

#### Body

```
{
    "title": "Estudar JWT avançado",
    "isCompleted": true
}
```

#### Resultado esperado

```
{
    "status": "Done"
}
```

---

### ❌ Remover tarefa

```
DELETE /api/tasks/{id}
```

---

## 🧪 Testes esperados

### Com JWT válido

✅ Endpoints funcionam normalmente
• GET /api/tasks
• POST /api/tasks
• PUT /api/tasks/{id}
• DELETE /api/tasks/{id}

### Sem token JWT

❌ Retorno esperado:

```
401 Unauthorized
```

---

## 📦 Pacotes utilizados

```
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add package Swashbuckle.AspNetCore
dotnet add package BCrypt.Net-Next
```

---

## 👨‍💻 Autor

Desenvolvido por Uelinton Janke.