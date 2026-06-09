using Ex07.Models;
using System.Collections;

namespace Ex07.Components;

public partial class TarefaEditorPopup : ContentView
{
    private static readonly BindableProperty.BindingPropertyChangedDelegate IsOpenChanged =
        static (bindable, _, newValue) => ((TarefaEditorPopup)bindable).HandleIsOpenChanged((bool)newValue);

    private static readonly BindableProperty.BindingPropertyChangedDelegate SelectedPrioridadeChanged =
        static (bindable, _, _) => ((TarefaEditorPopup)bindable).RefreshChipStyles();

    public static readonly BindableProperty IsOpenProperty =
        BindableProperty.Create(nameof(IsOpen), typeof(bool), typeof(TarefaEditorPopup), false, propertyChanged: IsOpenChanged);

    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(nameof(Title), typeof(string), typeof(TarefaEditorPopup), "Nova tarefa");

    public static readonly BindableProperty TextoProperty =
        BindableProperty.Create(nameof(Texto), typeof(string), typeof(TarefaEditorPopup), string.Empty, BindingMode.TwoWay);

    public static readonly BindableProperty PrioridadesProperty =
        BindableProperty.Create(nameof(Prioridades), typeof(IEnumerable), typeof(TarefaEditorPopup), null);

    public static readonly BindableProperty SelectedPrioridadeProperty =
        BindableProperty.Create(nameof(SelectedPrioridade), typeof(PrioridadeOpcao), typeof(TarefaEditorPopup), null, BindingMode.TwoWay, propertyChanged: SelectedPrioridadeChanged);

    public static readonly BindableProperty IsConfirmEnabledProperty =
        BindableProperty.Create(nameof(IsConfirmEnabled), typeof(bool), typeof(TarefaEditorPopup), false);

    public TarefaEditorPopup()
    {
        InitializeComponent();
    }

    public event EventHandler? ConfirmRequested;
    public event EventHandler? CancelRequested;

    public bool IsOpen
    {
        get => (bool)GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Texto
    {
        get => (string)GetValue(TextoProperty);
        set => SetValue(TextoProperty, value);
    }

    public IEnumerable Prioridades
    {
        get => (IEnumerable)GetValue(PrioridadesProperty);
        set => SetValue(PrioridadesProperty, value);
    }

    public PrioridadeOpcao SelectedPrioridade
    {
        get => (PrioridadeOpcao)GetValue(SelectedPrioridadeProperty);
        set => SetValue(SelectedPrioridadeProperty, value);
    }

    public bool IsConfirmEnabled
    {
        get => (bool)GetValue(IsConfirmEnabledProperty);
        set => SetValue(IsConfirmEnabledProperty, value);
    }

    private void OnPriorityChipClicked(object? sender, EventArgs e)
    {
        if (sender is not Button button || button.CommandParameter is not PrioridadeOpcao prioridade)
        {
            return;
        }

        SelectedPrioridade = prioridade;
        RefreshChipStyles();
    }

    protected override void OnBindingContextChanged()
    {
        base.OnBindingContextChanged();
        RefreshChipStyles();
    }

    private void RefreshChipStyles()
    {
        foreach (var child in PriorityChipsHost.Children)
        {
            if (child is Button chip && chip.CommandParameter is PrioridadeOpcao opcao)
            {
                ApplyChipStyle(chip, SelectedPrioridade?.Codigo == opcao.Codigo ? opcao.Codigo : string.Empty);
            }
        }
    }

    private void OnCancelClicked(object? sender, EventArgs e)
    {
        TaskEditor.Unfocus();
        CancelRequested?.Invoke(this, EventArgs.Empty);
    }

    private void OnConfirmClicked(object? sender, EventArgs e)
    {
        if (!IsConfirmEnabled)
        {
            return;
        }

        TaskEditor.Unfocus();
        ConfirmRequested?.Invoke(this, EventArgs.Empty);
    }

    private void OnBackdropTapped(object? sender, TappedEventArgs e)
    {
        TaskEditor.Unfocus();
        CancelRequested?.Invoke(this, EventArgs.Empty);
    }

    private void HandleIsOpenChanged(bool isOpen)
    {
        if (!isOpen)
        {
            TaskEditor?.Unfocus();
            return;
        }

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await Task.Delay(120);
            TaskEditor?.Focus();
        });
    }

    private static void ApplyChipStyle(Button button, string selectedCodigo)
    {
        var isSelected = button.CommandParameter is PrioridadeOpcao opcao && opcao.Codigo == selectedCodigo;

        if (!isSelected)
        {
            button.BackgroundColor = Colors.Transparent;
            return;
        }

        button.BackgroundColor = selectedCodigo switch
        {
            "A" => Color.FromArgb("#DC2626"),
            "M" => Color.FromArgb("#F59E0B"),
            "B" => Color.FromArgb("#16A34A"),
            _ => Color.FromArgb("#2563EB")
        };
    }
}
