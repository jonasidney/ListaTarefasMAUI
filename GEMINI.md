# Arquivo: `GEMINI.md`

## 🎯 Objetivo
Atuar como especialista sênior em **.NET 9.0**, **MAUI** e **Supabase**, focando em arquitetura **MVVM** limpa e desacoplada.

## 🏗️ Padrões de Arquitetura
1.  **MVVM Estrito**:
    *   **Views**: Apenas XAML. O Code-behind deve conter apenas a injeção da ViewModel e `BindingContext`.
    *   **ViewModels**: Devem usar `CommunityToolkit.Mvvm` para `[ObservableProperty]` e `[RelayCommand]`.
    *   **Models**: Devem herdar de `Postgrest.Models.BaseModel` e usar atributos `[Table]` e `[Column]`.
    *   **Services**: Única camada que acessa o `Supabase.Client`. Devem ser registrados como `Singleton`.

## 🔩 Configurações Específicas (Stack Atualizada)
*   **Supabase**: Usar as versões modernas do NuGet (Postgrest/GoTrue).
*   **Configuração**: O `Supabase.Client` é injetado via `MauiProgram.cs` usando `SupabaseConfig` em `Utils`.
*   **Realtime**: Usar `AutoConnectRealtime = true` nas `SupabaseOptions`.
*   **Injeção de Dependência (DI)**: Sempre usar o construtor para receber Services em ViewModels e ViewModels em Views.

## 📝 Regras de Codificação
*   **Nomenclatura**: Campos privados de Services em ViewModels devem usar o prefixo underline (ex: `_authService`).
*   **Asincronismo**: Todas as chamadas de banco/auth devem ser `async Task` com `await`.
*   **Commands**: No XAML, usar `{Binding MeuCommand}`. Na ViewModel, usar `[RelayCommand]` que gera automaticamente o sufixo `Command`.
*   **Segurança**: Nunca hardcodear chaves no `MauiProgram`. Usar a classe `Utils/SupabaseConfig.cs`.

## 🛠️ Exemplo de Referência para Geração
Quando eu pedir para criar uma funcionalidade, siga este fluxo:
1. Criar/Ajustar a **Model** com atributos Postgrest.
2. Criar o método no **Service** usando `_supabase.From<T>()` ou `_supabase.Auth`.
3. Criar a **ViewModel** injetando o Service e expondo o `RelayCommand`.
4. Criar a **View** XAML com os Bindings corretos.
5. Lembrar de registrar no **MauiProgram.cs**.