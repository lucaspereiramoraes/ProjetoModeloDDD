# ProjetoModeloDDD

Aplicação web desenvolvida em **ASP.NET Core MVC (.NET 8)** seguindo os princípios de **DDD (Domain-Driven Design)**, com **Entity Framework Core**, **SQLite** e **AutoMapper**.

---

## Arquitetura do Projeto

A solução (`ProjetoModeloDDD.sln`) está organizada em camadas dentro de `src/`:

```text
src/
├── ProjetoModeloDDD.Presentation/        # Camada Web MVC (Controllers, ViewModels, Views, AutoMapper, Program.cs)
├── ProjetoModeloDDD.Application/         # Camada de Aplicação (AppServices e interfaces)
├── ProjetoModeloDDD.Domain/              # Núcleo do Domínio (Entities, Services e Interfaces)
├── ProjetoModeloDDD.Infra.Data/          # Persistência (DbContext, EntityConfig, Migrations, Repositories)
├── ProjetoModeloDDD.Infra.CrossCutting/  # Camada CrossCutting (IoC / utilitários transversais)
└── ProjetoModeloDDD.Services/            # Camada de Serviços auxiliares
```

### Fluxo de Dependências
* **`Domain`**: Camada central, sem dependência de outras camadas. Contém as entidades (`Cliente`, `Produto`), interfaces (`IRepository`, `IService`) e regras de negócio (como `ClienteEspecial`).
* **`Infra.Data`**: Referencia `Domain`. Implementa os repositórios (`RepositoryBase`, `ClienteRepository`, `ProdutoRepository`), mapeamentos Fluent API (`EntityConfig`) e o contexto `ProjetoModeloContext`.
* **`Application`**: Referencia `Domain`. Faz a ponte entre `Presentation` e `Domain` usando interfaces de serviço (`AppServiceBase`, `ClienteAppService`, `ProdutoAppService`).
* **`Presentation`**: Camada MVC. Usa `ViewModels` com `DataAnnotations`, `AutoMapper` para conversão entre Entidades e ViewModels, e Injeção de Dependência nativa no `Program.cs`.

---

## Tecnologias Utilizadas

* **.NET 8.0** (ASP.NET Core MVC)
* **Entity Framework Core 8.0** (`Microsoft.EntityFrameworkCore.Sqlite` e `Microsoft.EntityFrameworkCore.Design`)
* **SQLite** (banco local em `src/ProjetoModeloDDD.Presentation/ProjetoModeloDb.db`)
* **AutoMapper 17.0.0** (com perfis `DomainToViewModelMappingProfile` e `ViewModelToDomainMappingProfile`)
* **Bootstrap 5** e **jQuery Validation** (validação client-side nos formulários)

---

## Funcionalidades Implementadas

* **Clientes (`/Clientes`)**
  * CRUD completo (Listagem, Cadastro, Edição, Detalhes e Exclusão).
  * Preenchimento automático e imutável de `DataCadastro` via override de `SaveChanges` / `SaveChangesAsync` no `ProjetoModeloContext`.
  * **Clientes Especiais (`/Clientes/Especiais`)**: Filtra clientes ativos (`Ativo == true`) cadastrados há 5 anos ou mais.
* **Produtos (`/Produtos`)**
  * CRUD completo vinculado a um `Cliente` (`ClienteId` com carregamento via `.Include(p => p.Cliente)`).

---

## Como Executar

### 1. Restaurar dependências e compilar
```bash
dotnet restore
dotnet build
```

### 2. Executar a aplicação
```bash
dotnet run --project src/ProjetoModeloDDD.Presentation
```

As migrações pendentes do SQLite são aplicadas automaticamente ao iniciar (`context.Database.Migrate()`).

Acesse no navegador:
* **HTTP:** `http://localhost:5021`
* **HTTPS:** `https://localhost:7289`

---

## Comandos Úteis

### Entity Framework Core (Migrations)
```bash
# Restaurar ferramenta local dotnet-ef
dotnet tool restore

# Criar uma nova migration
dotnet ef migrations add NomeDaMigration --project src/ProjetoModeloDDD.Infra.Data --startup-project src/ProjetoModeloDDD.Presentation

# Aplicar migrations manualmente ao banco SQLite
dotnet ef database update --project src/ProjetoModeloDDD.Infra.Data --startup-project src/ProjetoModeloDDD.Presentation
```

### Inspecionar o Banco SQLite via Terminal (macOS/Linux)
```bash
# Listar tabelas
sqlite3 src/ProjetoModeloDDD.Presentation/ProjetoModeloDb.db ".tables"

# Ver estrutura das tabelas
sqlite3 src/ProjetoModeloDDD.Presentation/ProjetoModeloDb.db ".schema"

# Consultar registros
sqlite3 src/ProjetoModeloDDD.Presentation/ProjetoModeloDb.db "SELECT * FROM Clientes;"
```
