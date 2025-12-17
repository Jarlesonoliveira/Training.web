# 🖥️ Minha API - Backend (.NET 8)

API desenvolvida em **.NET 8** para integração com o frontend, contendo:
- Swagger/OpenAPI para documentação
- Serilog para logging estruturado
- CORS configurado para múltiplos ambientes
- Health Checks + UI
- Rate Limiting
- Banco de dados SQL Server com Entity Framework Core
- Endpoints para Landing Page, Parceiros, Leads
- Conformidade LGPD

---

## 🚀 Tecnologias Utilizadas
- [.NET 8](https://dotnet.microsoft.com/)
- [Entity Framework Core](https://learn.microsoft.com/ef/core/)
- [SQL Server](https://www.microsoft.com/sql-server)
- [Swagger / Swashbuckle](https://github.com/domaindrivendev/Swashbuckle.AspNetCore)
- [Serilog](https://serilog.net/)
- [ASP.NET Core Rate Limiting](https://learn.microsoft.com/aspnet/core/performance/rate-limit)
- [Health Checks UI](https://github.com/Xabaril/AspNetCore.Diagnostics.HealthChecks)

---

## 📦 Pré-requisitos
Antes de iniciar, certifique-se de ter instalado:
- [.NET SDK 8](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [SQL Server](https://www.microsoft.com/sql-server) (local ou remoto)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) ou [VS Code](https://code.visualstudio.com/)
- Ferramenta de teste de API (Postman, Insomnia, etc.)

---

## ⚙️ Configuração do Banco de Dados
1. Crie um banco de dados no SQL Server:
```sql
CREATE DATABASE MinhaApiDB;
Configure a connection string no arquivo appsettings.json:
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=MinhaApiDB;User Id=sa;Password=SuaSenhaAqui;TrustServerCertificate=True;"
}
Execute as migrações:
dotnet ef database update
🔧 Configuração do Projeto
Clone o repositório:
git clone https://seu-repositorio.git
cd nome-do-projeto
Restaure as dependências:
dotnet restore
Compile o projeto:
dotnet build
▶️ Executando a API
Para rodar a API localmente:

dotnet run
A API estará disponível em:

Swagger UI: http://localhost:7260/
Health Check: http://localhost:7260/health
Health Check UI: http://localhost:7260/health-ui
📌 Endpoints Principais
Landing Page
GET /landingpage/config → Retorna configurações da landing page.
Parceiros
GET /api/partners/logos → Lista logos dos parceiros (filtro por status e ordenação).
POST /api/partners → Adiciona novo parceiro.
Leads
POST /api/leads → Cadastra um novo lead.
LGPD
GET /api/privacy/policy → Retorna política de privacidade.
POST /api/privacy/consent → Registra consentimento.
POST /api/privacy/delete → Solicita exclusão de dados.
🛡️ Segurança
Autenticação via JWT Bearer configurada no Swagger.
Rate Limiting: 5 requisições a cada 10 segundos por IP.
CORS configurado para origens específicas.
📝 Logs
Serilog configurado para console e arquivo (Logs/log-YYYYMMDD.txt).
Logs estruturados com contexto de máquina e thread.
✅ Health Checks
Endpoint /health para status da API.
UI em /health-ui para visualização.
📄 Licença
Este projeto está sob a licença MIT. Consulte o arquivo LICENSE para mais detalhes.


---

## 🔐 Autenticação

A API utiliza **JWT Bearer Token** para autenticação e autorização de endpoints protegidos.

### 📌 Como funciona
1. O cliente obtém um **token JWT** (no momento, o projeto já está preparado para receber tokens, mas o endpoint de login ainda precisa ser implementado).
2. O token JWT deve ser enviado no **header Authorization** em todas as requisições para endpoints protegidos.
3. O Swagger UI já está configurado para aceitar o token via botão **Authorize**.

---

### 📥 Exemplo de uso do token
```http
GET /api/leads HTTP/1.1
Host: localhost:7260
Authorization: Bearer SEU_TOKEN_AQUI

## ⚠️ Códigos de Erro da API

A API utiliza códigos HTTP para indicar o resultado das requisições.  
Segue a lista de códigos utilizados e seus significados:

| Código | Significado | Quando ocorre |
|--------|-------------|---------------|
| **200 OK** | Requisição bem-sucedida | Quando a operação é concluída com sucesso |
| **201 Created** | Recurso criado com sucesso | Ao criar um novo recurso (ex: POST /api/leads) |
| **204 No Content** | Operação bem-sucedida sem retorno | Quando não há conteúdo para retornar |
| **400 Bad Request** | Erro de validação ou dados inválidos | Campos obrigatórios ausentes ou formato incorreto |
| **401 Unauthorized** | Não autenticado | Token JWT ausente ou inválido |
| **403 Forbidden** | Acesso negado | Usuário autenticado, mas sem permissão |
| **404 Not Found** | Recurso não encontrado | ID inexistente ou rota incorreta |
| **409 Conflict** | Conflito de dados | Registro duplicado ou violação de regra de negócio |
| **429 Too Many Requests** | Limite de requisições excedido | Rate Limiting bloqueou o acesso |
| **500 Internal Server Error** | Erro interno | Exceção não tratada no servidor |
| **503 Service Unavailable** | Serviço indisponível | API fora do ar ou dependência indisponível |

---

### 📌 Exemplo de resposta de erro (400 Bad Request)
```json
{
"errors": {
  "Email": ["O email informado não é válido."],
  "Name": ["O nome é obrigatório."]
}
}
📌 Exemplo de resposta de erro (401 Unauthorized)
{
"message": "Token JWT inválido ou ausente."
}
📌 Exemplo de resposta de erro (429 Too Many Requests)
{
"status": 429,
"title": "Too Many Requests",
"detail": "Você excedeu o limite de requisições. Tente novamente mais tarde."
}


---

## 📌 Documentar no Swagger UI
Você pode usar `[ProducesResponseType]` nos controllers para que o Swagger exiba os códigos de erro possíveis.
