namespace Trarizon.Notification.Collections;

public static class CollectionBuilders
{
    public static ObservableList<T> CreateObservableList<T>(ReadOnlySpan<T> values)
    {
        return new ObservableList<T>(values);
    }

    public static ObservableList<T> CreateObservableList<T>(int capacity, ReadOnlySpan<T> items)
    {
        var list = new ObservableList<T>(capacity);
        list.AddRange(items);
        return list;
    }
}
