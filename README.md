# Gerenciador de Tarefas

Um projeto desenvolvido em **.NET 8** com **Entity Framework Core** e **MySQL** para gerenciamento de tarefas.  
A aplicação expõe uma API REST que permite criar, listar, atualizar e excluir tarefas, além de acompanhar o status de cada uma.

## Funcionalidades
- Criar novas tarefas com título, descrição, data e status.
- Atualizar tarefas existentes (ex.: alterar status para *Concluída*).
- Listar todas as tarefas cadastradas.
- Excluir tarefas.
- Documentação automática da API com **Swagger**.

## Tecnologias utilizadas
- **ASP.NET Core 8.0**
- **Entity Framework Core 10.0**
- **Pomelo.EntityFrameworkCore.MySql** (para integração com MySQL)
- **Swagger / Swashbuckle.AspNetCore** (para documentação da API)

## Estrutura básica
- `Models/Tarefa.cs` → Entidade principal da aplicação.
- `Context/OrganizadorContext.cs` → Contexto do banco de dados.
- `Controllers/TarefasController.cs` → Endpoints da API.
- `Migrations/` → Histórico de alterações do banco de dados.

## Como executar
1. Clone o repositório:
   ```bash
   git clone https://github.com/seu-usuario/gerenciador-tarefas.git
   ```