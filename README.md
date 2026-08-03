# ✈️ AgenciaTurismo-CSharp

Sistema web de gerenciamento para uma agência de turismo, desenvolvido como projeto acadêmico da disciplina de Desenvolvimento Web com .NET e Bases de Dados.

## 👤 Autor

- **Murilo Augusto Garmatter Gonsalves**

---

## 🛠️ Tecnologias

- **Linguagem:** C# (.NET 8)
- **Framework:** ASP.NET Core Razor Pages
- **Banco de Dados:** SQLite via Entity Framework Core
- **Autenticação:** Cookie Authentication (ASP.NET Core Identity-style cookie, rota de login dedicada)
- **Migrations:** EF Core Code-First (pasta `/Migrations`)

---

## 📐 Sobre o Projeto

O sistema gerencia pacotes e reservas de uma agência de turismo, com controle de acesso via autenticação por cookie, usuários não autenticados são redirecionados para a tela de login antes de acessar as páginas protegidas.

### Estrutura Principal

- `/Models`: Entidades do domínio (pacotes, reservas, etc.).
- `/Pages`: Interfaces Razor Pages, incluindo o fluxo de login.
- `/Data`: Contexto do Entity Framework Core (`GerenciamentoAgenciaTurismoContext`).
- `/Migrations`: Histórico de migrations do banco SQLite.

---

## 🗃️ Nota sobre o banco de dados

O arquivo `agencia.db` está incluído neste repositório **intencionalmente**, para facilitar a correção do trabalho pelo professor, permitindo rodar o projeto já com dados de exemplo, sem precisar recriar o banco do zero. Em um projeto de produção, esse arquivo ficaria no `.gitignore`.

---

## 💻 Como Rodar

1. Clone o repositório:
   ```
   git clone https://github.com/MuriloGarmatter/AgenciaTurismo-CSharp.git
   ```
2. Acesse a pasta do projeto:
   ```
   cd AgenciaTurismo-CSharp
   ```
3. Restaure as dependências:
   ```
   dotnet restore
   ```
4. Execute a aplicação:
   ```
   dotnet run
   ```
5. Abra o navegador no endereço exibido no terminal (`https://localhost:xxxx`).
