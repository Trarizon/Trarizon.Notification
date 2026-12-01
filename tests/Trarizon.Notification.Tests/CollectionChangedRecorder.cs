using Trarizon.Notification.Collections;

namespace Trarizon.Notification.Tests;

internal sealed class CollectionChangedRecorder<T>
{
    public List<CollectionChangeRecord<T>> Records { get; } = [];

    public void OnCollectionChanged(ObservableList<T> sender, ObservableListChangedEventArgs<T> e)
    {
        Records.Add(new CollectionChangeRecord<T>(
            e.Action,
            e.OldIndex,
            e.NewIndex,
            e.OldItems.ToArray(),
            e.NewItems.ToArray(),
            e.AddedItems.ToArray(),
            e.RemovedItems.ToArray()));
    }
}

internal sealed record CollectionChangeRecord<T>(
    CollectionChangedAction Action,
    int OldIndex,
    int NewIndex,
    T[] OldItems,
    T[] NewItems,
    T[] AddedItems,
    T[] RemovedItems);