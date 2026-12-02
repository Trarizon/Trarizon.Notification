namespace Trarizon.Notification;

public interface INotifyCollectionChanged<TEventHandler>
{
    void AddCollectionChangedEventHandler(TEventHandler handler);
    void RemoveCollectionChangedEventHandler(TEventHandler handler);
}
