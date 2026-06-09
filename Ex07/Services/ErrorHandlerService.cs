using Ex07.Interfaces;

namespace Ex07.Services;

/// <summary>
/// Serviço centralizado de tratamento de erros.
/// </summary>
public class ErrorHandlerService : IErrorHandler
{
    private readonly IDispatcher _dispatcher;

    public ErrorHandlerService(IDispatcher dispatcher)
    {
        _dispatcher = dispatcher ?? throw new ArgumentNullException(nameof(dispatcher));
    }

    public async Task ShowErrorAsync(string title, string message)
    {
        await _dispatcher.DispatchAsync(async () =>
        {
            if (Application.Current?.Windows.Count > 0)
            {
                var mainPage = Application.Current.Windows[0].Page;
                if (mainPage != null)
                {
                    await mainPage.DisplayAlert(title, message, "OK");
                }
            }
        });
    }

    public async Task ShowSuccessAsync(string message)
    {
        await _dispatcher.DispatchAsync(async () =>
        {
            if (Application.Current?.Windows.Count > 0)
            {
                var mainPage = Application.Current.Windows[0].Page;
                if (mainPage != null)
                {
                    await mainPage.DisplayAlert("Sucesso", message, "OK");
                }
            }
        });
    }

    public void LogError(string message, Exception? ex = null)
    {
        string logMessage = ex != null
            ? $"{message}: {ex.Message}\n{ex.StackTrace}"
            : message;

        System.Diagnostics.Debug.WriteLine($"[ERROR] {logMessage}");

#if DEBUG
        if (ex != null)
        {
            System.Diagnostics.Debugger.Break();
        }
#endif
    }
}
