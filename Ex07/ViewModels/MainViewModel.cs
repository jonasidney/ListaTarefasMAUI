namespace Ex07.ViewModels;

using Ex07.Constants;
using Ex07.Interfaces;
using Ex07.Models;
using Ex07.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.Maui.ApplicationModel;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly ITarefaRepository _repository;
    private readonly DebounceService _filterDebounce;
    private readonly Dictionary<Tarefa, CancellationTokenSource> _movimentosPendentes = new();
    private bool _isInitialized;
    private bool _isInitializing;
    private Tarefa? _tarefaPendenteDesfazer;
    private double _progressoConclusaoPendente;
    private TimeSpan AtrasoMoverConcluida => TimeSpan.FromMilliseconds(AppConstants.TASK_MOVE_DELAY_MS);

    public ObservableCollection<Tarefa> Tarefas { get; set; }
    public ObservableCollection<Tarefa> TarefasPendentesFiltradas { get; set; }
    public ObservableCollection<Tarefa> TarefasConcluidasFiltradas { get; set; }
    public IReadOnlyList<PrioridadeOpcao> Prioridades { get; }

    private string _filtro = string.Empty;
    public string Filtro
    {
        get => _filtro;
        set
        {
            if (_filtro == value)
            {
                return;
            }

            _filtro = value;
            OnPropertyChanged();
            // Debounce the filter operation
            _filterDebounce.Execute(ExecutarFiltrarTarefa);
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
            OnPropertyChanged(nameof(PodeAdicionarTarefa));
        }
    }

    public bool PodeAdicionarTarefa => !string.IsNullOrWhiteSpace(NovaTarefa);

    private string _prioridadeSelecionada = AppConstants.DEFAULT_PRIORITY;
    public string PrioridadeSelecionada
    {
        get => _prioridadeSelecionada;
        set
        {
            _prioridadeSelecionada = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(PrioridadeSelecionadaOpcao));
        }
    }

    public PrioridadeOpcao PrioridadeSelecionadaOpcao
    {
        get => Prioridades.First(p => p.Codigo == PrioridadeSelecionada);
        set
        {
            if (value == null || value.Codigo == PrioridadeSelecionada)
            {
                return;
            }

            PrioridadeSelecionada = value.Codigo;
        }
    }

    private string _abaSelecionada = AppConstants.TAB_PENDING;
    public string AbaSelecionada
    {
        get => _abaSelecionada;
        set
        {
            if (_abaSelecionada == value)
            {
                return;
            }

            _abaSelecionada = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(AbaPendentesSelecionada));
            OnPropertyChanged(nameof(AbaConcluidasSelecionada));
        }
    }

    public bool AbaPendentesSelecionada => AbaSelecionada == AppConstants.TAB_PENDING;
    public bool AbaConcluidasSelecionada => AbaSelecionada == AppConstants.TAB_COMPLETED;
    public int QuantidadePendentes => TarefasPendentesFiltradas.Count;
    public int QuantidadeConcluidas => TarefasConcluidasFiltradas.Count;
    public string TextoAbaPendentes => $"Pendentes ({QuantidadePendentes})";
    public string TextoAbaConcluidas => $"Concluídas ({QuantidadeConcluidas})";
    public bool TemConclusaoPendente => _tarefaPendenteDesfazer != null;
    public string MensagemConclusaoPendente =>
        _tarefaPendenteDesfazer == null
            ? string.Empty
            : $"\"{_tarefaPendenteDesfazer.Nome}\" será movida para concluídas.";
    public double ProgressoConclusaoPendente
    {
        get => _progressoConclusaoPendente;
        set
        {
            if (Math.Abs(_progressoConclusaoPendente - value) < 0.001d)
            {
                return;
            }

            _progressoConclusaoPendente = value;
            OnPropertyChanged();
        }
    }

    public ICommand AdicionarTarefaCommand { get; }
    public ICommand FiltrarTarefaCommand { get; }
    public ICommand RemoverTarefaCommand { get; }
    public ICommand SelecionarAbaCommand { get; }
    public ICommand DesfazerConclusaoCommand { get; }

    public MainViewModel(ITarefaRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _filterDebounce = new DebounceService(delayMilliseconds: 300);
        Prioridades = new List<PrioridadeOpcao>
        {
            new() { Codigo = AppConstants.PRIORITY_HIGH, Descricao = "Alta" },
            new() { Codigo = AppConstants.PRIORITY_MEDIUM, Descricao = "Média" },
            new() { Codigo = AppConstants.PRIORITY_LOW, Descricao = "Baixa" }
        };
        Tarefas = new ObservableCollection<Tarefa>();
        TarefasPendentesFiltradas = new ObservableCollection<Tarefa>();
        TarefasConcluidasFiltradas = new ObservableCollection<Tarefa>();

        AdicionarTarefaCommand = new Command(ExecutarAdicionarTarefa);
        FiltrarTarefaCommand = new Command(ExecutarFiltrarTarefa);
        RemoverTarefaCommand = new Command<Tarefa>(ExecutarRemoverTarefa);
        SelecionarAbaCommand = new Command<string>(ExecutarSelecionarAba);
        DesfazerConclusaoCommand = new Command(ExecutarDesfazerConclusao);
    }

    public async Task InitializeAsync()
    {
        if (_isInitialized || _isInitializing)
        {
            return;
        }

        _isInitializing = true;

        try
        {
            await CarregarTarefasAsync();
            ExecutarFiltrarTarefa();
            _isInitialized = true;
        }
        finally
        {
            _isInitializing = false;
        }
    }

    private void ExecutarAdicionarTarefa()
    {
        if (string.IsNullOrWhiteSpace(NovaTarefa))
        {
            return;
        }

        var nova = new Tarefa
        {
            Nome = NovaTarefa.Trim(),
            Prioridade = PrioridadeSelecionada,
            DataCriacao = DateTime.Now
        };

        AssinarEventosTarefa(nova);

        Tarefas.Add(nova);
        OrdenarTarefasPorPrioridade();

        NovaTarefa = string.Empty;
        PrioridadeSelecionada = AppConstants.DEFAULT_PRIORITY;

        ExecutarFiltrarTarefa();
        _ = SalvarTarefasAsync();
        TarefaAdicionada?.Invoke(this, EventArgs.Empty);
    }

    public void AtualizarTarefa(Tarefa tarefa, string nome, string prioridade)
    {
        if (tarefa == null || string.IsNullOrWhiteSpace(nome))
        {
            return;
        }

        tarefa.Nome = nome.Trim();
        tarefa.Prioridade = prioridade;

        OrdenarTarefasPorPrioridade();
        ExecutarFiltrarTarefa();
        _ = SalvarTarefasAsync();

        NovaTarefa = string.Empty;
        PrioridadeSelecionada = AppConstants.DEFAULT_PRIORITY;
    }

    private void ExecutarFiltrarTarefa()
    {
        var tarefasOrdenadas = Tarefas
            .OrderBy(t => ObterPesoPrioridade(t.Prioridade))
            .ThenBy(t => t.DataCriacao);

        if (string.IsNullOrWhiteSpace(Filtro))
        {
            ExecutarAtualizarListasTarefa(tarefasOrdenadas);
            return;
        }

        var termo = Filtro.ToLower();
        var filtradas = tarefasOrdenadas.Where(t => t.Nome.ToLower().Contains(termo));
        ExecutarAtualizarListasTarefa(filtradas);
    }

    private void ExecutarAtualizarListasTarefa(IEnumerable<Tarefa> tarefas)
    {
        TarefasPendentesFiltradas.Clear();
        TarefasConcluidasFiltradas.Clear();

        foreach (var t in tarefas)
        {
            bool deveFicarPendente = t.Concluida && _movimentosPendentes.ContainsKey(t);

            if (t.Concluida && !deveFicarPendente)
            {
                TarefasConcluidasFiltradas.Add(t);
                continue;
            }

            TarefasPendentesFiltradas.Add(t);
        }

        OnPropertyChanged(nameof(QuantidadePendentes));
        OnPropertyChanged(nameof(QuantidadeConcluidas));
        OnPropertyChanged(nameof(TextoAbaPendentes));
        OnPropertyChanged(nameof(TextoAbaConcluidas));
    }

    private void ExecutarRemoverTarefa(Tarefa tarefaParaRemover)
    {
        if (tarefaParaRemover == null)
        {
            return;
        }

        CancelarMovimentoPendente(tarefaParaRemover);
        tarefaParaRemover.PropertyChanged -= OnTarefaPropertyChanged;
        Tarefas.Remove(tarefaParaRemover);
        OrdenarTarefasPorPrioridade();

        _ = SalvarTarefasAsync();
        ExecutarFiltrarTarefa();
    }

    private async Task SalvarTarefasAsync()
    {
        try
        {
            await _repository.SalvarTarefasAsync(Tarefas.ToList());
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erro ao salvar tarefas: {ex.Message}");
        }
    }

    private async Task CarregarTarefasAsync()
    {
        try
        {
            var tarefasSalvas = await _repository.CarregarTarefasAsync();

            if (tarefasSalvas != null && tarefasSalvas.Count > 0)
            {
                Tarefas.Clear();

                foreach (var tarefa in tarefasSalvas)
                {
                    AssinarEventosTarefa(tarefa);
                    Tarefas.Add(tarefa);
                }

                OrdenarTarefasPorPrioridade();
                ExecutarAtualizarListasTarefa(Tarefas);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erro ao carregar tarefas: {ex.Message}");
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
            .ThenBy(t => t.DataCriacao)
            .ToList();

        Tarefas.Clear();

        foreach (var tarefa in ordenadas)
        {
            Tarefas.Add(tarefa);
        }
    }

    private void AssinarEventosTarefa(Tarefa tarefa)
    {
        tarefa.PropertyChanged -= OnTarefaPropertyChanged;
        tarefa.PropertyChanged += OnTarefaPropertyChanged;
    }

    private void OnTarefaPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (sender is not Tarefa tarefa)
        {
            return;
        }

        if (e.PropertyName == nameof(Tarefa.Concluida))
        {
            _ = SalvarTarefasAsync();

            if (tarefa.Concluida)
            {
                AgendarMovimentoParaConcluidas(tarefa);
                ExecutarFiltrarTarefa();
                return;
            }

            CancelarMovimentoPendente(tarefa);
            ExecutarFiltrarTarefa();
            return;
        }

        _ = SalvarTarefasAsync();
        if (e.PropertyName != nameof(Tarefa.DataConclusao))
        {
            ExecutarFiltrarTarefa();
        }
    }

    private void AgendarMovimentoParaConcluidas(Tarefa tarefa)
    {
        CancelarMovimentoPendente(tarefa);

        var cts = new CancellationTokenSource();
        tarefa.InicioMovimentoConclusao = DateTime.Now;
        tarefa.MovendoParaConcluida = true;
        _movimentosPendentes[tarefa] = cts;
        AtualizarConclusaoPendente(tarefa);
        ConclusaoPendenteCriada?.Invoke(this, new ConclusaoPendenteEventArgs(tarefa, MensagemConclusaoPendente, AtrasoMoverConcluida));
        _ = AtualizarProgressoConclusaoPendenteAsync(tarefa, cts.Token);
        _ = MoverParaConcluidasAposAtrasoAsync(tarefa, cts.Token);
    }

    private async Task MoverParaConcluidasAposAtrasoAsync(Tarefa tarefa, CancellationToken token)
    {
        try
        {
            await Task.Delay(AtrasoMoverConcluida, token);
        }
        catch (TaskCanceledException)
        {
            return;
        }

        if (token.IsCancellationRequested)
        {
            return;
        }

        MainThread.BeginInvokeOnMainThread(() =>
        {
            if (!_movimentosPendentes.TryGetValue(tarefa, out var cts) || cts.Token != token)
            {
                return;
            }

            _movimentosPendentes.Remove(tarefa);
            cts.Dispose();
            tarefa.MovendoParaConcluida = false;
            tarefa.InicioMovimentoConclusao = null;
            AtualizarConclusaoPendente(_movimentosPendentes.Keys.LastOrDefault());

            ExecutarFiltrarTarefa();
            _ = SalvarTarefasAsync();
        });
    }

    private void CancelarMovimentoPendente(Tarefa tarefa)
    {
        if (!_movimentosPendentes.TryGetValue(tarefa, out var cts))
        {
            return;
        }

        cts.Cancel();
        cts.Dispose();
        _movimentosPendentes.Remove(tarefa);
        tarefa.MovendoParaConcluida = false;
        tarefa.InicioMovimentoConclusao = null;
        AtualizarConclusaoPendente(_movimentosPendentes.Keys.LastOrDefault());
    }

    private void ExecutarDesfazerConclusao()
    {
        if (_tarefaPendenteDesfazer == null)
        {
            return;
        }

        _tarefaPendenteDesfazer.Concluida = false;
    }

    private void ExecutarSelecionarAba(string? aba)
    {
        if (string.IsNullOrWhiteSpace(aba))
        {
            return;
        }

        AbaSelecionada = aba;
    }

    private void AtualizarConclusaoPendente(Tarefa? tarefa)
    {
        _tarefaPendenteDesfazer = tarefa;
        ProgressoConclusaoPendente = ObterProgressoConclusao(tarefa);
        OnPropertyChanged(nameof(TemConclusaoPendente));
        OnPropertyChanged(nameof(MensagemConclusaoPendente));
    }

    private async Task AtualizarProgressoConclusaoPendenteAsync(Tarefa tarefa, CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                if (_tarefaPendenteDesfazer == tarefa)
                {
                    ProgressoConclusaoPendente = ObterProgressoConclusao(tarefa);
                }
            });

            if (ObterProgressoConclusao(tarefa) >= 1)
            {
                return;
            }

            try
            {
                await Task.Delay(60, token);
            }
            catch (TaskCanceledException)
            {
                return;
            }
        }
    }

    private double ObterProgressoConclusao(Tarefa? tarefa)
    {
        if (tarefa?.InicioMovimentoConclusao == null)
        {
            return 0;
        }

        var elapsedMs = (DateTime.Now - tarefa.InicioMovimentoConclusao.Value).TotalMilliseconds;
        return Math.Clamp(elapsedMs / AppConstants.TASK_MOVE_DELAY_MS, 0, 1);
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    public event EventHandler? TarefaAdicionada;
    public event EventHandler<ConclusaoPendenteEventArgs>? ConclusaoPendenteCriada;

    protected void OnPropertyChanged([CallerMemberName] string? prop = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
}

public sealed class ConclusaoPendenteEventArgs : EventArgs
{
    public ConclusaoPendenteEventArgs(Tarefa tarefa, string mensagem, TimeSpan duracao)
    {
        Tarefa = tarefa;
        Mensagem = mensagem;
        Duracao = duracao;
    }

    public Tarefa Tarefa { get; }
    public string Mensagem { get; }
    public TimeSpan Duracao { get; }
}
