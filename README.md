# Lista de Tarefas - MAUI

Aplicativo de gerenciamento de tarefas construido com .NET MAUI, com foco em uso mobile first e evolucao gradual da arquitetura.

## Visao geral

O projeto hoje esta orientado a uma experiencia local, rapida e confiavel no dispositivo. A base atual usa persistencia local em JSON/Preferences, com interface composta por componentes reutilizaveis e interacoes otimizadas para tela pequena.

## Status atual

- Listagem, criacao, edicao, conclusao e exclusao de tarefas.
- Busca em tempo real.
- Ordenacao por prioridade.
- Componentes reutilizaveis para card e popup de edicao.
- Ajuste de layout para Android, incluindo comportamento melhor com teclado.
- Feedback visual com `Snackbar` e microinteracoes na lista.

## Stack atual

- .NET MAUI
- C# e XAML
- Persistencia local via `Preferences` e JSON
- `CommunityToolkit.Maui` para feedbacks e interacoes de UI

## Estrutura do projeto

- `Views/`: paginas principais da aplicacao.
- `ViewModels/`: estado e regras de apresentacao.
- `Components/`: componentes visuais reutilizaveis.
- `Models/`: entidades do dominio.
- `Repositories/`: persistencia local.
- `Services/`: utilitarios e servicos de apoio.

## Evolucao planejada

O roadmap documental do projeto e:

1. Migrar a base para .NET 10.
2. Trocar a persistencia local atual por SQLite.
3. Priorizar o fluxo mobile first como referencia principal de UX.
4. Depois disso, adicionar uma camada de sincronizacao com Supabase.
5. Evoluir a sincronizacao com mecanismo de merge e resolucao de conflitos.

## Objetivo de longo prazo

A ideia e manter o app util mesmo sem rede, com dados locais como fonte principal de operacao, e depois habilitar sincronizacao com Supabase sem quebrar a experiencia offline.

## Componentes principais

- `TarefaCardComponent`: renderizacao de tarefa e acoes rapidas.
- `TarefaEditorPopup`: criacao e edicao de tarefas.
- `DragDropContainer`: suporte a interacoes de ordenacao onde aplicavel.

## Observacao importante

Este README descreve o estado atual e o caminho de evolucao. Supabase nao e a base corrente do aplicativo hoje; ele faz parte da fase futura de sincronizacao.
