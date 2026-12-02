namespace Trarizon.Notification;

public static class CollectionChangedRegistration
{
    public static void RegisterCollectionChanged<TEventHandler>(this INotifyCollectionChanged<TEventHandler> collection, TEventHandler handler)
        where TEventHandler : MulticastDelegate
    {
        collection.AddCollectionChangedEventHandler(handler);
    }
}