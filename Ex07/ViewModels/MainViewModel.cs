namespace Ex07.ViewModels;

using Ex07.Models;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Text.Json;
using Microsoft.Maui.Storage;

public class MainViewModel : INotifyPropertyChanged
{
    public ObservableCollection<Tarefa> Tarefas { get; set; }
    public ObservableCollection<Tarefa> TarefasFiltradas { get; set; }

    private string _filtro = string.Empty;
    public string Filtro
    {
        get => _filtro;
        set
        {
            _filtro = value;
            OnPropertyChanged();
            ExecutarFiltrarTarefa();
        }
    }

    private string _novaTarefa = string.Empty;
    public string NovaTarefa
    {
        get => _novaTarefa;
        set
        {
            _novaTarefa = value;
            OnPropertyChanged();
        }
    }

    private string _prioridadeSelecionada = "M";
    public string PrioridadeSelecionada
    {
        get => _prioridadeSelecionada;
        set
        {
            _prioridadeSelecionada = value;
            OnPropertyChanged();
        }
    }

    public ICommand AdicionarTarefaCommand { get; }
    public ICommand FiltrarTarefaCommand { get; }
    public ICommand RemoverTarefaCommand { get; }
    public ICommand ReordenarTarefasCommand { get; }
    public ICommand MoveUpCommand { get; }
    public ICommand MoveDownCommand { get; }

    public MainViewModel()
    {
        Tarefas = new ObservableCollection<Tarefa>();
        TarefasFiltradas = new ObservableCollection<Tarefa>();

        CarregarTarefas();

        AdicionarTarefaCommand = new Command(ExecutarAdicionarTarefa);
        FiltrarTarefaCommand = new Command(ExecutarFiltrarTarefa);
        RemoverTarefaCommand = new Command<Tarefa>(ExecutarRemoverTarefa);
        ReordenarTarefasCommand = new Command<(Tarefa from, Tarefa to)>(ExecutarReordenarTarefas);
        MoveUpCommand = new Command<Tarefa>(ExecutarMoveUp);
        MoveDownCommand = new Command<Tarefa>(ExecutarMoveDown);
    }

    private void ExecutarAdicionarTarefa()
    {
        if (string.IsNullOrWhiteSpace(NovaTarefa))
        {
            return;
        }

        var nova = new Tarefa
        {
            Nome = NovaTarefa,
            Prioridade = PrioridadeSelecionada,
            DataCriacao = DateTime.Now
        };

        // Salva automaticamente quando propriedades da tarefa mudarem.
        nova.PropertyChanged += (s, e) => SalvarTarefas();

        Tarefas.Add(nova);
        OrdenarTarefasPorPrioridade();

        NovaTarefa = string.Empty;
        PrioridadeSelecionada = "M";

        ExecutarFiltrarTarefa();
        SalvarTarefas();
    }

    private void ExecutarFiltrarTarefa()
    {
        var tarefasOrdenadas = Tarefas.OrderBy(t => ObterPesoPrioridade(t.Prioridade));

        if (string.IsNullOrWhiteSpace(Filtro))
        {
            ExecutarAtualizarListaTarefa(tarefasOrdenadas);
            return;
        }

        var termo = Filtro.ToLower();
        var filtradas = tarefasOrdenadas.Where(t => t.Nome.ToLower().Contains(termo));
        ExecutarAtualizarListaTarefa(filtradas);
    }

    private void ExecutarAtualizarListaTarefa(IEnumerable<Tarefa> tarefas)
    {
        TarefasFiltradas.Clear();

        foreach (var t in tarefas)
        {
            TarefasFiltradas.Add(t);
        }
    }

    private void ExecutarRemoverTarefa(Tarefa tarefaParaRemover)
    {
        if (tarefaParaRemover == null)
        {
            return;
        }

        Tarefas.Remove(tarefaParaRemover);
        OrdenarTarefasPorPrioridade();

        SalvarTarefas();
        ExecutarFiltrarTarefa();
    }

    private void ExecutarReordenarTarefas((Tarefa from, Tarefa to) args)
    {
        var (fromTarefa, toTarefa) = args;

        if (fromTarefa == null || toTarefa == null || fromTarefa == toTarefa)
        {
            return;
        }

        int fromIndex = Tarefas.IndexOf(fromTarefa);
        int toIndex = Tarefas.IndexOf(toTarefa);

        if (fromIndex < 0 || toIndex < 0)
        {
            return;
        }

        Tarefas.RemoveAt(fromIndex);

        // Ajusta o índice quando arrasta de cima para baixo.
        int insertIndex = fromIndex < toIndex ? toIndex - 1 : toIndex;
        Tarefas.Insert(insertIndex, fromTarefa);

        // Garante regra global: A no topo, M no meio, B na base.
        OrdenarTarefasPorPrioridade();

        SalvarTarefas();
        ExecutarFiltrarTarefa();
    }

    private void ExecutarMoveUp(Tarefa tarefa)
    {
        if (tarefa == null)
        {
            return;
        }

        int index = Tarefas.IndexOf(tarefa);
        if (index <= 0)
        {
            return;
        }

        Tarefas.RemoveAt(index);
        Tarefas.Insert(index - 1, tarefa);
        OrdenarTarefasPorPrioridade();

        SalvarTarefas();
        ExecutarFiltrarTarefa();
    }

    private void ExecutarMoveDown(Tarefa tarefa)
    {
        if (tarefa == null)
        {
            return;
        }

        int index = Tarefas.IndexOf(tarefa);
        if (index >= Tarefas.Count - 1)
        {
            return;
        }

        Tarefas.RemoveAt(index);
        Tarefas.Insert(index + 1, tarefa);
        OrdenarTarefasPorPrioridade();

        SalvarTarefas();
        ExecutarFiltrarTarefa();
    }

    private void SalvarTarefas()
    {
        string json = JsonSerializer.Serialize(Tarefas);
        Preferences.Default.Set("lista_tarefas", json);
    }

    private void CarregarTarefas()
    {
        string json = Preferences.Default.Get("lista_tarefas", "[]");

        try
        {
            var tarefasSalvas = JsonSerializer.Deserialize<ObservableCollection<Tarefa>>(json);

            if (tarefasSalvas != null)
            {
                Tarefas.Clear();

                foreach (var tarefa in tarefasSalvas)
                {
                    // Salva automaticamente quando propriedades da tarefa mudarem.
                    tarefa.PropertyChanged += (s, e) => SalvarTarefas();
                    Tarefas.Add(tarefa);
                }

                OrdenarTarefasPorPrioridade();
                ExecutarAtualizarListaTarefa(Tarefas);
            }
        }
        catch (JsonException)
        {
            // Se o formato anterior for incompatível, reinicia a lista.
            Preferences.Default.Remove("lista_tarefas");
        }
    }

    private static int ObterPesoPrioridade(string? prioridade) => prioridade?.ToUpperInvariant() switch
    {
        "A" => 0,
        "M" => 1,
        "B" => 2,
        _ => 3
    };

    private void OrdenarTarefasPorPrioridade()
    {
        var ordenadas = Tarefas
            .OrderBy(t => ObterPesoPrioridade(t.Prioridade))
            .ToList();

        Tarefas.Clear();

        foreach (var tarefa in ordenadas)
        {
            Tarefas.Add(tarefa);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? prop = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
}