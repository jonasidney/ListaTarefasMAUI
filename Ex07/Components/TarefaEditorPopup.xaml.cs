using Ex07.Models;
using System.Collections;

namespace Ex07.Components;

public partial class TarefaEditorPopup : ContentView
{
    private const double AndroidPopupVerticalMargin = 56;
    private const double DefaultPopupVerticalMargin = 40;
    private const double PopupMinimumHeight = 320;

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
        SizeChanged += OnPopupRootSizeChanged;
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
            UpdatePopupLayout();
            await Task.Delay(120);
            TaskEditor?.Focus();
        });
    }

    private void OnPopupRootSizeChanged(object? sender, EventArgs e)
    {
        UpdatePopupLayout();
    }

    private void UpdatePopupLayout()
    {
        if (PopupCard == null || Height <= 0)
        {
            return;
        }

        var verticalMargin = DeviceInfo.Platform == DevicePlatform.Android
            ? AndroidPopupVerticalMargin
            : DefaultPopupVerticalMargin;

        var availableHeight = Math.Max(PopupMinimumHeight, Height - verticalMargin);
        PopupCard.MaximumHeightRequest = availableHeight;
        PopupScroll.MaximumHeightRequest = DeviceInfo.Platform == DevicePlatform.Android
            ? Math.Max(196, availableHeight - 118)
            : Math.Max(180, availableHeight - 136);
    }

    private static void ApplyChipStyle(Button button, string selectedCodigo)
    {
        if (button.CommandParameter is not PrioridadeOpcao opcao)
        {
            return;
        }

        var isSelected = opcao.Codigo == selectedCodigo;
        var palette = GetChipPalette(opcao.Codigo, isSelected);

        button.BorderColor = palette.Border;
        button.TextColor = palette.Text;
        button.BackgroundColor = palette.Background;

        button.Shadow = isSelected
            ? new Shadow
            {
                Brush = new SolidColorBrush(palette.Shadow),
                Opacity = 0.28f,
                Radius = 14,
                Offset = new Point(0, 6)
            }
            : new Shadow
            {
                Brush = Brush.Transparent,
                Opacity = 0,
                Radius = 0,
                Offset = new Point(0, 0)
            };
    }

    private static (Color Background, Color Border, Color Text, Color Shadow) GetChipPalette(string codigo, bool isSelected)
    {
        return codigo switch
        {
            "A" => isSelected
                ? (Color.FromArgb("#DC2626"), Color.FromArgb("#FCA5A5"), Colors.White, Color.FromArgb("#DC2626"))
                : (Color.FromArgb("#FFF1F2"), Color.FromArgb("#FECACA"), Color.FromArgb("#B91C1C"), Color.FromArgb("#FECACA")),
            "M" => isSelected
                ? (Color.FromArgb("#F59E0B"), Color.FromArgb("#FCD34D"), Colors.White, Color.FromArgb("#F59E0B"))
                : (Color.FromArgb("#FFFBEB"), Color.FromArgb("#FDE68A"), Color.FromArgb("#B45309"), Color.FromArgb("#FDE68A")),
            "B" => isSelected
                ? (Color.FromArgb("#16A34A"), Color.FromArgb("#86EFAC"), Colors.White, Color.FromArgb("#16A34A"))
                : (Color.FromArgb("#F0FDF4"), Color.FromArgb("#BBF7D0"), Color.FromArgb("#166534"), Color.FromArgb("#BBF7D0")),
            _ => isSelected
                ? (Color.FromArgb("#2563EB"), Color.FromArgb("#93C5FD"), Colors.White, Color.FromArgb("#2563EB"))
                : (Color.FromArgb("#EFF6FF"), Color.FromArgb("#BFDBFE"), Color.FromArgb("#1D4ED8"), Color.FromArgb("#BFDBFE"))
        };
    }
}
