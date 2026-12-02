namespace Trarizon.Notification.Registrations;

internal sealed class CollectionNotificationRegistration<TEventHandler> : NotificationRegistrationBase, INotificationRegistration<INotifyCollectionChanged<TEventHandler>, TEventHandler>
    where TEventHandler : MulticastDelegate
{
    private INotifyCollectionChanged<TEventHandler> _target;
    private TEventHandler _handler;

    internal CollectionNotificationRegistration(INotifyCollectionChanged<TEventHandler> target, TEventHandler handler)
    {
        _target = target;
        _handler = handler;
        _target.AddCollectionChangedEventHandler(_handler);
    }

    public void Append(TEventHandler handler)
    {
        _handler = (TEventHandler)Delegate.Combine(_handler, handler);
    }

    public void Update(INotifyCollectionChanged<TEventHandler> target, TEventHandler handler)
    {
        Unregister();

        _target = target;
        _handler = handler;

        if (_target is not null)
        {
            _target.AddCollectionChangedEventHandler(_handler);
        }
    }

    protected override void UnregisterSelf()
    {
        if (_target is not null)
        {
            _target.RemoveCollectionChangedEventHandler(_handler);
        }
    }
}
