namespace Trarizon.Notification;

public readonly struct PropertyChangedRegistration<T> where T : INotifyPropertyChanged<T>
{
    private readonly T _target;
    private readonly Action<T, PropertyChangedEventArgs> _handler;

    internal PropertyChangedRegistration(T target, Action<T, PropertyChangedEventArgs> handler)
    {
        _target = target;
        _handler = handler;
    }

    public void Invoke() => _handler(_target, PropertyChangedEventArgs.All);

    public void Dispose()
    {
        _target.PropertyChanged -= _handler;
    }
}

public static class PropertyChangedRegistration
{
    public static PropertyChangedRegistration<T> RegisterPropertyChanged<T>(this T self, Action<T, PropertyChangedEventArgs> handler)
        where T : INotifyPropertyChanged<T>
    {
        self.PropertyChanged += handler;
        return new PropertyChangedRegistration<T>(self, handler);
    }

    public static PropertyChangedRegistration<T> RegisterPropertyChangedAndInvoke<T>(this T self, Action<T, PropertyChangedEventArgs> handler)
        where T : INotifyPropertyChanged<T>
    {
        self.PropertyChanged += handler;
        handler(self, PropertyChangedEventArgs.All);
        return new PropertyChangedRegistration<T>(self, handler);
    }
}