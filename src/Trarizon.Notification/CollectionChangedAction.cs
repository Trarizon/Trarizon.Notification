namespace Trarizon.Notification;

public enum CollectionChangedAction
{
    Reset,  // No old items
    Replace, // OldItems are removed, NewItems are added

    // Reorder, no items removed or added, first bit is 1
    Move = CollectionChangedActionExtensions.Reorder,
    Sort,
    Reverse,
}

internal static class CollectionChangedActionExtensions
{
    internal const CollectionChangedAction Reorder = (CollectionChangedAction)int.MinValue;
    internal static bool IsReorder(this CollectionChangedAction action) => (action & Reorder) != 0;
}
