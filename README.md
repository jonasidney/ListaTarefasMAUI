# Lista de Tarefas - MAUI + Supabase

App de gerenciamento de tarefas desenvolvido com **.NET 9.0 (MAUI)**, migrado de persistência local para banco relacional na nuvem usando **Supabase**.

## 🎯 Objetivo

Substituir a persistência local em JSON por **Supabase**, mantendo a funcionalidade atual do app sem alterar a essência do projeto.

## ✨ **Status do Projeto**

| Fase | Descrição | Status |
|------|-----------|--------|
| **1-6** | Setup Supabase, Autenticação, Banco | ❌ Não iniciado |
| **7** | Componentes e UI Reutilizáveis | ✅ **COMPLETO** |
| **8-11** | Integração Backend, Autenticação, Deploy | ❌ Não iniciado |

### Recursos Implementados ✅
- ✅ Modelo `Tarefa.cs` com INotifyPropertyChanged
- ✅ ViewModel com Commands (Add, Delete, Filter, Reorder, MoveUp, MoveDown)
- ✅ **TarefaCardComponent**: Card reutilizável com Drag & Drop (Windows) + Swipe (Android)
- ✅ **DragDropContainer**: Container gerenciador
- ✅ MainPage com CollectionView e binding completo
- ✅ Persistência local via Preferences (JSON)
- ✅ Filtro de busca em tempo real
- ✅ UI elegante com animações (fade-in/out 250ms)
- ✅ Multi-plataforma: Windows + Android compilando ✨

### Funcionalidades Ativas 🎮
- ✅ Adicionar tarefas
- ✅ Marcar como concluída
- ✅ Deletar tarefas
- ✅ Reordenar (Drag no Windows, Swipe + Botões no Android)
- ✅ Filtrar por nome
- ✅ Mudar prioridade
- ✅ Auto-persistência em Preferences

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

---

## ✅ **PROGRESSO ALCANÇADO - FASE 7 (COMPLETA)**

### 📦 Componentes Implementados

#### **1. TarefaCardComponent.xaml(.cs)** ✨
- ✅ Card reutilizável com Frame e BorderColor
- ✅ CheckBox integrado (marca/desmarca tarefa com auto-persistência)
- ✅ Exibe: Nome, Data de Criação, Prioridade
- ✅ Visual feedback: texto cinza + tachado quando concluída
- ✅ **Swipe LEFT**: Revela painel de ações com fade-in (250ms)
- ✅ **Swipe RIGHT**: Oculta painel com fade-out (250ms)
- ✅ **Botões de Ação** (aparecem no swipe):
  - ↑ Mover para Cima (MoveUpCommand)
  - ↓ Mover para Baixo (MoveDownCommand)
  - 🗑 Deletar (DeleteCommand)
- ✅ **Drag & Drop** (Desktop/Windows):
  - DragGestureRecognizer para arrastar cards
  - DropGestureRecognizer para soltar e reordenar
  - Visual feedback: opacidade 0.6 + escala 0.98 ao arrastar
  - Funciona perfeitamente em Windows 10.0.19041.0

#### **2. DragDropContainer.xaml(.cs)** ✨
- ✅ Container Grid para envolver CollectionView
- ✅ Gerenciador de drop visual
- ✅ Binding de DropCommand ao ViewModel
- ✅ Estrutura preparada para futuras expansões

#### **3. MainViewModel.cs - Novos Comandos** ✨
- ✅ `ReordenarTarefasCommand` - Reordena via drag & drop
- ✅ `MoveUpCommand` - Move tarefa para cima
- ✅ `MoveDownCommand` - Move tarefa para baixo
- ✅ Funções de reordenação:
  - `ExecutarReordenarTarefas()` - Swap via índices
  - `ExecutarMoveUp()` - Move para cima com persistência
  - `ExecutarMoveDown()` - Move para baixo com persistência
- ✅ Todas com auto-salvamento em Preferences

#### **4. MainPage.xaml** ✨
- ✅ Integrada com DragDropContainer
- ✅ CollectionView usando TarefaCardComponent
- ✅ Binding de todos os comandos (Delete, MoveUp, MoveDown, Reorder)
- ✅ EmptyView com feedback visual (📝 Lista Vazia)

### 🎨 **Design UI Elegante**

**Estado Repouso (Mobile)**:
```
┌─────────────────────────┐
│ ☑ Tarefa importante    │
│   Criado em: 05/03...  │
│   Prio: Alta           │
└─────────────────────────┘
```

**Após Swipe LEFT (Mobile)**:
```
┌──────────────────────────────────────┐
│ ☑ Tarefa importante  │ ↑  ↓  🗑    │
│   Criado em: 05/03...│  (botões)     │
└──────────────────────────────────────┘
        (fade-in 250ms)
```

**Desktop (Windows)**:
- Botões nunca aparecem na tela
- Drag & Drop é o método principal de reordenação
- Completamente funcional e intuitivo

### 📱 **Compatibilidade Multi-Plataforma**

| Plataforma | Status | Funcionalidade |
|------------|--------|----------------|
| **Windows 10.0.19041.0** | ✅ | Drag & Drop nativo, visual perfeito |
| **Android (Emulador)** | ✅ | Swipe LEFT/RIGHT, botões animados |
| **iOS** | ✅* | Esperado funcionar (não testado) |
| **macOS Catalyst** | ✅* | Drag & Drop + Swipe (esperado) |

*Não testado, mas implementação segue padrões MAUI cross-platform

### 🔧 **Funcionalidades Implementadas**

| Funcionalidade | Windows | Android | Status |
|---|---|---|---|
| Adicionar Tarefa | ✅ | ✅ | Completo |
| Marcar Concluída | ✅ | ✅ | Completo |
| Filtrar por Nome | ✅ | ✅ | Completo |
| Alterar Prioridade | ✅ | ✅ | Completo |
| Deletar Tarefa | ✅ | ✅ | Completo |
| Reordenar via Drag & Drop | ✅ | ❌* | Desktop only |
| Reordenar via Botões (Swipe) | ✅ | ✅ | Mobile-first |
| Persistência Local (JSON) | ✅ | ✅ | Completo |

*Android prioriza Swipe (mais elegante) sobre Drag & Drop

### 📊 **Código Estatísticas**

- **TarefaCardComponent.xaml**: ~130 linhas (UI + Swipe)
- **TarefaCardComponent.xaml.cs**: ~150 linhas (Drag, Drop, Swipe, Animations)
- **DragDropContainer.xaml**: ~9 linhas (minimalista)
- **DragDropContainer.xaml.cs**: ~23 linhas (container simples)
- **MainViewModel.cs**: +3 novos comandos, +3 métodos privados (+100 linhas)
- **Linhas Totais Adicionadas**: ~450 linhas de código

### 🐛 **Correções Durante Desenvolvimento**

1. ❌ Primeiro Drag & Drop não funcionava no Android
   - ✅ Solução: Implementar Swipe Gestures como alternativa elegante

2. ❌ Botões ↑↓🗑 ficaram deselegantes (sempre visíveis)
   - ✅ Solução: Mover para painel oculto, revelar por Swipe

3. ❌ Múltiplos cliques simultaneamente causavam erros
   - ✅ Solução: Commands com validações nulas

### 🎯 **Próximas Fases**

- **Fase 8**: Integração com Supabase (CRUD + Auth)
- **Fase 9-10**: Autenticação + Login Pages
- **Fase 11**: Persistência via Postgrest

---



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
