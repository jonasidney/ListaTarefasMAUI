# AGENTS

## Visão geral
- Projeto `.NET MAUI` single-project.
- App focado em gestão de tarefas com criação, edição, conclusão, desfazer e persistência local.
- Arquitetura principal baseada em `MVVM`.

## Stack aplicada
- `.NET 9`
- `MAUI`
- `XAML` para interface
- `C#` para lógica de apresentação e domínio
- `CommunityToolkit.Maui` para recursos de experiência, especialmente `Snackbar`

## Estrutura do projeto
- `Views/` contém páginas principais, como `MainPage`
- `ViewModels/` contém a lógica de estado e interação da UI
- `Models/` contém entidades e objetos de apoio
- `Components/` contém componentes visuais reutilizáveis
- `Services/` contém serviços utilitários
- `Repositories/` contém persistência de dados
- `Interfaces/` define contratos usados por serviços e repositórios
- `Resources/` concentra imagens, fontes, splash e ícones

## Padrões adotados
- `MainPage` atua como host da tela principal e coordena interações visuais específicas.
- `MainViewModel` concentra regras de:
  - criação de tarefa
  - edição de tarefa
  - ordenação por prioridade e data de criação
  - filtro de pesquisa
  - conclusão com atraso e desfazer
- `TarefaEditorPopup` é um componente visual customizado para criar e editar tarefas.
- `TarefaCardComponent` representa cada item da lista.

## Decisões de UX/UI já aplicadas
- Reordenação manual removida.
- Ordenação definida por:
  - prioridade
  - data de criação
- Criação e edição usam o mesmo popup.
- Texto dos cards fica resumido em uma linha.
- Exclusão prioriza gesto lateral (`SwipeView`).
- Feedback de desfazer migrou para `Snackbar` com `CommunityToolkit.Maui`.
- Popup recebeu ajustes visuais com transparência, sombra e layout mais espaçado.

## Persistência e estado
- As tarefas são persistidas via repositório injetado por DI.
- O `ViewModel` assina mudanças das tarefas para manter listas derivadas atualizadas.
- O fluxo de conclusão usa atraso controlado por `CancellationTokenSource`.

## Injeção de dependência
- Registrada em `MauiProgram.cs`.
- Serviços e páginas principais usam `AddSingleton`.

## Diretrizes para mudanças futuras
- Preservar o padrão `MVVM`.
- Preferir mover regra de negócio para `ViewModels/` ou `Services/`.
- Manter componentes visuais reutilizáveis dentro de `Components/`.
- Evitar lógica de domínio em `code-behind`, exceto coordenação estritamente visual.
- Ao introduzir novos feedbacks de UI, preferir recursos da `CommunityToolkit.Maui` quando fizer sentido.

## Observações
- O projeto já possui personalizações visuais além do template padrão do MAUI.
- O popup atual é um componente customizado; blur real de fundo não foi adotado.

## Fluxo de trabalho recomendado
- Antes de alterar layout, revisar `Views/`, `Components/` e bindings do `ViewModel`.
- Antes de mover lógica para UI, verificar se ela pode ficar em `ViewModels/` ou `Services/`.
- Ao alterar feedback visual de ações, preferir componentes mais robustos da `CommunityToolkit.Maui`.
- Ao mexer no popup de tarefa, validar:
  - criação
  - edição
  - seleção de prioridade
  - foco do teclado
  - comportamento em aparelho real

## Comandos úteis

### Build Android Debug
```powershell
dotnet build Ex07.csproj -f net9.0-android -c Debug -p:NuGetAudit=false --ignore-failed-sources
```

### Rodar no emulador Android aberto
```powershell
dotnet build Ex07.csproj -f net9.0-android -t:Run -p:AndroidDeviceId=emulator-5554 -p:NuGetAudit=false --ignore-failed-sources
```

### Gerar APK Debug
```powershell
dotnet build Ex07.csproj -f net9.0-android -c Debug -p:AndroidPackageFormat=apk -p:NuGetAudit=false --ignore-failed-sources
```

### Gerar APK Release
```powershell
dotnet build Ex07.csproj -f net9.0-android -c Release -p:AndroidPackageFormat=apk -p:NuGetAudit=false --ignore-failed-sources
```

### Localizar APKs gerados
```powershell
Get-ChildItem -Recurse -Include *.apk -Path .\bin
```

## Saídas esperadas
- Debug Android:
  - `bin/Debug/net9.0-android/`
- Release Android:
  - `bin/Release/net9.0-android/`
  - `bin/Release/net9.0-android/publish/`

## Componentes relevantes

### Tela principal
- `Views/MainPage.xaml`
- `Views/MainPage.xaml.cs`

### Popup de tarefa
- `Components/TarefaEditorPopup.xaml`
- `Components/TarefaEditorPopup.xaml.cs`

### Card de tarefa
- `Components/TarefaCardComponent.xaml`
- `Components/TarefaCardComponent.xaml.cs`

### Estado e regras
- `ViewModels/MainViewModel.cs`
- `Models/Tarefa.cs`
- `Models/PrioridadeOpcao.cs`

### Configuração da aplicação
- `MauiProgram.cs`
- `App.xaml`
- `AppShell.xaml`
- `Ex07.csproj`

## Convenções deste projeto
- Prioridade:
  - `A` = Alta
  - `M` = Média
  - `B` = Baixa
- Ordenação atual:
  - prioridade primeiro
  - tarefas mais antigas primeiro dentro da mesma prioridade
- Criação e edição compartilham o mesmo popup.
- Exclusão usa gesto lateral do `SwipeView`.
- Conclusão usa atraso com possibilidade de `Desfazer`.

## Cuidados ao editar
- Não reintroduzir reordenação manual.
- Não duplicar ações de exclusão no card se o `SwipeView` já cobrir o fluxo.
- Evitar quebrar bindings com `x:Reference` no popup e nos cards.
- Testar sempre no Android quando mexer em:
  - largura de popup
  - espaçamento interno
  - sobreposição de camadas
  - feedback visual de conclusão

## Histórico de decisões

### Ordenação das tarefas
- **Decisão:** remover reordenação manual por arrastar.
- **Motivação:** a combinação de prioridade + data de criação já define uma ordem clara e reduz ruído visual na interface.

### Hierarquia da lista
- **Decisão:** manter tarefas mais antigas primeiro dentro da mesma prioridade.
- **Motivação:** favorece previsibilidade e evita comportamento inesperado para o usuário.

### Criação e edição
- **Decisão:** unificar criação e edição no mesmo popup.
- **Motivação:** reduz duplicação de interface, melhora consistência e abre espaço maior para textos longos.

### Campo de nova tarefa
- **Decisão:** substituir o fluxo inline por popup de texto amplo.
- **Motivação:** o campo embutido escondia o início de textos longos e comprometia a legibilidade.

### Cards de tarefa
- **Decisão:** limitar o texto principal a uma linha com truncamento.
- **Motivação:** preservar densidade visual da lista e evitar crescimento excessivo da altura dos cards.

### Exclusão de tarefa
- **Decisão:** priorizar exclusão por gesto lateral com `SwipeView`.
- **Motivação:** reduz poluição visual e mantém a ação destrutiva menos dominante na leitura do card.

### Feedback de conclusão
- **Decisão:** usar atraso com opção de desfazer.
- **Motivação:** reduz erros acidentais ao marcar tarefas como concluídas.

### Snackbar para desfazer
- **Decisão:** migrar o feedback de desfazer para `CommunityToolkit.Maui`.
- **Motivação:** obter uma experiência mais nativa, simples de manter e menos frágil do que banners customizados.

### Popup customizado
- **Decisão:** manter `TarefaEditorPopup` como componente próprio.
- **Motivação:** permite maior controle visual sobre largura, transparência, layout e interação de prioridade.

### Glass-like em vez de blur real
- **Decisão:** usar transparência, sombra e camadas translúcidas em vez de blur real.
- **Motivação:** blur nativo cross-platform não faz parte do fluxo padrão do MAUI puro e aumentaria a complexidade.

## Log resumido de alterações aplicadas
- Remoção da reordenação manual por arraste.
- Ordenação consolidada por prioridade e data de criação.
- Ajuste do badge de prioridade para topo do card.
- Compactação do painel principal e refinamento visual do hero.
- Criação de popup reutilizável para nova tarefa e edição.
- Conversão do texto do card para uma linha com truncamento.
- Edição por toque no texto do card.
- Remoção da lixeira redundante do card.
- Correções de foco, confirmação e fechamento do popup.
- Refinos de transparência, largura e espaçamento interno do popup.
- Introdução de `CommunityToolkit.Maui`.
- Migração do fluxo de `Desfazer` para `Snackbar`.
