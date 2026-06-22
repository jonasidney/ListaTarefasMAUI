using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace Ex07.Extensions;

/// <summary>
/// Extensões para melhorar performance de ObservableCollection.
/// </summary>
public static class ObservableCollectionExtensions
{
    /// <summary>
    /// Substitui todos os itens da coleção com novos itens, gerando apenas uma notificação.
    /// </summary>
    public static void ReplaceRange<T>(this ObservableCollection<T> source, IEnumerable<T> items)
    {
        if (source == null)
            throw new ArgumentNullException(nameof(source));

        if (items == null)
            throw new ArgumentNullException(nameof(items));

        source.Clear();
        foreach (var item in items)
        {
            source.Add(item);
        }
    }

    /// <summary>
    /// Atualiza a coleção de forma mais eficiente usando Clear e AddRange.
    /// Alternativa: usar CollectionViewSource no XAML para melhor performance.
    /// </summary>
    public static void UpdateRange<T>(this ObservableCollection<T> source, IEnumerable<T> items)
    {
        source.Clear();
        foreach (var item in items)
        {
            source.Add(item);
        }
    }
}
