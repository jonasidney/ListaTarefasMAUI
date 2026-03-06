using Ex07.Models;
using System.ComponentModel;
using System.Windows.Input;

namespace Ex07.Components;

public partial class TarefaCardComponent : ContentView
{
    private const string DragDataKey = "Tarefa";
    private const uint SwipeAnimationMs = 220;
    private const int SwipeOffset = 112;

    private bool _isSwipeOpen;
    private Tarefa? _boundTarefa;

    public static readonly BindableProperty DeleteCommandProperty =
        BindableProperty.Create(nameof(DeleteCommand), typeof(ICommand), typeof(TarefaCardComponent));

    public ICommand DeleteCommand
    {
        get => (ICommand)GetValue(DeleteCommandProperty);
        set => SetValue(DeleteCommandProperty, value);
    }

    public static readonly BindableProperty ReorderCommandProperty =
        BindableProperty.Create(nameof(ReorderCommand), typeof(ICommand), typeof(TarefaCardComponent));

    public ICommand ReorderCommand
    {
        get => (ICommand)GetValue(ReorderCommandProperty);
        set => SetValue(ReorderCommandProperty, value);
    }

    public TarefaCardComponent()
    {
        InitializeComponent();

        var dropGesture = new DropGestureRecognizer();
        dropGesture.Drop += OnDrop;
        CardContent.GestureRecognizers.Add(dropGesture);

        BindingContextChanged += OnBindingContextChanged;
    }

    private void OnBindingContextChanged(object? sender, EventArgs e)
    {
        if (_boundTarefa != null)
        {
            _boundTarefa.PropertyChanged -= OnTarefaPropertyChanged;
        }

        _boundTarefa = BindingContext as Tarefa;

        if (_boundTarefa != null)
        {
            _boundTarefa.PropertyChanged += OnTarefaPropertyChanged;
        }
    }

    private async void OnTarefaPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Tarefa.Concluida))
        {
            await AnimateCompletionFeedback();
        }
    }

    private async Task AnimateCompletionFeedback()
    {
        await Task.WhenAll(
            CardContent.ScaleTo(0.985, 90, Easing.CubicOut),
            CardContent.FadeTo(0.92, 90, Easing.CubicOut));

        await Task.WhenAll(
            CardContent.ScaleTo(1, 150, Easing.SpringOut),
            CardContent.FadeTo(1, 140, Easing.CubicIn));
    }

    private async void OnSwipeLeft(object? sender, SwipedEventArgs e)
    {
        if (_isSwipeOpen)
        {
            return;
        }

        await OpenSwipe();
    }

    private async void OnSwipeRight(object? sender, SwipedEventArgs e)
    {
        if (!_isSwipeOpen)
        {
            return;
        }

        await CloseSwipe();
    }

    private async void OnCardTapped(object? sender, TappedEventArgs e)
    {
        if (_isSwipeOpen)
        {
            await CloseSwipe();
        }
    }

    private async Task OpenSwipe()
    {
        await CardContent.TranslateTo(-SwipeOffset, 0, SwipeAnimationMs, Easing.CubicOut);
        _isSwipeOpen = true;
    }

    private async Task CloseSwipe()
    {
        await CardContent.TranslateTo(0, 0, SwipeAnimationMs, Easing.CubicIn);
        _isSwipeOpen = false;
    }

    private void OnDragStarting(object? sender, DragStartingEventArgs e)
    {
        if (BindingContext is Tarefa tarefa)
        {
            e.Data.Properties[DragDataKey] = tarefa;
            CardContent.Opacity = 0.72;
            CardContent.Scale = 0.98;
        }
    }

    private void OnDropCompleted(object? sender, DropCompletedEventArgs e)
    {
        CardContent.Opacity = 1;
        CardContent.Scale = 1;
    }

    private void OnDrop(object? sender, DropEventArgs e)
    {
        if (!e.Data.Properties.TryGetValue(DragDataKey, out var payload))
        {
            return;
        }

        var draggedTarefa = payload as Tarefa;
        var targetTarefa = BindingContext as Tarefa;

        if (draggedTarefa != null && targetTarefa != null && draggedTarefa != targetTarefa)
        {
            ReorderCommand?.Execute((draggedTarefa, targetTarefa));
        }
    }

    protected override void OnParentSet()
    {
        if (Parent == null && _boundTarefa != null)
        {
            _boundTarefa.PropertyChanged -= OnTarefaPropertyChanged;
            _boundTarefa = null;
        }

        base.OnParentSet();
    }
}