namespace Ex07.Services;

/// <summary>
/// Service para implementar debounce em operações assíncronas.
/// </summary>
public class DebounceService
{
    private CancellationTokenSource? _cts;
    private readonly int _delayMilliseconds;

    public DebounceService(int delayMilliseconds = 300)
    {
        _delayMilliseconds = delayMilliseconds;
    }

    /// <summary>
    /// Executa uma ação após um delay, cancelando qualquer execução anterior.
    /// </summary>
    public async Task ExecuteAsync(Func<Task> action)
    {
        // Cancela execução anterior
        _cts?.Cancel();
        _cts?.Dispose();

        _cts = new CancellationTokenSource();
        var token = _cts.Token;

        try
        {
            // Aguarda o delay
            await Task.Delay(_delayMilliseconds, token);

            // Se não foi cancelado, executa a ação
            if (!token.IsCancellationRequested)
            {
                await action();
            }
        }
        catch (OperationCanceledException)
        {
            // Operação foi cancelada, nada a fazer
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erro no debounce: {ex.Message}");
        }
    }

    /// <summary>
    /// Executa uma ação síncrona após um delay, cancelando qualquer execução anterior.
    /// </summary>
    public void Execute(Action action)
    {
        // Cancela execução anterior
        _cts?.Cancel();
        _cts?.Dispose();

        _cts = new CancellationTokenSource();
        var token = _cts.Token;

        _ = Task.Delay(_delayMilliseconds, token).ContinueWith(_ =>
        {
            if (!token.IsCancellationRequested)
            {
                try
                {
                    action();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Erro no debounce: {ex.Message}");
                }
            }
        });
    }
}
