using Ex07.Models;
using System.Windows.Input;

namespace Ex07.Components;

public partial class TarefaCardComponent : ContentView
{
    public static readonly BindableProperty DeleteCommandProperty =
        BindableProperty.Create(nameof(DeleteCommand), typeof(ICommand), typeof(TarefaCardComponent));

    public ICommand DeleteCommand
    {
        get => (ICommand)GetValue(DeleteCommandProperty);
        set => SetValue(DeleteCommandProperty, value);
    }
    
    // Propriedade para o comando de reordenação que será exposto ao container pai
    public static readonly BindableProperty ReorderCommandProperty =
        BindableProperty.Create(nameof(ReorderCommand), typeof(ICommand), typeof(TarefaCardComponent));

    public ICommand ReorderCommand
    {
        get => (ICommand)GetValue(ReorderCommandProperty);
        set => SetValue(ReorderCommandProperty, value);
    }


    private const uint AnimationDuration = 250;
    private bool _isSwipeOpen = false;

    public TarefaCardComponent()
    {
        InitializeComponent();
        
        // Adiciona um manipulador de Drop para o próprio card
        var dropGesture = new DropGestureRecognizer();
        dropGesture.Drop += OnDrop;
        CardContent.GestureRecognizers.Add(dropGesture);
    }

    private async void OnSwipeLeft(object? sender, SwipedEventArgs e)
    {
        if (_isSwipeOpen) return;
        await OpenSwipe();
    }

    private async void OnSwipeRight(object? sender, SwipedEventArgs e)
    {
        if (!_isSwipeOpen) return;
        await CloseSwipe();
    }

    private async Task OpenSwipe()
    {
        await CardContent.TranslateTo(-80, 0, AnimationDuration, Easing.CubicOut);
        _isSwipeOpen = true;
    }

    private async Task CloseSwipe()
    {
        await CardContent.TranslateTo(0, 0, AnimationDuration, Easing.CubicIn);
        _isSwipeOpen = false;
    }

    private void OnDragStarting(object? sender, DragStartingEventArgs e)
    {
        if (BindingContext is Tarefa tarefa)
        {
            e.Data.Properties.Add("Tarefa", tarefa);
            Opacity = 0.6; // Feedback visual
        }
    }

    private void OnDropCompleted(object? sender, DropCompletedEventArgs e)
    {
        Opacity = 1.0; // Restaura a aparência
    }
    
    private void OnDrop(object? sender, DropEventArgs e)
    {
        // Pega a tarefa que foi arrastada
        var draggedTarefa = e.Data.Properties["Tarefa"] as Tarefa;

        // Pega a tarefa sobre a qual o item foi solto
        var targetTarefa = BindingContext as Tarefa;

        if (draggedTarefa != null && targetTarefa != null && draggedTarefa != targetTarefa)
        {
            // Invoca o comando de reordenação no ViewModel pai
            ReorderCommand?.Execute((draggedTarefa, targetTarefa));
        }
    }
}
