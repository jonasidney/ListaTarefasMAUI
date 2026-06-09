namespace Ex07.Interfaces;

/// <summary>
/// Interface para centralizar o tratamento de erros na aplicação.
/// </summary>
public interface IErrorHandler
{
    /// <summary>
    /// Exibe um erro para o usuário.
    /// </summary>
    Task ShowErrorAsync(string title, string message);

    /// <summary>
    /// Exibe uma mensagem de sucesso para o usuário.
    /// </summary>
    Task ShowSuccessAsync(string message);

    /// <summary>
    /// Log de erro para debugging.
    /// </summary>
    void LogError(string message, Exception? ex = null);
}
