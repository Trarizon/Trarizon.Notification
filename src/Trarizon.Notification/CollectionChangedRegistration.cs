namespace Trarizon.Notification;

public readonly struct CollectionChangedRegistration<TCollection, T>
    where TCollection : class, INotifyCollectionChanged<TCollection, T>
{
    internal readonly INotifyCollectionChanged<TCollection, T> _collection;
    internal readonly CollectionChangedEventHandler<TCollection, T> _action;
    internal CollectionChangedRegistration(INotifyCollectionChanged<TCollection, T> collection, CollectionChangedEventHandler<TCollection, T> action)
    {
        _collection = collection;
        _action = action;
    }

    public void Unregister() => _collection.CollectionChanged -= _action;
}

public static class CollectionChangedRegistration
{
    public static CollectionChangedRegistration<TCollection, T> RegisterCollectionChanged<TCollection, T>(INotifyCollectionChanged<TCollection, T> collection, CollectionChangedEventHandler<TCollection, T> action)
        where TCollection : class, INotifyCollectionChanged<TCollection, T>
    {
        collection.CollectionChanged += action;
        return new(collection, action);
    }

    public static CollectionChangedRegistration<TCollection, T> RegisterCollectionChangedAndInvoke<TCollection, T>(INotifyCollectionChangedResettable<TCollection, T> collection, CollectionChangedEventHandler<TCollection, T> action)
        where TCollection : class, INotifyCollectionChanged<TCollection, T>
    {
        collection.CollectionChanged += action;
        action.Invoke((TCollection)collection, collection.GetResetEventArgs());
        return new(collection, action);
    }
}