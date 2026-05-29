# 📦 Estoque API

API REST em **C# + ASP.NET Core 8** para controle de produtos e estoque com JWT, Swagger e SQLite.

---

## ✨ Funcionalidades

- CRUD completo de produtos
- Movimentações de estoque (entrada, saída, ajuste)
- Histórico de movimentações por produto
- Alertas de estoque baixo
- Estatísticas gerais
- Autenticação JWT (registro e login)
- Autorização por roles (admin / user)
- Swagger interativo com autenticação

---

## ▶️ Como rodar

```bash
# Na pasta EstoqueApi
cd EstoqueApi
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

Acesse: **http://localhost:5000**

---

## ✅ Testes

```bash
cd EstoqueApi.Tests
dotnet test
```

---

## 🔌 Endpoints principais

| Método | Rota | Auth | Descrição |
|---|---|---|---|
| POST | /api/auth/registrar | ❌ | Registrar usuário |
| POST | /api/auth/login | ❌ | Login e obter JWT |
| GET | /api/produtos | ❌ | Listar produtos |
| POST | /api/produtos | ✅ | Criar produto |
| PATCH | /api/produtos/{id} | ✅ | Atualizar produto |
| DELETE | /api/produtos/{id} | 👑 | Deletar (admin) |
| POST | /api/produtos/{id}/movimentar | ✅ | Movimentar estoque |
| GET | /api/produtos/estatisticas | ❌ | Estatísticas |

---

## 🗂️ Estrutura

```
estoque-api/
├── EstoqueApi/
│   ├── Controllers/
│   ├── Models/
│   ├── DTOs/
│   ├── Data/
│   ├── Services/
│   ├── Program.cs
│   └── appsettings.json
├── EstoqueApi.Tests/
│   └── ProdutoServiceTests.cs
└── EstoqueApi.sln
```

---

## 📄 Licença

MIT License
