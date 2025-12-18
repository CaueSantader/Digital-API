# Digital Product API

API REST completa desenvolvida em C# .NET 9.0 para gerenciamento de produtos, implementando Clean Architecture, autenticação JWT e lógicas de negócio robustas.

## 🚀 Tecnologias Utilizadas

- **.NET 9.0** - Framework principal
- **Entity Framework Core 9.0** - ORM para acesso a dados
- **PostgreSQL** - Banco de dados relacional
- **AutoMapper 12.0** - Mapeamento automático de objetos
- **JWT (JSON Web Tokens)** - Autenticação e autorização
- **Swagger/OpenAPI** - Documentação interativa da API

## 📁 Arquitetura do Projeto

```
API.Digital/
├── Api/                           # Camada de apresentação
│   └── Controllers/
│       ├── AuthTokenController.cs      # Autenticação (token)
│       ├── ProductController.cs        # Gerenciamento de produtos
│
├── Application/                   # Camada de aplicação
│   ├── Dtos/
│   │   └── ProductDto/            # DTOs de produtos
│   ├── Interfaces/                # Contratos de serviços
│   ├── Services/                  # Lógica de negócio
│   │   ├── ProductService.cs
│   └──└── TokenService.cs
│
├── Domain/                        # Camada de domínio
│   ├── Entities/

│   │   └── Product.cs  	    # Entidade de Produto
│   ├── Interfaces/                # Contratos de repositórios
│   └── AutoMapper/                # Perfis de mapeamento
│
├── Infrastructure/                # Camada de infraestrutura
│   ├── Database/
│   │   └── AppDbContext.cs        # Contexto do EF Core
│   └── Repositories/              # Implementações de repositórios│
└── 
```

## 🛠️ Funcionalidades

###  Autenticação e Autorização
- ✅ Login com JWT (Token válido por 8 horas)

###  Gerenciamento de Produtos
- ✅ CRUD completo de produtos
- ✅ Listagem de produtos
- ✅ Gerenciamento de preços
- ✅ Gerenciamento de estoque
- ✅ Ativação/desativação de produtos

###  Sistema de Produtos com Lógicas Robustas
- ✅ Criação de produtos com validações automáticas
- ✅ Prevenção de conflitos de preço e quantidade em estoque
- ✅ Atualização de produtos (com restrições)
- ✅ Histórico completo de Todos os produtos

###  Testes Unitários
- ✅ Validação e retorno de produtos
- ✅ Criação de produtos(teste)
- ✅ Exclusão de produtos
- ✅ Atualização de produtos
- ✅ Todos os testes são realizados com "BeginTransaction" não interfere no banco em produção


###  Regras de Negócio Implementadas

#### Cadastro e Consulta de Produtos
- **Novo Produto**: Nome, Descrição de Produto, Preço e Quantidade 
- **Consultar Todos Produtos**: retornar todos os produtos cadastrados no sistemas
- **Consultar Produto Especifico**: consultar um produto especifico
- **Alterar um Produto**: Alterar um produto especifico
- **Excluir um Produto**: Excluir um produto especifico
- **Conflitos**: Validação automática dos produtos, preço sendo maior que zero e quantidade em estoque tambem
- **Restrições**: Não é possível produto fora da regra de negocio principal


##  Como Executar

### Pré-requisitos
- .NET 9.0 SDK
- PostgreSQL 12+
- Git

### Configuração

1. **Clone o repositório**
```bash
git clone <url-do-repositorio>
```

2. **Configure a conexão com o banco de dados**

Edite o arquivo `API.Digital/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Database=postgres;Username=postgres;Password=root"
  },
  "Jwt": {
    "Secret": "sua-chave-secreta-super-segura-com-pelo-menos-32-caracteres-aqui",
    "Issuer": "ReservationAPI",
    "Audience": "ReservationClient",
    "ExpirationHours": 8
  }
}
```

3. **Execute as migrações no Banco de Dados**
```
CREATE TABLE public.es_product (
	"Id" bigserial NOT NULL,
	"Name" varchar(100) NOT NULL,
	"Description" varchar(500) NOT NULL,
	"Price" int4 NOT NULL,
	"StockQuantity" int4 NOT NULL,
	CONSTRAINT es_product_pkey PRIMARY KEY ("Id")
);
```

4. **Execute o projeto**
```bash
dotnet run
```

5. **Acesse o Swagger**
```
https://localhost:5000/swagger
```

##  Endpoints da API

###  Autenticação (`/api/Auth`)

| Método | Endpoint | Descrição | Autenticação |
|--------|----------|-----------|--------------|
| POST | `/api/AuthToken/AuthToken` | Retorna JWT | Não |

###  Produtos (`/api/Product`)

| Método | Endpoint | Descrição | Autenticação |
|--------|----------|-----------|--------------|
| GET | `/api/Product` | Lista todas os produtos | Sim |
| GET | `/api/Product/{id}` | Busca produto por ID | Sim |
| POST | `/api/Product` | Cria novo produto | Sim |
| PUT | `/api/Product/{id}` | Atualiza produto | Sim |
| DELETE | `/api/Product/{id}` | Remove produto | Sim |



##  Exemplos de Uso

### 1. Registrar Um token
```json
GET /api/AuthToken/AuthToken
**Resposta:**
{eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJuYW1laWQiOiIxMjMiLCJ1bmlxdWVfbmFtZSI6IlVzdcOhcmlvIFRlc3RlIiwiZW1haWwiOiJ0ZXN0ZUBlbWFpbC5jb20iLCJyb2xlIjoiVXNlciIsImN1c3RvbV9jbGFpbSI6InZhbG9yX2N1c3RvbWl6YWRvIiwibmJmIjoxNzY2MDY0MjE5LCJleHAiOjE3NjYwOTMwMTksImlhdCI6MTc2NjA2NDIxOSwiaXNzIjoiUmVzZXJ2YXRpb25BUEkiLCJhdWQiOiJSZXNlcnZhdGlvbkNsaWVudCJ9.n7FNZinzILyeT3mW0V7bbwJm7O2USFo0llKPWu_lqHk}
```

### 2. Criar Produto
```json
POST /api/Product
Authorization: Bearer {token}
{
  "name": "Sabonete L",
  "description": "Sabonete L Uva",
  "price": 5,
  "stockQuantity": 10
}

**Resposta**
{
  "id": 18,
  "name": "Sabonete L",
  "description": "Sabonete L Uva",
  "price": 5,
  "stockQuantity": 10
}
```

### 4. Buscar Produto{ID}
```json
GET /api/Product/
Authorization: Bearer {token}
```

### 5. Alterar Produto
```json
PUT /api/Product/{id}
Authorization: Bearer {token}
{
  "name": "Sabonete Liquido 2"
}
```

### 5. Excluir Produto
```json
DELETE /api/Product/{id}
Authorization: Bearer {token}
```

## 🔧 Padrões e Princípios Implementados

### Padrões de Design
- **Repository Pattern** - Abstração completa do acesso a dados
- **Dependency Injection** - Inversão de controle total
- **DTO Pattern** - Transferência segura de dados entre camadas
- **Clean Architecture** - Separação clara de responsabilidades
- **Primary Constructors** - Sintaxe moderna do C# 12
- **CQRS Light** - Separação de comandos e consultas nos serviços

### Princípios SOLID

#### S - Single Responsibility Principle
Cada classe tem uma única responsabilidade bem definida:
- `Controllers` - Apenas controlam requisições HTTP
- `Services` - Apenas lógica de negócio
- `Repositories` - Apenas acesso a dados
- `Validators` - Apenas validação de entrada

#### O - Open/Closed Principle
Sistema aberto para extensão, fechado para modificação:
- Interfaces permitem novas implementações sem modificar código existente
- Novos tipos de produtos podem ser adicionados sem alterar a estrutura

#### L - Liskov Substitution Principle
Objetos derivados são substituíveis:
- Polimorfismo aplicado em todas as camadas

#### I - Interface Segregation Principle
Interfaces específicas e focadas:
- `ITokenService`, `IProductService` - interfaces dedicadas
- Nenhuma interface força implementação de métodos desnecessários

#### D - Dependency Inversion Principle
Dependência de abstrações, não implementações:
- Controllers dependem de `IService` (abstração)
- Services dependem de `IRepository` (abstração)
- Configuração via DI no `Program.cs`

##  Segurança


- ✅ Tokens JWT com assinatura HMAC SHA256
- ✅ Validação de claims nos endpoints protegidos
- ✅ Validação de entrada em todas as requisições
- ✅ Proteção contra SQL Injection (EF Core)
- ✅ HTTPS configurável

##  Modelo de Dados

### Product
- `Id` (int) - Chave primária
- `Nome` (string) - Nome completo
- `Description` (string) - Descrição
- `Price` (int) - Preço do produto
- `StockQuantity` (int) - Quantidade em estoque

##  Testando a API

### Com Swagger
1. Acesse `https://localhost:5000/swagger`
3. Execute `/api/AuthToken/AuthToken` para obter o token
4. Clique em "Authorize" e insira: `Bearer {seu-token}`
5. Teste os endpoints protegidos

##  Licença

Este projeto está sob a licença MIT. Veja o arquivo `LICENSE` para mais detalhes.

---

**Desenvolvido por [Cauê Santander](https://www.linkedin.com/in/cau%C3%AA-santander-555ab9129/)**

**Versão:** 1.0.0 - API Digital System  
**Data de Atualização:** Dezembro 2025
