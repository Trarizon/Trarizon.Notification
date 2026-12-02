using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Trarizon.Notification.Collections;

namespace Trarizon.Notification.Registrations;

public static class NotificationRegistration
{
    public static PropertyNotificationRegistration<T> RegisterPropertyChanged<T>(this T self, Action<T, PropertyChangedEventArgs, NotificationRegistrationToken> handler)
        where T : notnull, INotifyPropertyChanged<T>
    {
        var binding = new PropertyNotificationRegistration<T>(self, handler);
        return binding;
    }

    public static PropertyNotificationRegistration<T> RegisterPropertyChangedAndInvoke<T>(this T self, Action<T, PropertyChangedEventArgs, NotificationRegistrationToken> handler)
        where T : notnull, INotifyPropertyChanged<T>
    {
        var reg = new PropertyNotificationRegistration<T>(self, handler);
        reg.Invoke(PropertyChangedEventArgs.All);
        return reg;
    }

    public static void RegisterPropertyChangedAndInvoke<T>(this NotificationRegistrationToken token, T property, string propertyName, PropertyChangedEventArgs ownerEventArgs, Action<T, PropertyChangedEventArgs, NotificationRegistrationToken> handler)
        where T : INotifyPropertyChanged<T>
    {
        if (ownerEventArgs.Match(propertyName))
        {
            var reg = token.Registration.AddOrUpdate(propertyName, property, handler);
            handler.Invoke(property, PropertyChangedEventArgs.All, new(reg));
        }
    }

    public static void RegisterPropertyChangedAndInvoke<T>(this NotificationRegistrationToken token, T property, PropertyChangedEventArgs ownerEventArgs, Action<T, PropertyChangedEventArgs, NotificationRegistrationToken> handler, [CallerArgumentExpression(nameof(property))] ReadOnlySpan<char> propertyName = default)
#nullable disable
        where T : INotifyPropertyChanged<T>
#nullable restore
    {
        var idx = propertyName.LastIndexOf('.') + 1;
        var pName = propertyName[idx..];

        if (ownerEventArgs.Match(pName))
        {
            var reg = token.Registration.AddOrUpdate(pName, property, handler);
            handler.Invoke(property, PropertyChangedEventArgs.All, new(reg));
        }
    }

    public static void RegisterCollectionChanged<TEventHandler>(this NotificationRegistrationToken token, INotifyCollectionChanged<TEventHandler> property, PropertyChangedEventArgs ownerEventArgs, TEventHandler handler, [CallerArgumentExpression(nameof(property))] ReadOnlySpan<char> propertyName = default)
        where TEventHandler : MulticastDelegate
    {
        if (ownerEventArgs.Match(propertyName))
        {
            var reg = token.Registration.AddOrUpdate(propertyName, property, handler);
        }
    }

    public static void RegisterCollectionChangedAndInvoke<T>(this NotificationRegistrationToken token, ObservableList<T> property, PropertyChangedEventArgs ownerEventArgs, ObservableListChangedEventHandler<T> handler, [CallerArgumentExpression(nameof(property))] ReadOnlySpan<char> propertyName = default)
    {
        if (ownerEventArgs.Match(propertyName))
        {
            var reg = token.Registration.AddOrUpdate(propertyName, property, handler);
            handler.Invoke(property, ObservableListChangedEventArgs<T>.Reset(property.AsSpan()));
        }
    }
}

public readonly ref struct NotificationRegistrationToken
{
    internal readonly NotificationRegistrationBase Registration;
    internal NotificationRegistrationToken(NotificationRegistrationBase registration)
        => Registration = registration;
}

internal interface INotificationRegistration<T, THandler>
{
    void Append(THandler handler);
    void Update(T target, THandler handler);
}

public abstract class NotificationRegistrationBase
{
    struct RegistrationInfo
    {
        public string PropertyName;
        public uint Version;
        public NotificationRegistrationBase Registration;
    }

    private List<RegistrationInfo>? _children;
    protected uint _version;

    [return: NotNullIfNotNull(nameof(target))]
    private TRegistration? AddOrUpdate<T, THandler, TRegistration>(ReadOnlySpan<char> propertyName, T target, THandler handler, Func<T, THandler, TRegistration> factory)
        where TRegistration : NotificationRegistrationBase, INotificationRegistration<T, THandler>
    {
        if (_children is not null)
        {
            for (int i = 0; i < _children.Count; i++)
            {
                var item = _children[i];
                if (!propertyName.SequenceEqual(item.PropertyName))
                    continue;

                var typed = item.Registration as TRegistration ?? throw new InvalidOperationException($"Registration {item} is not a TRegistration.");

                if (_version == item.Version)
                {
                    typed.Append(handler);
                }
                else
                {
                    typed.Update(target, handler);
                    item.Version = _version;
                }
                return typed;
            }
        }

        // not found, append new registration

        // if property value is null, there's no need to register
        if (target is null)
            return default;

        var reg = factory(target, handler);

        _children ??= new();
        _children.Add(new RegistrationInfo { PropertyName = propertyName.ToString(), Version = _version, Registration = reg });
        return reg;
    }

    [return: NotNullIfNotNull(nameof(target))]
    internal PropertyNotificationRegistration<T>? AddOrUpdate<T>(ReadOnlySpan<char> propertyName, T target, Action<T, PropertyChangedEventArgs, NotificationRegistrationToken> handler)
        where T : INotifyPropertyChanged<T>
        => AddOrUpdate(propertyName, target, handler, static (t, h) => new PropertyNotificationRegistration<T>(t, h));

    [return: NotNullIfNotNull(nameof(target))]
    internal CollectionNotificationRegistration<TEventHandler>? AddOrUpdate<TEventHandler>(ReadOnlySpan<char> propertyName, INotifyCollectionChanged<TEventHandler> target, TEventHandler handler)
        where TEventHandler : MulticastDelegate
        => AddOrUpdate(propertyName, target, handler, static (t, h) => new CollectionNotificationRegistration<TEventHandler>(t, h));

    public void Unregister()
    {
        if (_children is not null)
        {
            foreach (var item in _children)
            {
                item.Registration.Unregister();
            }
            _children.Clear();
        }
        UnregisterSelf();
    }

    protected abstract void UnregisterSelf();
}
