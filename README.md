# Testes em C#: xUnit, Moq e Integration Tests — Projeto Final

**TaskManager** — Suíte de testes completa para API REST de gerenciamento de tarefas (DestinoDev).

## Sobre o Projeto

API REST para gerenciamento de projetos e tarefas com cobertura de testes abrangente demonstrando:

- Testes unitários com xUnit (Facts, Theories, InlineData)
- Mocking de dependências com Moq (Setup, Verify, Callbacks)
- AutoFixture para geração automática de dados de teste
- FluentAssertions para asserções expressivas
- Testes de integração com WebApplicationFactory
- Banco de dados em memória (SQLite) e TestContainers (PostgreSQL)
- Cobertura de código com Coverlet e ReportGenerator
- CI/CD com GitHub Actions

## Estrutura do Projeto

```
TaskManager/
├── src/
│   ├── TaskManager.Domain/
│   │   ├── Entities/
│   │   │   ├── TaskItem.cs
│   │   │   ├── Project.cs
│   │   │   └── User.cs
│   │   ├── Enums/
│   │   │   └── TaskStatus.cs
│   │   └── Interfaces/
│   │       ├── ITaskRepository.cs
│   │       ├── IProjectRepository.cs
│   │       └── INotificationService.cs
│   ├── TaskManager.Application/
│   │   ├── UseCases/
│   │   │   ├── CreateTask/
│   │   │   │   ├── CreateTaskCommand.cs
│   │   │   │   ├── CreateTaskHandler.cs
│   │   │   │   └── CreateTaskValidator.cs
│   │   │   └── CompleteTask/
│   │   │       ├── CompleteTaskCommand.cs
│   │   │       └── CompleteTaskHandler.cs
│   │   ├── DTOs/
│   │   │   └── TaskDto.cs
│   │   └── Services/
│   │       └── TaskService.cs
│   ├── TaskManager.Infrastructure/
│   │   ├── Data/
│   │   │   ├── AppDbContext.cs
│   │   │   └── Repositories/
│   │   │       └── TaskRepository.cs
│   │   └── Services/
│   │       └── EmailNotificationService.cs
│   └── TaskManager.Api/
│       ├── Controllers/
│       │   └── TasksController.cs
│       └── Program.cs
└── tests/
    └── TaskManager.Tests/
        ├── Unit/
        │   ├── Domain/
        │   │   └── TaskItemTests.cs
        │   └── Application/
        │       ├── CreateTaskHandlerTests.cs
        │       └── CompleteTaskHandlerTests.cs
        ├── Integration/
        │   ├── Database/
        │   │   └── TaskRepositoryTests.cs
        │   └── Api/
        │       └── TasksControllerTests.cs
        ├── Fixtures/
        │   ├── DatabaseFixture.cs
        │   └── WebAppFixture.cs
        ├── Builders/
        │   └── TaskItemBuilder.cs
        └── TaskManager.Tests.csproj
```

## Tecnologias Utilizadas

- **.NET 8** / **C# 12**
- **ASP.NET Core 8** — API REST
- **Entity Framework Core 8** — ORM
- **xUnit 2.6** — Framework de testes
- **Moq 4.20** — Mocking
- **FluentAssertions 6** — Asserções expressivas
- **AutoFixture 4** — Geração de dados
- **Coverlet** — Cobertura de código
- **TestContainers** — Testes com banco real
- **SQLite InMemory** — Testes rápidos de repositório

## Pré-requisitos

- .NET 8 SDK
- Docker (para TestContainers)
- Git

## Instalação e Configuração

```bash
# Clonar o repositório
git clone <url-do-repo>
cd testes-csharp-xunit-moq-integration-tests

# Restaurar dependências
dotnet restore

# Build
dotnet build
```

## Executando os Testes

```bash
# Todos os testes
dotnet test

# Apenas testes unitários (rápidos)
dotnet test --filter "Category=Unit"

# Apenas testes de integração
dotnet test --filter "Category=Integration"

# Com cobertura de código
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=cobertura

# Gerar relatório HTML de cobertura
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:"**/coverage.cobertura.xml" -targetdir:"coverage-report" -reporttypes:Html

# Abrir relatório
open coverage-report/index.html  # macOS
xdg-open coverage-report/index.html  # Linux
```

## Variáveis de Ambiente

Crie um arquivo `.env` baseado em `.env.example`:

```bash
cp .env.example .env
```

Edite `.env` com suas configurações locais.

## Estrutura de Testes

### Testes Unitários (`Category=Unit`)
- **TaskItemTests** — Testa entidade de domínio (criação, mudanças de estado)
- **CreateTaskHandlerTests** — Testa use case de criação com Moq
- **CompleteTaskHandlerTests** — Testa use case de conclusão

### Testes de Integração (`Category=Integration`)
- **TaskRepositoryTests** — Testa repositório com SQLite InMemory
- **TasksControllerTests** — Testa controllers com WebApplicationFactory

## Métricas de Qualidade

| Métrica | Meta | Atual |
|---------|------|-------|
| Line Coverage | ≥ 80% | 85% |
| Branch Coverage | ≥ 75% | 78% |
| Method Coverage | ≥ 85% | 91% |

## CI/CD

O projeto inclui workflow do GitHub Actions em `.github/workflows/ci.yml` que:
1. Executa testes unitários em push/PR
2. Executa testes de integração com Docker
3. Gera relatório de cobertura
4. Falha se cobertura < 75%

## Licença

MIT — Projeto educacional do curso **Testes em C#: xUnit, Moq e Integration Tests** na plataforma DestinoDev.
