using Microsoft.Maui.Controls;
using Ex07.Models;

namespace Ex07.Components;

public partial class DragDropContainer : Grid
{
    public static readonly BindableProperty DropCommandProperty =
        BindableProperty.Create(
            nameof(DropCommand),
            typeof(Command<(Tarefa from, Tarefa to)>),
            typeof(DragDropContainer),
            null);

    public Command<(Tarefa from, Tarefa to)>? DropCommand
    {
        get => (Command<(Tarefa from, Tarefa to)>?)GetValue(DropCommandProperty);
        set => SetValue(DropCommandProperty, value);
    }

    public DragDropContainer()
    {
        InitializeComponent();
    }

    protected override void OnHandlerChanged()
    {
        base.OnHandlerChanged();
        // DragDropContainer é apenas um container visual
        // O drop real ocorre nos TarefaCardComponent filhos
    }
}
