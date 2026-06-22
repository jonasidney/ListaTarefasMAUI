using Ex07.Constants;
using Ex07.Models;
using System.ComponentModel;
using System.Windows.Input;

namespace Ex07.Components;

public partial class TarefaCardComponent : SwipeView
{
    private Tarefa? _boundTarefa;
    private CancellationTokenSource? _countdownCts;

    public static readonly BindableProperty DeleteCommandProperty =
        BindableProperty.Create(nameof(DeleteCommand), typeof(ICommand), typeof(TarefaCardComponent));

    public static readonly BindableProperty EditCommandProperty =
        BindableProperty.Create(nameof(EditCommand), typeof(ICommand), typeof(TarefaCardComponent));

    public ICommand DeleteCommand
    {
        get => (ICommand)GetValue(DeleteCommandProperty);
        set => SetValue(DeleteCommandProperty, value);
    }

    public ICommand EditCommand
    {
        get => (ICommand)GetValue(EditCommandProperty);
        set => SetValue(EditCommandProperty, value);
    }

    public TarefaCardComponent()
    {
        InitializeComponent();
        BindingContextChanged += OnBindingContextChanged;
    }

    private void OnBindingContextChanged(object? sender, EventArgs e)
    {
        if (_boundTarefa != null)
        {
            _boundTarefa.PropertyChanged -= OnTarefaPropertyChanged;
        }

        StopMoveCountdownAnimation();
        _boundTarefa = BindingContext as Tarefa;

        if (_boundTarefa != null)
        {
            _boundTarefa.PropertyChanged += OnTarefaPropertyChanged;

            if (_boundTarefa.MovendoParaConcluida)
            {
                StartMoveCountdownAnimation();
            }
        }
    }

    private async void OnTarefaPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Tarefa.MovendoParaConcluida))
        {
            if (_boundTarefa?.MovendoParaConcluida == true)
            {
                StartMoveCountdownAnimation();
                return;
            }

            StopMoveCountdownAnimation();
            return;
        }

        if (e.PropertyName != nameof(Tarefa.Concluida))
        {
            return;
        }

        await AnimateCompletionFeedback();

        if (_boundTarefa?.Concluida == true)
        {
            StartMoveCountdownAnimation();
            return;
        }

        StopMoveCountdownAnimation();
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

    private void StartMoveCountdownAnimation()
    {
        StopMoveCountdownAnimation();

        if (_boundTarefa?.InicioMovimentoConclusao == null)
        {
            return;
        }

        var elapsedMs = (DateTime.Now - _boundTarefa.InicioMovimentoConclusao.Value).TotalMilliseconds;
        var remainingMs = Math.Max(0, AppConstants.TASK_MOVE_DELAY_MS - elapsedMs);

        if (remainingMs <= 0)
        {
            MoveTimerBar.Progress = 1;
            return;
        }

        _countdownCts = new CancellationTokenSource();
        var token = _countdownCts.Token;

        MoveFeedbackPanel.IsVisible = true;
        MoveTimerBar.IsVisible = true;
        MoveTimerBar.Progress = elapsedMs <= 0
            ? 0
            : Math.Min(1, elapsedMs / AppConstants.TASK_MOVE_DELAY_MS);

        _ = MoveTimerBar.ProgressTo(1, (uint)remainingMs, Easing.Linear)
            .ContinueWith(_ =>
            {
                if (!token.IsCancellationRequested)
                {
                    MainThread.BeginInvokeOnMainThread(() =>
                    {
                        MoveFeedbackPanel.IsVisible = false;
                        MoveTimerBar.IsVisible = false;
                    });
                }
            });
    }

    private void StopMoveCountdownAnimation()
    {
        _countdownCts?.Cancel();
        _countdownCts?.Dispose();
        _countdownCts = null;

        MoveTimerBar.AbortAnimation("Progress");
        MoveFeedbackPanel.IsVisible = false;
        MoveTimerBar.IsVisible = false;
        MoveTimerBar.Progress = 0;
    }

    private void OnUndoClicked(object? sender, EventArgs e)
    {
        if (_boundTarefa == null)
        {
            return;
        }

        _boundTarefa.Concluida = false;
    }

    private void OnEditTapped(object? sender, TappedEventArgs e)
    {
        if (_boundTarefa == null)
        {
            return;
        }

        EditCommand?.Execute(_boundTarefa);
    }

    protected override void OnParentSet()
    {
        if (Parent == null && _boundTarefa != null)
        {
            _boundTarefa.PropertyChanged -= OnTarefaPropertyChanged;
            _boundTarefa = null;
        }

        StopMoveCountdownAnimation();
        base.OnParentSet();
    }
}
