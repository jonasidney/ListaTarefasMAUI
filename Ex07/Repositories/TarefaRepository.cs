using Ex07.Constants;
using Ex07.Interfaces;
using Ex07.Models;
using System.Text.Json;

namespace Ex07.Repositories;

public class TarefaRepository : ITarefaRepository
{
    public async Task<List<Tarefa>> CarregarTarefasAsync()
    {
        return await Task.Run(() =>
        {
            try
            {
                if (!Preferences.Default.ContainsKey(AppConstants.STORAGE_KEY_TASKS))
                {
                    return new List<Tarefa>();
                }

                string json = Preferences.Default.Get(AppConstants.STORAGE_KEY_TASKS, string.Empty);

                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<Tarefa>();
                }

                var tarefas = JsonSerializer.Deserialize<List<Tarefa>>(json);
                return tarefas ?? new List<Tarefa>();
            }
            catch (JsonException ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao desserializar tarefas: {ex.Message}");
                return new List<Tarefa>();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao carregar tarefas: {ex.Message}");
                return new List<Tarefa>();
            }
        });
    }

    public async Task SalvarTarefasAsync(List<Tarefa> tarefas)
    {
        await Task.Run(() =>
        {
            try
            {
                string json = JsonSerializer.Serialize(tarefas);
                Preferences.Default.Set(AppConstants.STORAGE_KEY_TASKS, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Erro ao salvar tarefas: {ex.Message}");
                throw;
            }
        });
    }
}
