# Escola - Sistema de Professores e Alunos (DDD .NET 8)

Este projeto exemplo implementa os requisitos funcionais fornecidos:
- Lista de professores (página inicial).
- Lista de alunos por professor (página separada).
- Cadastro de professor (somente inclusão).
- Exclusão de aluno via AJAX (sem reload).
- Importação de alunos por arquivo texto no formato: NomeAluno||ValorMensalidade||DataVencimento
- Bloqueio de importação por tempo configurável no appsettings.json (ImportLockSeconds).
- Banco: SQL Server (script create_tables.sql incluído).

Como rodar:
1. Atualize `Escola.Web/appsettings.json` com sua Connection String.
2. Crie a base manualmente via `create_tables.sql`, ou use EF Migrations:
   - dotnet ef migrations add InitialCreate
   - dotnet ef database update
3. Build e execute o projeto `Escola.Web` no Visual Studio 2022.

Observações:
- O arquivo create_tables.sql deve ser executado em um usuário com permissão de criação de BD.