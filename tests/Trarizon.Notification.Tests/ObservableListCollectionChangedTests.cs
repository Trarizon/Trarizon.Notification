using FluentAssertions;
using Trarizon.Notification.Collections;
using Xunit;

namespace Trarizon.Notification.Tests;

public class ObservableListCollectionChangedTests
{
    private static CollectionChangedRecorder<T> Attach<T>(ObservableList<T> list)
    {
        var recorder = new CollectionChangedRecorder<T>();
        list.CollectionChanged += recorder.OnCollectionChanged;
        return recorder;
    }

    // ---------------- Add / AddRange ----------------

    [Fact]
    public void Add_RaisesAddNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 2 });
        var recorder = Attach(list);

        list.Add(3);

        recorder.Records.Should().HaveCount(1);
        var record = recorder.Records[0];
        record.Action.Should().Be(CollectionChangedAction.Replace);
        record.OldIndex.Should().Be(2);
        record.NewIndex.Should().Be(2);
        record.OldItems.Should().BeEmpty();
        record.NewItems.Should().Equal(3);
        record.AddedItems.Should().Equal(3);
        record.RemovedItems.Should().BeEmpty();
    }

    [Fact]
    public void AddRange_WithCollection_RaisesSingleNotification()
    {
        var list = new ObservableList<int>(new[] { 1 });
        var recorder = Attach(list);

        list.AddRange(new[] { 2, 3, 4 });

        recorder.Records.Should().HaveCount(1);
        var record = recorder.Records[0];
        record.OldIndex.Should().Be(1);
        record.NewIndex.Should().Be(1);
        record.OldItems.Should().BeEmpty();
        record.NewItems.Should().Equal(2, 3, 4);
    }

    [Fact]
    public void AddRange_WithLazyEnumerable_RaisesSingleNotification()
    {
        var list = new ObservableList<int>();
        var recorder = Attach(list);

        list.AddRange(Yield(1, 2, 3));

        recorder.Records.Should().HaveCount(1);
        recorder.Records[0].NewItems.Should().Equal(1, 2, 3);

        static IEnumerable<int> Yield(params int[] values)
        {
            foreach (var value in values)
                yield return value;
        }
    }

    [Fact]
    public void AddRange_WithEmpty_RaisesNoNotification()
    {
        var list = new ObservableList<int>(new[] { 1 });
        var recorder = Attach(list);

        list.AddRange(Array.Empty<int>());
        list.AddRange(ReadOnlySpan<int>.Empty);

        recorder.Records.Should().BeEmpty();
    }

    // ---------------- Insert / InsertRange ----------------

    [Fact]
    public void Insert_RaisesAddNotificationAtIndex()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        var recorder = Attach(list);

        list.Insert(1, 9);

        recorder.Records.Should().HaveCount(1);
        var record = recorder.Records[0];
        record.Action.Should().Be(CollectionChangedAction.Replace);
        record.OldIndex.Should().Be(1);
        record.NewIndex.Should().Be(1);
        record.OldItems.Should().BeEmpty();
        record.NewItems.Should().Equal(9);
    }

    [Fact]
    public void InsertRange_WithCollection_RaisesSingleNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 4 });
        var recorder = Attach(list);

        list.InsertRange(1, new[] { 2, 3 });

        recorder.Records.Should().HaveCount(1);
        var record = recorder.Records[0];
        record.OldIndex.Should().Be(1);
        record.NewIndex.Should().Be(1);
        record.OldItems.Should().BeEmpty();
        record.NewItems.Should().Equal(2, 3);
    }

    [Fact]
    public void InsertRange_WithSpan_RaisesSingleNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 4 });
        var recorder = Attach(list);

        list.InsertRange(1, new[] { 2, 3 }.AsSpan());

        recorder.Records.Should().HaveCount(1);
        recorder.Records[0].NewItems.Should().Equal(2, 3);
    }

    [Fact]
    public void InsertRange_WithEmpty_RaisesNoNotification()
    {
        var list = new ObservableList<int>(new[] { 1 });
        var recorder = Attach(list);

        list.InsertRange(1, Array.Empty<int>());
        list.InsertRange(1, ReadOnlySpan<int>.Empty);

        recorder.Records.Should().BeEmpty();
    }

    // ---------------- Indexer ----------------

    [Fact]
    public void IndexerSet_RaisesReplaceNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        var recorder = Attach(list);

        list[1] = 9;

        recorder.Records.Should().HaveCount(1);
        var record = recorder.Records[0];
        record.Action.Should().Be(CollectionChangedAction.Replace);
        record.OldIndex.Should().Be(1);
        record.NewIndex.Should().Be(1);
        record.OldItems.Should().Equal(2);
        record.NewItems.Should().Equal(9);
        record.AddedItems.Should().Equal(9);
        record.RemovedItems.Should().Equal(2);
    }

    // ---------------- Remove / RemoveRange ----------------

    [Fact]
    public void RemoveAt_RaisesRemoveNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        var recorder = Attach(list);

        list.RemoveAt(1);

        recorder.Records.Should().HaveCount(1);
        var record = recorder.Records[0];
        record.Action.Should().Be(CollectionChangedAction.Replace);
        record.OldIndex.Should().Be(1);
        record.NewIndex.Should().Be(1);
        record.OldItems.Should().Equal(2);
        record.NewItems.Should().BeEmpty();
        record.AddedItems.Should().BeEmpty();
        record.RemovedItems.Should().Equal(2);
    }

    [Fact]
    public void Remove_ExistingItem_RaisesRemoveNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        var recorder = Attach(list);

        list.Remove(3);

        recorder.Records.Should().HaveCount(1);
        recorder.Records[0].OldItems.Should().Equal(3);
        recorder.Records[0].RemovedItems.Should().Equal(3);
    }

    [Fact]
    public void Remove_MissingItem_RaisesNoNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        var recorder = Attach(list);

        list.Remove(4);

        recorder.Records.Should().BeEmpty();
    }

    [Fact]
    public void RemoveRange_RaisesRemoveNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4, 5 });
        var recorder = Attach(list);

        list.RemoveRange(1, 3);

        recorder.Records.Should().HaveCount(1);
        var record = recorder.Records[0];
        record.Action.Should().Be(CollectionChangedAction.Replace);
        record.OldIndex.Should().Be(1);
        record.NewIndex.Should().Be(1);
        record.OldItems.Should().Equal(2, 3, 4);
        record.NewItems.Should().BeEmpty();
    }

    [Fact]
    public void RemoveRange_ZeroLength_RaisesNoNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        var recorder = Attach(list);

        list.RemoveRange(1, 0);

        recorder.Records.Should().BeEmpty();
    }

    // ---------------- RemoveAll ----------------

    [Fact]
    public void RemoveAll_RaisesNotificationForEachContiguousRange()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4, 5, 6 });
        var recorder = Attach(list);

        list.RemoveAll(x => x % 2 == 0);

        recorder.Records.Should().HaveCount(3);
        recorder.Records[0].OldIndex.Should().Be(1);
        recorder.Records[0].OldItems.Should().Equal(2);
        recorder.Records[1].OldIndex.Should().Be(2);
        recorder.Records[1].OldItems.Should().Equal(4);
        recorder.Records[2].OldIndex.Should().Be(3);
        recorder.Records[2].OldItems.Should().Equal(6);
    }

    [Fact]
    public void RemoveAll_Contiguous_RaisesSingleNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4 });
        var recorder = Attach(list);

        list.RemoveAll(x => x > 1);

        recorder.Records.Should().HaveCount(1);
        recorder.Records[0].OldIndex.Should().Be(1);
        recorder.Records[0].OldItems.Should().Equal(2, 3, 4);
    }

    [Fact]
    public void RemoveAll_NoMatch_RaisesNoNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        var recorder = Attach(list);

        list.RemoveAll(_ => false);

        recorder.Records.Should().BeEmpty();
    }

    // ---------------- Clear ----------------

    [Fact]
    public void Clear_RaisesRemoveNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        var recorder = Attach(list);

        list.Clear();

        recorder.Records.Should().HaveCount(1);
        var record = recorder.Records[0];
        record.Action.Should().Be(CollectionChangedAction.Replace);
        record.OldIndex.Should().Be(0);
        record.OldItems.Should().Equal(1, 2, 3);
        record.NewItems.Should().BeEmpty();
    }

    [Fact]
    public void Clear_EmptyList_RaisesNoNotification()
    {
        var list = new ObservableList<int>();
        var recorder = Attach(list);

        list.Clear();

        recorder.Records.Should().BeEmpty();
    }

    // ---------------- Replace / Move / Sort ----------------

    [Fact]
    public void Replace_RaisesReplaceNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4 });
        var recorder = Attach(list);

        list.Replace(1, 2, new[] { 9, 8, 7 }.AsSpan());

        recorder.Records.Should().HaveCount(1);
        var record = recorder.Records[0];
        record.Action.Should().Be(CollectionChangedAction.Replace);
        record.OldIndex.Should().Be(1);
        record.NewIndex.Should().Be(1);
        record.OldItems.Should().Equal(2, 3);
        record.NewItems.Should().Equal(9, 8, 7);
    }

    [Fact]
    public void Replace_Tail_RaisesReplaceNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4 });
        var recorder = Attach(list);

        list.Replace(2, 2, new[] { 9 }.AsSpan());

        recorder.Records.Should().HaveCount(1);
        var record = recorder.Records[0];
        record.Action.Should().Be(CollectionChangedAction.Replace);
        record.OldIndex.Should().Be(2);
        record.NewIndex.Should().Be(2);
        record.OldItems.Should().Equal(3, 4);
        record.NewItems.Should().Equal(9);
    }

    [Fact]
    public void ReplaceWholeList_WithCollection_RaisesReplaceNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        var recorder = Attach(list);

        list.Replace(new[] { 9, 8 });

        recorder.Records.Should().HaveCount(1);
        var record = recorder.Records[0];
        record.Action.Should().Be(CollectionChangedAction.Replace);
        record.OldIndex.Should().Be(0);
        record.NewIndex.Should().Be(0);
        record.OldItems.Should().Equal(1, 2, 3);
        record.NewItems.Should().Equal(9, 8);
        record.RemovedItems.Should().Equal(1, 2, 3);
        record.AddedItems.Should().Equal(9, 8);
    }

    [Fact]
    public void ReplaceWholeList_WithSpan_RaisesReplaceNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        var recorder = Attach(list);

        list.Replace(new[] { 9, 8 }.AsSpan());

        recorder.Records.Should().HaveCount(1);
        var record = recorder.Records[0];
        record.Action.Should().Be(CollectionChangedAction.Replace);
        record.OldItems.Should().Equal(1, 2, 3);
        record.NewItems.Should().Equal(9, 8);
    }

    [Fact]
    public void ReplaceWholeList_WithEmptyCollection_RaisesRemoveNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        var recorder = Attach(list);

        list.Replace(Array.Empty<int>());

        recorder.Records.Should().HaveCount(1);
        var record = recorder.Records[0];
        record.OldItems.Should().Equal(1, 2, 3);
        record.NewItems.Should().BeEmpty();
    }

    [Fact]
    public void ReplaceWholeList_NotificationSeesNewItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        var countDuringEvent = -1;
        var itemsDuringEvent = Array.Empty<int>();

        list.CollectionChanged += (sender, _) =>
        {
            countDuringEvent = sender.Count;
            itemsDuringEvent = sender.ToArray();
        };

        list.Replace(new[] { 9, 8 });

        countDuringEvent.Should().Be(2);
        itemsDuringEvent.Should().Equal(9, 8);
    }

    // ---------------- Replace range with IEnumerable ----------------

    [Fact]
    public void ReplaceEnumerable_RaisesReplaceNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4 });
        var recorder = Attach(list);

        list.Replace(1, 2, new[] { 9, 8, 7 });

        recorder.Records.Should().HaveCount(1);
        var record = recorder.Records[0];
        record.Action.Should().Be(CollectionChangedAction.Replace);
        record.OldIndex.Should().Be(1);
        record.NewIndex.Should().Be(1);
        record.OldItems.Should().Equal(2, 3);
        record.NewItems.Should().Equal(9, 8, 7);
        record.RemovedItems.Should().Equal(2, 3);
        record.AddedItems.Should().Equal(9, 8, 7);
    }

    [Fact]
    public void ReplaceEnumerable_LazyLonger_RaisesSingleReplaceNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4 });
        var recorder = Attach(list);

        list.Replace(1, 2, Yield(9, 8, 7, 6));

        recorder.Records.Should().HaveCount(1);
        var record = recorder.Records[0];
        record.Action.Should().Be(CollectionChangedAction.Replace);
        record.OldIndex.Should().Be(1);
        record.NewIndex.Should().Be(1);
        record.OldItems.Should().Equal(2, 3);
        record.NewItems.Should().Equal(9, 8, 7, 6);
        record.RemovedItems.Should().Equal(2, 3);
        record.AddedItems.Should().Equal(9, 8, 7, 6);
    }

    [Fact]
    public void ReplaceEnumerable_LazyShorter_RaisesSingleReplaceNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4, 5 });
        var recorder = Attach(list);

        list.Replace(1, 3, Yield(9));

        recorder.Records.Should().HaveCount(1);
        var record = recorder.Records[0];
        record.Action.Should().Be(CollectionChangedAction.Replace);
        record.OldIndex.Should().Be(1);
        record.NewIndex.Should().Be(1);
        record.OldItems.Should().Equal(2, 3, 4);
        record.NewItems.Should().Equal(9);
    }

    [Fact]
    public void ReplaceEnumerable_Tail_RaisesReplaceNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        var recorder = Attach(list);

        list.Replace(1, 2, new[] { 9, 8 });

        recorder.Records.Should().HaveCount(1);
        var record = recorder.Records[0];
        record.Action.Should().Be(CollectionChangedAction.Replace);
        record.OldIndex.Should().Be(1);
        record.NewIndex.Should().Be(1);
        record.OldItems.Should().Equal(2, 3);
        record.NewItems.Should().Equal(9, 8);
    }

    [Fact]
    public void ReplaceEnumerable_ZeroLength_RaisesAddNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 2 });
        var recorder = Attach(list);

        list.Replace(1, 0, new[] { 9, 8 });

        recorder.Records.Should().HaveCount(1);
        var record = recorder.Records[0];
        record.Action.Should().Be(CollectionChangedAction.Replace);
        record.OldIndex.Should().Be(1);
        record.NewIndex.Should().Be(1);
        record.OldItems.Should().BeEmpty();
        record.NewItems.Should().Equal(9, 8);
        record.RemovedItems.Should().BeEmpty();
        record.AddedItems.Should().Equal(9, 8);
    }

    [Fact]
    public void ReplaceEnumerable_EmptyItems_RaisesRemoveNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        var recorder = Attach(list);

        list.Replace(1, 2, Array.Empty<int>());

        recorder.Records.Should().HaveCount(1);
        var record = recorder.Records[0];
        record.Action.Should().Be(CollectionChangedAction.Replace);
        record.OldItems.Should().Equal(2, 3);
        record.NewItems.Should().BeEmpty();
    }

    [Fact]
    public void ReplaceEnumerable_NotificationSeesUpdatedList()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4 });
        var countDuringEvent = -1;
        var itemsDuringEvent = Array.Empty<int>();

        list.CollectionChanged += (sender, _) =>
        {
            countDuringEvent = sender.Count;
            itemsDuringEvent = sender.ToArray();
        };

        list.Replace(1, 2, Yield(9, 8, 7));

        countDuringEvent.Should().Be(5);
        itemsDuringEvent.Should().Equal(1, 9, 8, 7, 4);
    }

    [Fact]
    public void ReplaceEnumerable_LazyShorter_NotificationSeesUpdatedList()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4, 5 });
        var countDuringEvent = -1;
        var itemsDuringEvent = Array.Empty<int>();

        list.CollectionChanged += (sender, _) =>
        {
            countDuringEvent = sender.Count;
            itemsDuringEvent = sender.ToArray();
        };

        list.Replace(1, 3, Yield(9));

        countDuringEvent.Should().Be(3);
        itemsDuringEvent.Should().Equal(1, 9, 5);
    }

    private static IEnumerable<T> Yield<T>(params T[] items)
    {
        foreach (var item in items)
            yield return item;
    }
    [Fact]
    public void Move_RaisesMoveNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4, 5 });
        var recorder = Attach(list);

        list.Move(0, 2, 2);

        recorder.Records.Should().HaveCount(1);
        var record = recorder.Records[0];
        record.Action.Should().Be(CollectionChangedAction.Move);
        record.OldIndex.Should().Be(0);
        record.NewIndex.Should().Be(2);
        record.OldItems.Should().Equal(1, 2);
        record.NewItems.Should().Equal(1, 2);
        record.AddedItems.Should().BeEmpty();
        record.RemovedItems.Should().BeEmpty();
    }

    [Fact]
    public void Sort_RaisesSortNotification()
    {
        var list = new ObservableList<int>(new[] { 3, 1, 2 });
        var recorder = Attach(list);

        list.Sort();

        recorder.Records.Should().HaveCount(1);
        var record = recorder.Records[0];
        record.Action.Should().Be(CollectionChangedAction.Sort);
        record.OldIndex.Should().Be(0);
        record.NewIndex.Should().Be(0);
        record.OldItems.Should().Equal(1, 2, 3);
        record.NewItems.Should().Equal(1, 2, 3);
    }

    // ---------------- Reset ----------------

    [Fact]
    public void GetResetEventArgs_ReturnsResetNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        // INotifyCollectionChangedResettable<ObservableList<int>, int> resettable = list;

        // var e = resettable.GetResetEventArgs();
        var e = ObservableListChangedEventArgs<int>.Reset(list.AsSpan());

        e.Action.Should().Be(CollectionChangedAction.Reset);
        e.OldItems.IsEmpty.Should().BeTrue();
        e.NewItems.ToArray().Should().Equal(1, 2, 3);
    }

    [Fact]
    public void RegisterCollectionChangedAndInvoke_InvokesResetNotification()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        var recorder = new CollectionChangedRecorder<int>();

        // var registration = CollectionChangedRegistration.RegisterCollectionChangedAndInvoke(list, recorder.OnCollectionChanged);

        // recorder.Records.Should().HaveCount(1);
        // recorder.Records[0].Action.Should().Be(CollectionChangedAction.Reset);
        // recorder.Records[0].NewItems.Should().Equal(1, 2, 3);

        // registration.Unregister();
        // list.Add(4);

        // recorder.Records.Should().HaveCount(1);
    }

    // ---------------- State during notification ----------------

    [Fact]
    public void Add_NotificationSeesItemAdded()
    {
        var list = new ObservableList<int>(new[] { 1, 2 });
        int countDuringEvent = -1;
        list.CollectionChanged += (_, _) => countDuringEvent = list.Count;

        list.Add(3);

        countDuringEvent.Should().Be(3);
    }

    [Fact]
    public void RemoveAt_NotificationSeesListWithoutRemovedItem()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4 });
        int countDuringEvent = -1;
        int[] itemsDuringEvent = [];
        list.CollectionChanged += (_, _) =>
        {
            countDuringEvent = list.Count;
            itemsDuringEvent = list.ToArray();
        };

        list.RemoveAt(1);

        countDuringEvent.Should().Be(3);
        itemsDuringEvent.Should().Equal(1, 3, 4);
        list.Should().Equal(1, 3, 4);
    }

    [Fact]
    public void RemoveRange_NotificationSeesListWithoutRemovedItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4, 5 });
        int countDuringEvent = -1;
        int[] itemsDuringEvent = [];
        list.CollectionChanged += (_, _) =>
        {
            countDuringEvent = list.Count;
            itemsDuringEvent = list.ToArray();
        };

        list.RemoveRange(1, 2);

        countDuringEvent.Should().Be(3);
        itemsDuringEvent.Should().Equal(1, 4, 5);
        list.Should().Equal(1, 4, 5);
    }

    [Fact]
    public void Clear_NotificationSeesEmptyList()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        int countDuringEvent = -1;
        list.CollectionChanged += (_, _) => countDuringEvent = list.Count;

        list.Clear();

        countDuringEvent.Should().Be(0);
    }

    // ---------------- Exceptions in handlers ----------------

    [Fact]
    public void RemoveAt_HandlerThrows_ListIsStillUpdated()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        list.CollectionChanged += (_, _) => throw new InvalidOperationException("boom");

        Assert.Throws<InvalidOperationException>(() => list.RemoveAt(1));

        list.Count.Should().Be(2);
        list.Should().Equal(1, 3);
    }

    [Fact]
    public void RemoveAll_HandlerThrows_RemovalContinues()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4, 5, 6 });
        list.CollectionChanged += (_, _) => throw new InvalidOperationException("boom");

        Assert.Throws<InvalidOperationException>(() => list.RemoveAll(x => x % 2 == 0));

        list.Should().Equal(1, 3, 5);
    }
}