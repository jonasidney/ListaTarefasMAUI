using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Ex07.Models;

public class Tarefa : INotifyPropertyChanged
{
    public DateTime DataCriacao { get; set; } = DateTime.Now;

    private string _nome = string.Empty;
    public string Nome
    {
        get => _nome;
        set
        {
            if (_nome == value)
            {
                return;
            }

            _nome = value;
            OnPropertyChanged();
        }
    }

    private string _prioridade = "M";
    public string Prioridade
    {
        get => _prioridade;
        set
        {
            if (_prioridade == value)
            {
                return;
            }

            _prioridade = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(PrioridadeDescricao));
        }
    }

    private DateTime? _dataConclusao;
    public DateTime? DataConclusao
    {
        get => _dataConclusao;
        set
        {
            if (_dataConclusao == value)
            {
                return;
            }

            _dataConclusao = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(DescricaoData));
        }
    }

    private bool _concluida;
    public bool Concluida
    {
        get => _concluida;
        set
        {
            if (_concluida == value)
            {
                return;
            }

            _concluida = value;
            DataConclusao = value ? DateTime.Now : null;
            OnPropertyChanged();
            OnPropertyChanged(nameof(DescricaoData));
        }
    }

    private bool _movendoParaConcluida;
    public bool MovendoParaConcluida
    {
        get => _movendoParaConcluida;
        set
        {
            if (_movendoParaConcluida == value)
            {
                return;
            }

            _movendoParaConcluida = value;
            OnPropertyChanged();
        }
    }

    private DateTime? _inicioMovimentoConclusao;
    public DateTime? InicioMovimentoConclusao
    {
        get => _inicioMovimentoConclusao;
        set
        {
            if (_inicioMovimentoConclusao == value)
            {
                return;
            }

            _inicioMovimentoConclusao = value;
            OnPropertyChanged();
        }
    }

    public string DescricaoData =>
        Concluida && DataConclusao.HasValue
            ? $"Concluída em {DataConclusao.Value:dd/MM HH:mm}"
            : $"Criada em {DataCriacao:dd/MM/yyyy HH:mm}";

    public string PrioridadeDescricao => Prioridade?.ToUpperInvariant() switch
    {
        "A" => "Alta",
        "M" => "Média",
        "B" => "Baixa",
        _ => "Sem prioridade"
    };

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? prop = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
}
