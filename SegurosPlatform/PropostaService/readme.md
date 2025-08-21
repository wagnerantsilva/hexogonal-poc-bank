# 🏦 PropostaService

Serviço responsável pela gestão de propostas na plataforma SegurosPlatform. Desenvolvido em .NET com Entity Framework Core e SQL Server.

---

## 🚀 Requisitos

- [.NET SDK 8.0](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/)
- [SQL Server (via Docker)](https://hub.docker.com/_/microsoft-mssql-server)
- [EF Core CLI](https://learn.microsoft.com/en-us/ef/core/cli/dotnet)

---

## 📦 Instalação de Pacotes NuGet

Execute os seguintes comandos na raiz do projeto para instalar os pacotes necessários:

```bash
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools

## Subir Container
```bash
docker-compose up -d
docker-compose down

## Parar Containner
```bash

---
## SQL Server [Docker]

## Testar conexão
```bash
sqlcmd -S localhost -U sa -P YourStrong!Passw0rd


## Verificar Logs SQL Server

```bash
docker logs sqlserver

### Query
```sql
SELECT name FROM sys.databases;
GO

---
## Migrations

```bash
dotnet ef database update --project Proposta.Infrastructure --startup-project Proposta.API
