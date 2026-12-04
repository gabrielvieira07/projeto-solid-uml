# ProjetoSOLID – Sistema de Gerenciamento de Produtos e Compras

Aplicação em **C# (.NET 8)** desenvolvida com **arquitetura MVC**, princípios **SOLID**, persistência relacional em **SQLite** (com relacionamento **muitos para muitos — n:n**), **testes automatizados (xUnit)** e **CI/CD no GitHub Actions**.

## Integrantes – Grupo 2 (ETEC Prof. Elias Miguel Junior)
- Gabriel Pedroso de Goes Vieira
- Caio Fichel
- Mateus Dalmarco
- Henrique Miwa

## Funcionalidades
- **CRUD de Produtos:** Cadastro, listagem, busca por ID, atualização e exclusão (com bloqueio de exclusão caso o produto esteja vinculado a uma compra).
- **CRUD de Compras ($n:n$):** Registro de compras com múltiplos produtos, consolidação automática de quantidades para produtos repetidos, preservação do preço histórico (`PrecoUnitario`) e exclusão em cascata dos itens.

## Como executar
```bash
# Executar aplicação (SQLite)
dotnet run --project ProjetoSOLID

# Executar aplicação em memória
dotnet run --project ProjetoSOLID -- --memoria

# Executar testes automatizados
dotnet test ProjetoSOLID.slnx
```

## Arquitetura (MVC) e SOLID
| Camada | Pasta | Conteúdo |
|---|---|---|
| Model | `ProjetoSOLID/model/` | `Produto`, `Compra`, `ItemCompra`, `DadosCompra` |
| View | `ProjetoSOLID/view/` | Interfaces segregadas (ISP) e implementações de console |
| Controller | `ProjetoSOLID/controller/` | `ProdutoController`, `CompraController`, `MenuController`, `OpcaoMenu` |
| Dados | `ProjetoSOLID/dados/` | `IRepository<T>`, `IConexaoFactory`, implementações SQLite e em memória |
| Testes | `ProjetoSOLID.Tests/` | `DominioTests.cs`, `RepositorioSqliteTests.cs` |
| Documentação | `docs/` | Diagramas UML (`diagrama_casos_uso.puml`, `diagrama_classes.puml`) |
