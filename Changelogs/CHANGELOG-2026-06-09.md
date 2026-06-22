# Changelog - 2026-06-09

## Resumo
Foram aplicadas melhorias visuais significativas (com foco em experiência mobile/dark theme), refatorações pontuais de limpeza e um ajuste funcional para ordenacao automatica por prioridade das tarefas.

## Melhorias de UI/UX

### Tela principal (`MainPage`)
- Reestruturacao visual da area superior (header, busca, entrada e acao principal).
- Aplicacao de fundo com gradiente para reduzir sensacao de tela escura chapada.
- Criacao de estilos locais para componentes de entrada:
  - `InputContainerStyle`
  - `PrimaryActionButtonStyle`
- Melhorias no `SearchBar`, `Entry` e `Picker`:
  - melhor contraste em dark theme
  - maior area de toque
  - melhor espacamento e hierarquia visual
- Botao principal com:
  - tipografia mais forte
  - raio de borda consistente
  - sombra suave
  - feedback visual em estado pressionado
- Ajustes de responsividade com `OnIdiom` (Phone/Tablet) para padding e tamanhos.
- Empty state da lista refinado com melhor texto de orientacao.

### Card de tarefa (`TarefaCardComponent`)
- Redesenho do card com acabamento mais moderno:
  - cantos arredondados
  - borda e sombra refinadas
  - melhor contraste em tema escuro
- Swipe de exclusao com area dedicada mais clara e rotulo textual (`Excluir`).
- Melhor hierarquia de informacao:
  - titulo
  - status
  - metadados
  - badge de prioridade
- Adicao de microinteracoes:
  - toque para fechar swipe aberto
  - feedback visual ao marcar/desmarcar conclusao
  - feedback durante drag-and-drop

## Melhorias funcionais

### Ordenacao automatica por prioridade
- Implementada regra global de ordenacao:
  - `A` (alta) no topo
  - `M` (media) no meio
  - `B` (baixa) na base
- Ordenacao aplicada automaticamente em:
  - carga inicial de tarefas
  - adicao de nova tarefa
  - filtragem
  - remocao
  - outras atualizacoes da colecao
- Inclusao de metodos de suporte na ViewModel:
  - `ObterPesoPrioridade(...)`
  - `OrdenarTarefasPorPrioridade()`

## Refatoracoes e limpeza
- Remocao de codigo morto em `MainPage.xaml.cs` (campo nao utilizado).
- Remocao de `DropCommand` nao utilizado no `DragDropContainer`.
- Simplificacoes pontuais de codigo-behind e bindings sem impacto negativo de comportamento.

## Arquivos impactados (principalmente)
- `Ex07/Views/MainPage.xaml`
- `Ex07/Views/MainPage.xaml.cs`
- `Ex07/Components/TarefaCardComponent.xaml`
- `Ex07/Components/TarefaCardComponent.xaml.cs`
- `Ex07/Components/DragDropContainer.xaml.cs`
- `Ex07/ViewModels/MainViewModel.cs`
- `Ex07/Resources/Styles/Colors.xaml`

## Observacoes tecnicas
- Persistencia local via `Preferences` foi mantida.
- Ambiente apresentou intermitencia de restore/SSL (`NU1301`) relacionada ao TLS/Schannel local, sem bloqueio para iteracao de UI com artefatos ja gerados.
- Permanecem warnings XAML tipados de binding em comandos no item template (sem erro funcional bloqueante).

## Atualizacao adicional - Painel com abas de status

### Interface
- A lista principal passou a ser exibida em um painel com duas abas:
  - `Pendentes`
  - `Concluidas`
- Foram criadas duas `CollectionView` equivalentes, cada uma com `EmptyView` dedicada.
- A navegacao entre abas foi implementada por botoes com estado visual ativo/inativo.

### Comportamento
- As tarefas agora sao segmentadas automaticamente por status de conclusao:
  - tarefas com `Concluida = false` aparecem na aba `Pendentes`
  - tarefas com `Concluida = true` aparecem na aba `Concluidas`
- Ao marcar/desmarcar uma tarefa, a UI atualiza e a tarefa migra de aba automaticamente.
- O filtro por texto continua aplicado, refletindo o resultado nas duas abas.

### ViewModel
- Substituida a colecao unica `TarefasFiltradas` por:
  - `TarefasPendentesFiltradas`
  - `TarefasConcluidasFiltradas`
- Adicionadas propriedades de estado da aba:
  - `AbaSelecionada`
  - `AbaPendentesSelecionada`
  - `AbaConcluidasSelecionada`
- Adicionado `SelecionarAbaCommand` para alternancia de abas.
- Atualizada a rotina de sincronizacao para persistir e recalcular listas quando propriedades da tarefa mudam.

### Arquivos impactados nesta atualizacao
- `Ex07/Views/MainPage.xaml`
- `Ex07/ViewModels/MainViewModel.cs`


## Atualizacao adicional - Popup de edicao e ajuste de teclado no Android

### Interface
- O popup de criacao/edicao de tarefa foi reposicionado para um comportamento mais proximo de bottom sheet em dispositivos moveis.
- O card principal do popup recebeu refinamentos visuais:
  - borda mais definida
  - cabecalho com alca visual superior
  - melhor hierarquia entre titulo, texto de apoio e acao de cancelar
- A area de escrita foi reorganizada para favorecer digitacao em telas menores, com bloco de editor mais legivel e espacamentos ajustados.
- Os chips de prioridade foram redesenhados com aparencia mais consistente, melhor area de toque e estados visuais mais claros.
- A acao principal deixou de usar apenas icone e passou a usar botao textual `Salvar`, com destaque visual mais evidente.

### Comportamento
- O popup agora calcula altura maxima dinamicamente com base no espaco disponivel na tela.
- A area interna passou a usar rolagem vertical controlada para evitar corte de conteudo em cenarios com pouco espaco util.
- No Android, a janela principal passou a usar `SoftInput.AdjustResize`, permitindo que o teclado redimensione a area visivel sem cobrir o popup/editor.
- A abertura do popup continua focando o editor, agora com layout recalculado antes da interacao inicial.

### Implementacao tecnica
- Foram adicionadas constantes e uma rotina dedicada para recalcular limites visuais do popup conforme altura disponivel.
- O ajuste dinamico passou a ser acionado em abertura e em eventos de redimensionamento do componente.
- A logica de estilo dos chips de prioridade foi expandida para aplicar paletas distintas por prioridade e estado selecionado/nao selecionado.
- Nao houve alteracao de modelos, persistencia local ou contratos publicos da aplicacao.

### Arquivos impactados nesta atualizacao
- `Ex07/Components/TarefaEditorPopup.xaml`
- `Ex07/Components/TarefaEditorPopup.xaml.cs`
- `Ex07/Platforms/Android/MainActivity.cs`
