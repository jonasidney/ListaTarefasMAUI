using Ex07.Models;

namespace Ex07.Interfaces;

public interface ITarefaRepository
{
    /// <summary>
    /// Carrega todas as tarefas do armazenamento persistente.
    /// </summary>
    Task<List<Tarefa>> CarregarTarefasAsync();

    /// <summary>
    /// Salva as tarefas no armazenamento persistente.
    /// </summary>
    Task SalvarTarefasAsync(List<Tarefa> tarefas);
}
