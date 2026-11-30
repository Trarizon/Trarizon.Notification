namespace Trarizon.Notification;

public delegate void CollectionChangedEventHandler<in TCollection, T>(TCollection sender, CollectionChangedEventArgs<T> e);

public interface INotifyCollectionChangedResettable<T>
{
    CollectionChangedEventArgs<T> GetResetEventArgs();
}

public interface INotifyCollectionChanged<T>
{
    event CollectionChangedEventHandler<INotifyCollectionChanged<T>, T>? CollectionChanged;
}

public interface INotifyCollectionChanged<out TCollection, T> : INotifyCollectionChanged<T>
    where TCollection : class, INotifyCollectionChanged<TCollection, T>
{
    new event CollectionChangedEventHandler<TCollection, T>? CollectionChanged;

    event CollectionChangedEventHandler<INotifyCollectionChanged<T>, T>? INotifyCollectionChanged<T>.CollectionChanged
    {
        add => CollectionChanged += value;
        remove => CollectionChanged -= value;
    }
}

public interface INotifyCollectionChangedResettable<out TCollection, T> : INotifyCollectionChanged<TCollection, T>, INotifyCollectionChangedResettable<T>
    where TCollection : class, INotifyCollectionChanged<TCollection, T>
{ }
