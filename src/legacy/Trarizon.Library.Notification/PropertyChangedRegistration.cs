namespace Trarizon.Library.Notification;

// public readonly struct PropertyChangedRegistration<T>(PropertyChangedEventHandler<T> handler)
// {
//     public PropertyChangedEventHandler<T> Handler { get; } = handler;
// }

// public static class PropertyChangedRegistrationExtensions
// {
//     public static PropertyChangedRegistration<T> RegisterPropertyChanged<T>(this T notifyPropertyChanged, PropertyChangedEventHandler<T> handler)
//         where T : INotifyPropertyChanged<T>
//     {
//         notifyPropertyChanged.PropertyChanged += handler;
//         return new PropertyChangedRegistration<T>(handler);
//     }
// }