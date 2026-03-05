# Lista de Tarefas - MAUI + Supabase

App de gerenciamento de tarefas desenvolvido com **.NET 9.0 (MAUI)**, migrado de persistência local para banco relacional na nuvem usando **Supabase**.

## 🎯 Objetivo

Substituir a persistência local em JSON por **Supabase**, mantendo a funcionalidade atual do app sem alterar a essência do projeto.

## 🏗️ Arquitetura

### Stack Tecnológico

- **Frontend**: .NET 9.0 MAUI (Android, iOS, macOS, Windows)
- **Backend**: Supabase (Firebase alternativo, PostgreSQL serverless)
- **Banco de Dados**: PostgreSQL
- **Persistência**: Supabase Postgrest (em vez de JSON local)

### Por que Supabase?

- ✅ Sem DevOps — serverless, auto-scaling
- ✅ Free tier generoso para MVP
- ✅ Integração simples com MAUI via Postgrest
- ✅ Sem infraestrutura Docker/Nginx

## 📋 Plano de Implementação

### **Fase 1: Setup Supabase Manual**

1. Criar projeto em [supabase.com](https://supabase.com)
2. Obter `URL` e `ANON_KEY` do projeto
3. Criar tabela `tasks` no Supabase com colunas mapeadas aos atributos do modelo `Tarefa.cs`:
   - `id` (UUID, PK)
   - `user_id` (UUID, FK → auth.users)
   - `nome` (TEXT) → mapeia `Tarefa.Nome`
   - `concluida` (BOOLEAN) → mapeia `Tarefa.Concluida`
   - `prioridade` (VARCHAR) → mapeia `Tarefa.Prioridade`
   - `data_criacao` (TIMESTAMP) → mapeia `Tarefa.DataCriacao`
   - `data_conclusao` (TIMESTAMP, nullable) → mapeia `Tarefa.DataConclusao`

4. Habilitar autenticação Email/Senha em **Auth → Providers → Email**
5. Desabilitar **Confirm email** (AllowUnconfirmedUserSessions = true) para MVP rápido

### **Fase 2: Instalar NuGet Package**

```bash
dotnet add package Supabase --version 1.1.2
```

### **Fase 3: Criar `Services/SupabaseService.cs`**

- Gerenciar cliente Supabase
- Métodos de autenticação: `SignUp()`, `SignIn()`, `SignOut()`, `GetCurrentUserId()`
- Métodos CRUD: `GetTarefas()`, `AdicionarTarefa()`, `AtualizarTarefa()`, `DeletarTarefa()`
- Session persistence (salvar/carregar token em cache local)
- Usar Postgrest API para operações simples

### **Fase 4: Criar `Views/LoginPage.xaml(.cs)`**

- Email + Senha (EntryField com IsPassword)
- Botão "Entrar"
- Link "Criar Conta" (navega para RegisterPage)
- Mostrar erros (credenciais inválidas, conexão)
- Padrão visual nativo MAUI, GridLayout

### **Fase 5: Criar `Views/RegisterPage.xaml(.cs)`**

- Nome + Email + Senha + Confirmar Senha (EntryFields)
- Botão "Cadastrar"
- Botão "Voltar" (retorna para LoginPage)
- Validações básicas (email válido, senhas iguais)
- Padrão visual nativo MAUI, GridLayout

### **Fase 6: Adicionar atributos no modelo `Tarefa.cs`**

- Adicionar `Id` (Guid) como identificador único
- Adicionar `UserId` (Guid) para isolamento por usuário
- Adicionar atributos Postgrest (`[Table]`, `[Column]`, `[PrimaryKey]`)

### **Fase 7: Componentizar MainPage**

**ComponentesVisuais**:
- `TarefaCardComponent.xaml(.cs)` — Card individual da tarefa
  - Exibir: Nome, Prioridade, DataConclusão (se houver)
  - Ações: CheckBox concluída, Swipe para deletar (ou botão)
  - Suporte para Drag & Drop
  
- `DragDropContainer.xaml(.cs)` — Gerenciador de drag and drop
  - Permitir reordenar tarefas
  - Visual feedback ao arrastar (opacidade, escala leve)
  - Suporte a prioridades (opcional: arrastar muda prioridade)
  - Efeitos mínimos, sem animações pesadas

### **Fase 8: Atualizar `MainViewModel.cs`**

- Injetar `ISupabaseService`
- Carregar tarefas apenas do usuário logado (`WHERE user_id = current_user`)
- Renovar lista ao atualizar/deletar/criar
- Suportar drag and drop via comando
- Gerenciar estado de autenticação

### **Fase 9: Atualizar `AppShell.xaml(.cs)`**

- Definir rotas: LoginPage, RegisterPage, MainPage
- Na inicialização: verificar sessão
  - Se autenticado → MainPage
  - Se não autenticado → LoginPage
- Logout disponível na MainPage (via AppBar ou botão)

### **Fase 10: Registrar DI em `MauiProgram.cs`**

- `ISupabaseService` como singleton
- ViewModels injetados
- Pages registradas

### **Fase 11: Validação Manual**

1. Cadastrar novo usuário → validar criação no Supabase Auth
2. Login com credenciais corretas → acesso a MainPage
3. Login com credenciais incorretas → erro exibido
4. Logout → retorna para LoginPage
5. Usuário A cria tarefa → Usuário B não vê
6. Drag and drop funciona
7. Fechar/reabrir app mantém sessão (se não fez logout)

---

### **Considerações Visuais**

- **GridLayout**: Alinhamento preciso de elementos (já padrão no projeto)
- **Componentes**: TarefaCard reutilizável, DragDropContainer para interação
- **Estados**: Preservar lógica de loading, erro, sucesso em MainPage
- **Drag & Drop**: Efeitos visuais mínimos (opacity, small scale change)
- **Autenticação**: Sem confirmação de email, apenas email/senha

## 📁 Estrutura de Dados - Mapeamento Tarefa.cs → Banco

| Atributo (C#) | Tipo | Coluna DB | Tipo DB |
|---------------|------|-----------|---------|
| `Id` | `Guid` | `id` | UUID |
| `UserId` | `Guid` | `user_id` | UUID (FK) |
| `Nome` | `string` | `nome` | TEXT |
| `Concluida` | `bool` | `concluida` | BOOLEAN |
| `Prioridade` | `string` | `prioridade` | VARCHAR |
| `DataCriacao` | `DateTime` | `data_criacao` | TIMESTAMP |
| `DataConclusao` | `DateTime?` | `data_conclusao` | TIMESTAMP (nullable) |

## 📁 Arquivos a Modificar/Criar

| Arquivo | Ação |
|---------|------|
| `Ex07/Models/Tarefa.cs` | Adicionar `Id`, `UserId`, atributos Postgrest |
| `Ex07/ViewModels/MainViewModel.cs` | Trocar JSON por Supabase, gerenciar autenticação |
| `Ex07/MauiProgram.cs` | Registrar `ISupabaseService`, Pages, ViewModels |
| `Ex07/AppShell.xaml(.cs)` | Definir rotas e lógica de navegação/autenticação |
| ✨ **NEW** → `Ex07/Services/SupabaseService.cs` | Auth + CRUD Postgrest |
| ✨ **NEW** → `Ex07/Constants.cs` | URLs e keys Supabase |
| ✨ **NEW** → `Ex07/Views/LoginPage.xaml(.cs)` | Tela de login |
| ✨ **NEW** → `Ex07/Views/RegisterPage.xaml(.cs)` | Tela de cadastro |
| ✨ **NEW** → `Ex07/Views/Components/TarefaCardComponent.xaml(.cs)` | Card individual reutilizável |
| ✨ **NEW** → `Ex07/Views/Components/DragDropContainer.xaml(.cs)` | Gestor de drag & drop |
| ✨ **NEW** → `Ex07/ViewModels/LoginViewModel.cs` | Lógica de autenticação |
| ✨ **NEW** → `Ex07/ViewModels/RegisterViewModel.cs` | Lógica de cadastro |

## 🔐 Decisões Técnicas

| Decisão | Justificativa |
|---------|---------------|
| Postgrest direto | API simples, sem orquestração complicada |
| Auth + RLS | Isolamento por usuário desde o MVP |
| Sem confirmação de email | Cadastro rápido (AllowUnconfirmedUserSessions) |
| Componentização | TarefaCard reutilizável, DragDropContainer isolado |
| GridLayout | Alinhamento preciso, padrão nativo MAUI |
| Drag & Drop com efeitos mínimos | UX agradável sem overhead de performance |
| Session persistence | Token armazenado em cache local entre launches |

## 🚀 Próximos Passos (Futuro)

1. ✨ Confirmação de email obrigatória (produção)
2. ✨ RLS avançadas (compartilhamento de tarefas)
3. ✨ Real-time com Supabase Realtime (sync automático)
4. ✨ Push notifications para tarefas importantes

## 🎯 Escopo Atual

- ✅ Autenticação Email/Senha
- ✅ Cadastro sem confirmação de email
- ✅ Isolamento por usuário (RLS básica)
- ✅ Persistência em Supabase
- ✅ CRUD mantendo funcionamento existente
- ✅ Componentes TarefaCard + DragDropContainer
- ✅ Session persistence entre launches
- ✅ Padrão visual nativo MAUI com GridLayout
- ❌ Compartilhamento de tarefas (futuro)
- ❌ Real-time (futuro)
- ❌ Notificações (futuro)

---

**Status**: 📋 Pronto para Implementação — Autenticação + Persistência + UI Componentizada.
