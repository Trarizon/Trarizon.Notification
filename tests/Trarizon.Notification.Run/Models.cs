using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using Trarizon.Notification;
using Trarizon.Notification.Collections;
using Trarizon.Notification.Registrations;

static class Sample
{
    public static void Run(ViewModel vm)
    {
        vm.RegisterPropertyChanged((s, e, t) =>
        {
            if (e.Match(nameof(s.VMName)))
            {
                Console.WriteLine($"VMName changed to {s.VMName}");
            }

            t.RegisterPropertyChangedAndInvoke(s.Model, e, (s, e, t) =>
            {
                if (e.Match(nameof(s.MName)))
                {
                    Console.WriteLine($"MName changed to {s.MName}");
                }

                t.RegisterCollectionChangedAndInvoke(s.Items, e, (s, e) =>
                {
                    Console.WriteLine($"Added {e.AddedItems.ToArray()}. Removed {e.RemovedItems.ToArray()}");
                });
            });

            t.RegisterPropertyChangedAndInvoke(s.NModel, e, (s, e, t) =>
            {
                if (s is null)
                    return;

                if (e.Match(nameof(s.MName)))
                {
                    Console.WriteLine($"MName changed to {s.MName}");
                }
            });
        }).Unregister();
    }

    private static void RegisterNestedPropertyChangedAndInvoke<T>(this NotificationRegistrationToken t, Optional<T> value, PropertyChangedEventArgs e, Action<T, PropertyChangedEventArgs, NotificationRegistrationToken> action)
    {
        // t.RegisterNestedPropertyChangedAndInvoke(value.Value, e, action);
    }
}

class ViewModel : INotifyPropertyChanged<ViewModel>
{
    public event Action<ViewModel, PropertyChangedEventArgs>? PropertyChanged;

    public string VMName { get; set; } = default!;

    public Model Model { get; } = new();

    public Model? NModel { get; }

    public Optional<Model> OptionalModel { get; } = new();
}

struct Optional<T>
{
    public T? Value { get; set; }
    public bool IsSome => Value is not null;
}

class Model : INotifyPropertyChanged<Model>
{
    public event Action<Model, PropertyChangedEventArgs>? PropertyChanged;

    public string MName { get; set; } = default!;

    public ObservableList<Item> Items { get; } = new();
}

class Item : INotifyPropertyChanged<Item>
{
    public event Action<Item, PropertyChangedEventArgs>? PropertyChanged;

    public string IName { get; set; } = default!;
}