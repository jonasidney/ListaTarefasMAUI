# GEMINI.md

## Objetivo
Guiar alteracoes no projeto `Ex07` com foco em .NET MAUI, experiencia mobile first e evolucao da arquitetura para SQLite local e sincronizacao futura com Supabase.

## Estado de referencia

- O app hoje usa persistencia local.
- A UX e centrada em mobile first.
- O curto prazo e consolidar SQLite como camada local.
- O medio prazo e adicionar sincronizacao com Supabase sem perder o funcionamento offline.

## Padrões principais

1. MVVM deve ser preservado.
- Views devem permanecer leves e focadas em XAML.
- Code-behind so pode coordenar eventos visuais e BindingContext.
- Regras de negocio devem ficar em ViewModels, Services ou Repositories.

2. Persistencia deve ser isolada.
- A UI nao deve conhecer detalhes de SQLite ou de futura sincronizacao.
- O acesso a dados deve passar por interfaces ou repositores claros.
- O desenho precisa facilitar troca de origem de dados sem refatoracao ampla.

3. Mobile first e a referencia de UX.
- Priorizar legibilidade, toque facil, hierarquia visual e uso confortavel do teclado.
- Quando houver conflito entre densidade e usabilidade, escolher usabilidade mobile.
- Popup, lista e acoes rapidas devem ser testados em tela pequena.

4. Supabase e fase futura.
- Nao tratar Supabase como armazenamento principal atual.
- Quando a sincronizacao entrar, ela deve atuar sobre a base local SQLite.
- A camada remota deve ser pensada como sincronizacao, nao como dependencia obrigatoria para uso basico.

## Regras de implementacao

- Preferir componentes reutilizaveis em `Components/`.
- Manter nomes de ViewModels e Commands consistentes com a acao que executam.
- Evitar lancaamento de logica de banco para views.
- Preservar compatibilidade com Android, que e a plataforma mais sensivel para a UX atual.
- Ao mexer em popup ou teclado, revisar foco, altura util, rolagem e espaco seguro.

## Fluxo recomendado para novas features

1. Ajustar ou criar o modelo de dominio.
2. Definir a interface de acesso a dados.
3. Implementar a persistencia local.
4. Expor comandos e estados na ViewModel.
5. Conectar a View XAML com bindings simples e previsiveis.
6. Planejar desde ja o impacto na futura sincronizacao com Supabase.

## Diretrizes de manutencao

- Nao reintroduzir premissas de Supabase como stack atual.
- Documentacao e codigo devem refletir o estado real do projeto, nao o plano antigo.
- Se surgir divergencia entre README, GEMINI e codigo, o codigo atual e a fonte de verdade para o estado presente.
