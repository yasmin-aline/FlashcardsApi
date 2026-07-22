# Flashcards API

API REST em ASP.NET Core para estudo de vocabulário de inglês usando repetição espaçada, baseada na Curva do Esquecimento de Hermann Ebbinghaus. Projeto pessoal de estudo, construído também como reforço prático de C# e .NET.

## Funcionalidades

- Cadastro de flashcards com palavra, tradução e categoria (categorias livres, definidas pelo usuário)
- Algoritmo de repetição espaçada com três estágios (1, 7 e 30 dias), avançando ou reiniciando conforme o desempenho na revisão
- Listagem dos cards pendentes de revisão no dia
- Métricas de progresso semanal por categoria, com meta configurável
- Geração automática de relatório periódico, integrado via Google Apps Script, que cria uma pasta datada no Google Drive com o documento de progresso
- Interface web simples (HTML/CSS/JS puro) servida pela própria API, com estética pixel art

## Stack

- **Backend**: ASP.NET Core
- **ORM**: Entity Framework Core
- **Banco de dados**: SQL Server (LocalDB para desenvolvimento local)
- **Frontend**: HTML, CSS e JavaScript puro (sem framework)
- **Integração externa**: Google Apps Script (geração de relatório no Google Drive)

## Arquitetura

Projeto organizado em camadas simples, no estilo MVC direto (Controllers, Models, Services, Data), sem overengineering, priorizando clareza:

```
FlashcardsApi/
  Controllers/    -> endpoints da API
  Models/         -> entidades (Flashcard)
  Data/           -> DbContext e configuração do EF Core
  Services/       -> lógica de negócio (cálculo da repetição espaçada)
  wwwroot/        -> frontend estático
```

## Como rodar localmente

Pré-requisitos: .NET SDK, SQL Server LocalDB.

```bash
git clone <url-do-repositorio>
cd FlashcardsApi
dotnet restore
dotnet ef database update
dotnet user-secrets set "GoogleScriptUrl" "<sua-url-do-apps-script>"
dotnet run
```

A aplicação sobe em `https://localhost:7257` (a porta pode variar, confira no console ao rodar).

O envio de relatório para o Google Drive depende de um Google Apps Script próprio, implantado como Web App. O valor de `GoogleScriptUrl` é sensível e não fica versionado no repositório, é configurado localmente via [User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets).

## Endpoints principais

| Método | Rota | Descrição |
|---|---|---|
| `POST` | `/flashcards` | Cria um novo flashcard |
| `GET` | `/flashcards` | Lista todos os flashcards |
| `GET` | `/flashcards/hoje` | Lista os flashcards pendentes de revisão hoje |
| `POST` | `/flashcards/{id}/revisar` | Registra o resultado de uma revisão e recalcula o próximo intervalo |
| `POST` | `/flashcards/relatorio` | Gera e envia o relatório de progresso para o Google Drive |

## Motivação

Projeto construído para consolidar prática de C#/.NET, ao mesmo tempo em que resolve um problema real de estudo de vocabulário técnico e geral em inglês.