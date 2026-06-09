using Ex07.ViewModels;
using Ex07.Models;
using System.Windows.Input;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;

namespace Ex07.Views;

public partial class MainPage : ContentPage
{
    private static bool _alreadyAnimated;
    private readonly MainViewModel _viewModel;
    private bool _isTaskEditorOpen;
    private string _taskEditorTitle = "Nova tarefa";
    private Tarefa? _editingTask;
    private CancellationTokenSource? _snackbarCts;

    public MainViewModel ViewModel => _viewModel;
    public ICommand OpenEditTaskCommand { get; }

    public bool IsTaskEditorOpen
    {
        get => _isTaskEditorOpen;
        set
        {
            if (_isTaskEditorOpen == value)
            {
                return;
            }

            _isTaskEditorOpen = value;
            OnPropertyChanged();
        }
    }

    public string TaskEditorTitle
    {
        get => _taskEditorTitle;
        set
        {
            if (_taskEditorTitle == value)
            {
                return;
            }

            _taskEditorTitle = value;
            OnPropertyChanged();
        }
    }

    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        OpenEditTaskCommand = new Command<Tarefa>(OpenTaskEditorForEdit);
        TaskEditorPopup.CancelRequested += OnTaskEditorCancelRequested;
        TaskEditorPopup.ConfirmRequested += OnTaskEditorConfirmRequested;
        BindingContext = viewModel;
        _viewModel.TarefaAdicionada += OnTarefaAdicionada;
        _viewModel.ConclusaoPendenteCriada += OnConclusaoPendenteCriada;
        Loaded += OnLoaded;
    }

    private async void OnLoaded(object? sender, EventArgs e)
    {
        Loaded -= OnLoaded;

        if (!_alreadyAnimated)
        {
            PrepareEntranceState();
        }

        await _viewModel.InitializeAsync();

        if (_alreadyAnimated)
        {
            EnsureVisibleState();
            return;
        }

        await RunEntranceAnimationAsync();
        _alreadyAnimated = true;
    }

    private void PrepareEntranceState()
    {
        HeroPanel.Opacity = 0;
        SearchPanel.Opacity = 0;
        CreatePanel.Opacity = 0;
        ListPanel.Opacity = 0;

        HeroPanel.TranslationY = 16;
        SearchPanel.TranslationY = 20;
        CreatePanel.TranslationY = 24;
        ListPanel.TranslationY = 28;
    }

    private void EnsureVisibleState()
    {
        HeroPanel.Opacity = 1;
        SearchPanel.Opacity = 1;
        CreatePanel.Opacity = 1;
        ListPanel.Opacity = 1;

        HeroPanel.TranslationY = 0;
        SearchPanel.TranslationY = 0;
        CreatePanel.TranslationY = 0;
        ListPanel.TranslationY = 0;
    }

    private async Task RunEntranceAnimationAsync()
    {
        await Task.WhenAll(
            AnimateInAsync(HeroPanel, 0),
            AnimateInAsync(SearchPanel, 40),
            AnimateInAsync(CreatePanel, 80),
            AnimateInAsync(ListPanel, 120));
    }

    private static async Task AnimateInAsync(VisualElement element, int delayMs)
    {
        if (delayMs > 0)
        {
            await Task.Delay(delayMs);
        }

        await Task.WhenAll(
            element.FadeTo(1, 220, Easing.CubicOut),
            element.TranslateTo(0, 0, 260, Easing.CubicOut));
    }

    private void OnTarefaAdicionada(object? sender, EventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            CloseTaskEditor();
            await CreatePanel.ScaleTo(0.985, 80, Easing.CubicOut);
            await CreatePanel.ScaleTo(1, 140, Easing.SpringOut);
        });
    }

    private void OnOpenTaskEditorClicked(object? sender, EventArgs e)
    {
        OpenTaskEditor();
    }

    private void OnOpenTaskEditorTapped(object? sender, TappedEventArgs e)
    {
        OpenTaskEditor();
    }

    private void OpenTaskEditor()
    {
        _editingTask = null;
        _viewModel.NovaTarefa = string.Empty;
        _viewModel.PrioridadeSelecionada = Ex07.Constants.AppConstants.DEFAULT_PRIORITY;
        TaskEditorTitle = "Nova tarefa";
        IsTaskEditorOpen = true;
    }

    private void OpenTaskEditorForEdit(Tarefa? tarefa)
    {
        if (tarefa == null)
        {
            return;
        }

        _editingTask = tarefa;
        _viewModel.NovaTarefa = tarefa.Nome;
        _viewModel.PrioridadeSelecionada = tarefa.Prioridade;
        TaskEditorTitle = "Editar tarefa";
        IsTaskEditorOpen = true;
    }

    private void CloseTaskEditor()
    {
        _editingTask = null;
        IsTaskEditorOpen = false;
    }

    private void ConfirmTaskEditor()
    {
        if (!_viewModel.PodeAdicionarTarefa)
        {
            return;
        }

        if (_editingTask != null)
        {
            _viewModel.AtualizarTarefa(_editingTask, _viewModel.NovaTarefa, _viewModel.PrioridadeSelecionada);
            CloseTaskEditor();
            return;
        }

        _viewModel.AdicionarTarefaCommand.Execute(null);
    }

    private void OnTaskEditorCancelRequested(object? sender, EventArgs e)
    {
        CloseTaskEditor();
    }

    private void OnTaskEditorConfirmRequested(object? sender, EventArgs e)
    {
        ConfirmTaskEditor();
    }

    private void OnConclusaoPendenteCriada(object? sender, ConclusaoPendenteEventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            _snackbarCts?.Cancel();
            _snackbarCts?.Dispose();
            _snackbarCts = new CancellationTokenSource();

            var isDarkTheme = Application.Current?.RequestedTheme == AppTheme.Dark;
            var options = new SnackbarOptions
            {
                BackgroundColor = isDarkTheme ? Color.FromArgb("#1D3350") : Color.FromArgb("#F5F9FF"),
                TextColor = isDarkTheme ? Color.FromArgb("#DBEAFE") : Color.FromArgb("#1D4ED8"),
                ActionButtonTextColor = isDarkTheme ? Color.FromArgb("#93C5FD") : Color.FromArgb("#1D4ED8"),
                CornerRadius = 16
            };

            var snackbar = Snackbar.Make(
                e.Mensagem,
                () =>
                {
                    _viewModel.DesfazerConclusaoCommand.Execute(null);
                },
                "Desfazer",
                e.Duracao,
                options);

            await snackbar.Show(_snackbarCts.Token);
        });
    }

    protected override void OnDisappearing()
    {
        _snackbarCts?.Cancel();
        _snackbarCts?.Dispose();
        _snackbarCts = null;
        TaskEditorPopup.CancelRequested -= OnTaskEditorCancelRequested;
        TaskEditorPopup.ConfirmRequested -= OnTaskEditorConfirmRequested;
        _viewModel.TarefaAdicionada -= OnTarefaAdicionada;
        _viewModel.ConclusaoPendenteCriada -= OnConclusaoPendenteCriada;
        base.OnDisappearing();
    }
}
