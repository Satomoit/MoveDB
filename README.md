# 🎬 MoveDB

Projeto desenvolvido na disciplina **Seminários de .NET** na **PUC Minas**, com o objetivo de aplicar conceitos de **desenvolvimento de APIs REST** com **C# e ASP.NET Core (.NET 8)**.

O **MoveDB** é uma API para **cadastro e consulta de filmes**, organizada em camadas (domínio, aplicação, infraestrutura e apresentação) e documentada com **Swagger**.

## 🎯 Funcionalidades

| Método | Rota | O que faz |
|---|---|---|
| `GET` | `/filme` | Lista todos os filmes cadastrados |
| `GET` | `/filme/{nome}` | Busca um filme pelo nome (404 se não existir) |
| `POST` | `/filme` | Cadastra um filme |
| `PUT` | `/filme` | Atualiza um filme (pelo nome) |
| `DELETE` | `/filme` | Remove um filme (pelo nome) |

Cada filme tem título, gênero, sinopse, data de lançamento, diretor e elenco. Os dados ficam **em memória** (somem quando a aplicação é fechada).

## 🗂️ Estrutura

```
MoveDB/
├── Dominio/          → entidades: Filme, Serie, Ator
├── Aplicacao/        → regras de negócio (FilmeService)
├── Infra/            → repositórios em memória (IRepositorio, FilmeRepositorio, SerieRepositorio)
└── Apresentacao/     → controllers da API (FilmeController)
```

## ▶️ Como executar

Pré-requisito: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

```bash
cd MoveDB
dotnet run --launch-profile http
```

Depois abra **http://localhost:5002/swagger** para testar as rotas pelo navegador.
O arquivo `MoveDB.http` tem exemplos de requisições prontas (Visual Studio / VS Code com a extensão REST Client).

## 📚 Aprendizados

- Criação de **APIs RESTful** com ASP.NET Core
- Organização do projeto em **camadas**
- **Injeção de dependência** e ciclo de vida dos serviços
- Uso de **interfaces genéricas** para repositórios
- Documentação de API com **Swagger/OpenAPI**
- Versionamento e documentação no GitHub

## 🚀 Próximos passos

- Endpoints para séries (o `SerieRepositorio` já existe)
- Persistência em banco de dados (ex.: Entity Framework Core + SQLite)
- Consumo de uma API externa de filmes (ex.: TMDB)

## 👥 Contribuição
Projeto desenvolvido por:
- Josiane Bueno

## 📃 Licença  
🄯 Creative Commons BY-NC 4.0:  
- **✅ Pode:** Usar, modificar e compartilhar.  
- **❌ Não pode:** Usar para fins comerciais.  
- **📝 Condição:** Atribuição (crédito opcional).  
