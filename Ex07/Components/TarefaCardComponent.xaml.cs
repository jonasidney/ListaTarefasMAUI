using Ex07.Models;
using Microsoft.Maui.Controls;

namespace Ex07.Components;

public partial class TarefaCardComponent : ContentView
{
    public static readonly BindableProperty DeleteCommandProperty =
        BindableProperty.Create(
            nameof(DeleteCommand),
            typeof(Command<Tarefa>),
            typeof(TarefaCardComponent),
            null);

    public static readonly BindableProperty ReorderCommandProperty =
        BindableProperty.Create(
            nameof(ReorderCommand),
            typeof(Command<(Tarefa from, Tarefa to)>),
            typeof(TarefaCardComponent),
            null);

    public static readonly BindableProperty MoveUpCommandProperty =
        BindableProperty.Create(
            nameof(MoveUpCommand),
            typeof(Command<Tarefa>),
            typeof(TarefaCardComponent),
            null);

    public static readonly BindableProperty MoveDownCommandProperty =
        BindableProperty.Create(
            nameof(MoveDownCommand),
            typeof(Command<Tarefa>),
            typeof(TarefaCardComponent),
            null);

    public Command<Tarefa> DeleteCommand
    {
        get => (Command<Tarefa>)GetValue(DeleteCommandProperty);
        set => SetValue(DeleteCommandProperty, value);
    }

    public Command<(Tarefa from, Tarefa to)> ReorderCommand
    {
        get => (Command<(Tarefa from, Tarefa to)>)GetValue(ReorderCommandProperty);
        set => SetValue(ReorderCommandProperty, value);
    }

    public Command<Tarefa> MoveUpCommand
    {
        get => (Command<Tarefa>)GetValue(MoveUpCommandProperty);
        set => SetValue(MoveUpCommandProperty, value);
    }

    public Command<Tarefa> MoveDownCommand
    {
        get => (Command<Tarefa>)GetValue(MoveDownCommandProperty);
        set => SetValue(MoveDownCommandProperty, value);
    }

    public Command RevealActionsCommand { get; private set; }
    public Command HideActionsCommand { get; private set; }

    private Tarefa? _dragSource;
    public static Tarefa? CurrentDragSource { get; set; }
    private bool _actionsVisible = false;

    public TarefaCardComponent()
    {
        InitializeComponent();

        RevealActionsCommand = new Command(async () => await RevealActions());
        HideActionsCommand = new Command(async () => await HideActions());
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();

        // Configurar drag gesture
        var dragGesture = new DragGestureRecognizer();
        dragGesture.DragStarting += OnDragStarting;
        dragGesture.DropCompleted += OnDropCompleted;

        TarefaFrame.GestureRecognizers.Clear();
        TarefaFrame.GestureRecognizers.Add(dragGesture);

        // Adicionar drop gesture também para capturar drop
        var dropGesture = new DropGestureRecognizer();
        dropGesture.Drop += OnDrop;
        TarefaFrame.GestureRecognizers.Add(dropGesture);

        // Adicionar swipe gestures
        var swipeLeft = new SwipeGestureRecognizer { Direction = SwipeDirection.Left };
        swipeLeft.Swiped += async (s, e) => await RevealActions();
        TarefaFrame.GestureRecognizers.Add(swipeLeft);

        var swipeRight = new SwipeGestureRecognizer { Direction = SwipeDirection.Right };
        swipeRight.Swiped += async (s, e) => await HideActions();
        TarefaFrame.GestureRecognizers.Add(swipeRight);
    }

    private async Task RevealActions()
    {
        if (!_actionsVisible)
        {
            ActionsPanel.IsVisible = true;
            await ActionsPanel.FadeTo(1, 250, Easing.CubicOut);
            _actionsVisible = true;
        }
    }

    private async Task HideActions()
    {
        if (_actionsVisible)
        {
            await ActionsPanel.FadeTo(0, 250, Easing.CubicIn);
            ActionsPanel.IsVisible = false;
            _actionsVisible = false;
        }
    }

    private void OnDragStarting(object? sender, DragStartingEventArgs e)
    {
        _dragSource = BindingContext as Tarefa;
        CurrentDragSource = _dragSource;
        if (_dragSource != null)
        {
            // Visual feedback: reduz opacidade
            Opacity = 0.6;
            Scale = 0.98;
        }
    }

    private void OnDropCompleted(object? sender, DropCompletedEventArgs e)
    {
        // Restaurar visual
        Opacity = 1.0;
        Scale = 1.0;
    }

    private void OnDrop(object? sender, DropEventArgs e)
    {
        var targetTarefa = BindingContext as Tarefa;

        if (CurrentDragSource != null && targetTarefa != null && CurrentDragSource != targetTarefa)
        {
            // Invocar o comando de reordenação
            ReorderCommand?.Execute((CurrentDragSource, targetTarefa));
            CurrentDragSource = null;
        }

        // Restaurar visual
        Opacity = 1.0;
        Scale = 1.0;
    }
}
