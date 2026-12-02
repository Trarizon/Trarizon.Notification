namespace Trarizon.Notification.Registrations;

public sealed class PropertyNotificationRegistration<T> : NotificationRegistrationBase, INotificationRegistration<T, Action<T, PropertyChangedEventArgs, NotificationRegistrationToken>>
    where T : INotifyPropertyChanged<T>
{
    private T _target;
    private Action<T, PropertyChangedEventArgs, NotificationRegistrationToken> _handler;

    internal PropertyNotificationRegistration(T target, Action<T, PropertyChangedEventArgs, NotificationRegistrationToken> handler)
    {
        _target = target;
        _handler = handler;
        _target.PropertyChanged += Invoke;
    }

    private void Invoke(T? sender, PropertyChangedEventArgs e)
    {
        unchecked
        {
            _version++;
        }

        _handler?.Invoke(_target, e, new(this));
    }

    internal void Invoke(PropertyChangedEventArgs e)
        => Invoke(_target, e);

    public void Append(Action<T, PropertyChangedEventArgs, NotificationRegistrationToken> handler)
    {
        _handler = handler;
    }

    public void Update(T target, Action<T, PropertyChangedEventArgs, NotificationRegistrationToken> handler)
    {
        Unregister();

        _target = target;
        _handler = handler;

        if (_target is not null)
        {
            _target.PropertyChanged += Invoke;
        }
    }

    protected override void UnregisterSelf()
    {
        if (_target is not null)
        {
            _target.PropertyChanged -= Invoke;
            _target = default!;
        }
    }
}
