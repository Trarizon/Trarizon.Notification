namespace Trarizon.Notification;

public interface INotifyPropertyChanged<TSelf> where TSelf : INotifyPropertyChanged<TSelf>
{
    event Action<TSelf, PropertyChangedEventArgs>? PropertyChanged;
}
