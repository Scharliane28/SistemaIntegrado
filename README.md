# Sistema Integrado — Atividades 1, 2 e 3

Projeto único (WinForms + MySQL) reunindo as três atividades em um só executável,
com um menu inicial para acessar cada uma:

1. **Controle de Estoque (Produtos)** — Atividade 1
2. **Gestão de Eventos** — Atividade 2
3. **Chamados de Suporte / Helpdesk** — Atividade 3

Todas as telas conversam com o **mesmo banco MySQL** (`sistema_integrado`),
cada uma usando sua própria tabela (`produtos`, `eventos`, `ChamadosSuporte`).
Não há conflito entre elas.

## Como abrir e rodar

1. Abra o arquivo **`SistemaIntegrado.sln`** no Visual Studio 2022 (ou mais novo).
   - Se não tiver o `.sln`, pode abrir a pasta diretamente — o VS reconhece o `.csproj`.
2. Confirme que o workload **".NET Desktop Development"** está instalado.
3. O pacote NuGet **MySql.Data** já está referenciado no `.csproj` — o Visual Studio
   restaura automaticamente ao abrir o projeto (ou rode `dotnet restore`).
4. Garanta que o **MySQL Server** esteja rodando localmente.
5. Ajuste usuário/senha em `Infra/DatabaseConfig.cs` se necessário:
   ```csharp
   private const string Server   = "localhost";
   private const string Port     = "3306";
   private const string Database = "sistema_integrado";
   private const string User     = "root";
   private const string Password = "";
   ```
6. Rode o projeto (**F5**). Na primeira execução:
   - O banco `sistema_integrado` é criado automaticamente (se ainda não existir).
   - Cada tela cria sua própria tabela automaticamente (`CREATE TABLE IF NOT EXISTS`).
   - Cada tela popula alguns registros de exemplo na primeira vez que abre (se a tabela estiver vazia).
7. Abre o **Menu Principal** com os 3 botões — clique em qualquer um para abrir a tela correspondente.

## Estrutura do projeto

```
SistemaIntegrado/
├── SistemaIntegrado.sln
├── SistemaIntegrado.csproj
├── Program.cs                  (ponto de entrada, cria o banco se necessário)
├── FormMenu.cs                 (menu principal — abre as 3 telas)
│
├── Infra/
│   └── DatabaseConfig.cs       (conexão MySQL compartilhada pelas 3 atividades)
│
├── Produtos/                   (Atividade 1 — Controle de Estoque)
│   ├── Produto.cs
│   ├── ProdutoDAO.cs
│   ├── ProdutoSeed.cs
│   ├── FormProdutos.cs
│   ├── FormProdutos.Designer.cs
│   └── FormProdutos.Visual.cs
│
├── Eventos/                    (Atividade 2 — Gestão de Eventos)
│   ├── Evento.cs
│   ├── EventoDAO.cs
│   ├── EventoSeed.cs
│   ├── FormEventos.cs
│   └── FormEventos.Designer.cs
│
└── Chamados/                   (Atividade 3 — Chamados de Suporte)
    ├── Chamado.cs
    ├── ChamadoDAO.cs
    ├── ChamadoSeed.cs
    └── FormChamados.cs
```

## O que mudou em relação aos projetos originais

- Os três projetos originais (`trabalhando_list`, `gestao_eventos1` e a solução da
  Atividade 3) foram unificados em **um único `.csproj`**, cada atividade isolada
  em sua própria pasta/namespace (`SistemaIntegrado.Produtos`, `SistemaIntegrado.Eventos`,
  `SistemaIntegrado.Chamados`), evitando qualquer conflito de nomes.
- A configuração de conexão (`DatabaseConfig`), que existia duplicada nos dois
  primeiros projetos, foi centralizada em `Infra/DatabaseConfig.cs` e passou a
  criar o banco automaticamente na primeira execução.
- `Form1` (Produtos) foi renomeado para `FormProdutos` e `FRM_1` (Eventos) para
  `FormEventos`, para evitar nomes genéricos conflitantes e deixar claro qual
  tela é qual.
- A Atividade 3 (Chamados) ganhou criação automática de tabela e dados de exemplo
  (`ChamadoSeed`), no mesmo padrão das outras duas, e sua tela foi adaptada ao
  layout visual (cores, cabeçalho) usado nas telas de Produtos e Eventos.
- Foi criado o `FormMenu`, novo ponto de entrada visual do sistema, com botões
  para abrir cada atividade.

## Funcionalidades por tela

Todas seguem o mesmo padrão: **Inserir / Consultar / Alterar / Excluir**, filtros
rápidos, campo de pesquisa e uma `ListView` em modo `OwnerDraw` com cores
semânticas.

| Tela      | Cores da lista                                                                 |
|-----------|---------------------------------------------------------------------------------|
| Produtos  | Amarelo = estoque crítico (≤ 5 un.); verde/vermelho no status Ativo/Inativo    |
| Eventos   | Cinza + tachado = evento já ocorrido; badge colorido por prioridade            |
| Chamados  | Vermelho = Aberto (urgente); laranja = Em Atendimento; verde = Resolvido       |
