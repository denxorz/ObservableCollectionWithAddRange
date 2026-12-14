using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace Denxorz.ObservableCollectionWithAddRange;

/// <summary>
/// A <see cref="ObservableCollection{T}"/> with <see cref="AddRange"/> and <see cref="ClearAndAddRange"/> method.
/// These methods only give one CollectionChanged event of type Reset, instead of one event per change.
/// </summary>
public class ObservableCollectionWithAddRange<T> : ObservableCollection<T>
{
    private bool _isChanging;

    /// <summary>
    /// Add given list of objects to the collection.
    /// </summary>
    public void AddRange(IEnumerable<T> list) => ChangeRange(list, AppendItems);

    /// <summary>
    /// Clears collection, and then adds all given objects to the collection.
    /// </summary>
    public void ClearAndAddRange(IEnumerable<T> list) => ChangeRange(list, ReplaceItems);

    private void ChangeRange(IEnumerable<T> list, Action<T[]> updateItems)
    {
        if (list is null)
        {
            throw new ArgumentNullException(nameof(list));
        }

        EnsureCanMutate();

        T[] items = list.ToArray();
        _isChanging = true;

        try
        {
            using (BlockReentrancy())
            {
                updateItems(items);
                OnPropertyChanged(new PropertyChangedEventArgs(nameof(Count)));
                OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
                OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
            }
        }
        finally
        {
            _isChanging = false;
        }
    }

    private void AppendItems(T[] items)
    {
        foreach (T item in items)
        {
            Items.Add(item);
        }
    }

    private void ReplaceItems(T[] items)
    {
        Items.Clear();
        AppendItems(items);
    }

    private void EnsureCanMutate()
    {
        CheckReentrancy();

        if (_isChanging)
        {
            throw new InvalidOperationException("ObservableCollection is in the process of changing.");
        }
    }
}