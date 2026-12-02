using System.Collections;
using FluentAssertions;
using Trarizon.Notification.Collections;
using Xunit;

namespace Trarizon.Notification.Tests;

public class ObservableListTests
{
    // ---------------- Constructors ----------------

    [Fact]
    public void Constructor_CreatesEmptyList()
    {
        var list = new ObservableList<int>();

        list.Count.Should().Be(0);
        list.Should().BeEmpty();
    }

    [Fact]
    public void Constructor_WithCapacity_CreatesEmptyList()
    {
        var list = new ObservableList<int>(16);

        list.Count.Should().Be(0);
        list.Should().BeEmpty();
    }

    [Fact]
    public void Constructor_WithItems_CopiesItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Count.Should().Be(3);
        list.Should().Equal(1, 2, 3);
    }

    // ---------------- Add ----------------

    [Fact]
    public void Add_AppendsItems()
    {
        var list = new ObservableList<int>();

        list.Add(1);
        list.Add(2);
        list.Add(3);

        list.Count.Should().Be(3);
        list.Should().Equal(1, 2, 3);
    }

    [Fact]
    public void Add_ManyItems_GrowsUnderlyingStorage()
    {
        var list = new ObservableList<int>(0);

        for (int i = 0; i < 100; i++)
            list.Add(i);

        list.Count.Should().Be(100);
        list.Should().Equal(Enumerable.Range(0, 100));
    }

    // ---------------- AddRange ----------------

    [Fact]
    public void AddRange_WithCollection_AppendsItems()
    {
        var list = new ObservableList<int>(new[] { 1 });

        list.AddRange(new[] { 2, 3, 4 });

        list.Should().Equal(1, 2, 3, 4);
    }

    [Fact]
    public void AddRange_WithLazyEnumerable_AppendsItems()
    {
        var list = new ObservableList<int>();

        list.AddRange(Yield(1, 2, 3));

        list.Should().Equal(1, 2, 3);

        static IEnumerable<int> Yield(params int[] values)
        {
            foreach (var value in values)
                yield return value;
        }
    }

    [Fact]
    public void AddRange_WithSpan_AppendsItems()
    {
        var list = new ObservableList<int>();

        list.AddRange(new[] { 1, 2, 3 }.AsSpan());

        list.Should().Equal(1, 2, 3);
    }

    [Fact]
    public void AddRange_WithEmpty_DoesNothing()
    {
        var list = new ObservableList<int>(new[] { 1 });

        list.AddRange(Array.Empty<int>());
        list.AddRange(ReadOnlySpan<int>.Empty);

        list.Should().Equal(1);
    }

    // ---------------- Insert ----------------

    [Fact]
    public void Insert_AtBeginning()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Insert(0, 9);

        list.Should().Equal(9, 1, 2, 3);
    }

    [Fact]
    public void Insert_InMiddle()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Insert(1, 9);

        list.Should().Equal(1, 9, 2, 3);
    }

    [Fact]
    public void Insert_AtEnd()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Insert(3, 9);

        list.Should().Equal(1, 2, 3, 9);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(4)]
    public void Insert_InvalidIndex_Throws(int index)
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        Action act = () => list.Insert(index, 9);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    // ---------------- InsertRange ----------------

    [Fact]
    public void InsertRange_WithCollection_InsertsItems()
    {
        var list = new ObservableList<int>(new[] { 1, 4 });

        list.InsertRange(1, new[] { 2, 3 });

        list.Should().Equal(1, 2, 3, 4);
    }

    [Fact]
    public void InsertRange_WithLazyEnumerable_InsertsItems()
    {
        var list = new ObservableList<int>(new[] { 1, 4 });

        list.InsertRange(1, Yield(2, 3));

        list.Should().Equal(1, 2, 3, 4);

        static IEnumerable<int> Yield(params int[] values)
        {
            foreach (var value in values)
                yield return value;
        }
    }

    [Fact]
    public void InsertRange_WithSpan_InsertsItems()
    {
        var list = new ObservableList<int>(new[] { 1, 4 });

        list.InsertRange(1, new[] { 2, 3 }.AsSpan());

        list.Should().Equal(1, 2, 3, 4);
    }

    [Fact]
    public void InsertRange_WithEmpty_DoesNothing()
    {
        var list = new ObservableList<int>(new[] { 1, 2 });

        list.InsertRange(1, Array.Empty<int>());
        list.InsertRange(1, ReadOnlySpan<int>.Empty);

        list.Should().Equal(1, 2);
    }

    [Fact]
    public void InsertRange_WithSelf_InsertsCopy()
    {
        var list = new ObservableList<int>(new[] { 1, 2 });

        list.InsertRange(0, list);

        list.Should().Equal(1, 2, 1, 2);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(4)]
    public void InsertRange_InvalidIndex_Throws(int index)
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        Action act = () => list.InsertRange(index, new[] { 9 });

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    // ---------------- RemoveAt ----------------

    [Fact]
    public void RemoveAt_RemovesFirstItem()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.RemoveAt(0);

        list.Count.Should().Be(2);
        list.Should().Equal(2, 3);
    }

    [Fact]
    public void RemoveAt_RemovesMiddleItem()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.RemoveAt(1);

        list.Should().Equal(1, 3);
    }

    [Fact]
    public void RemoveAt_RemovesLastItem()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.RemoveAt(2);

        list.Should().Equal(1, 2);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(3)]
    public void RemoveAt_InvalidIndex_Throws(int index)
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        Action act = () => list.RemoveAt(index);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    // ---------------- Remove ----------------

    [Fact]
    public void Remove_ExistingItem_ReturnsTrue()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Remove(2).Should().BeTrue();

        list.Should().Equal(1, 3);
    }

    [Fact]
    public void Remove_MissingItem_ReturnsFalse()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Remove(4).Should().BeFalse();

        list.Should().Equal(1, 2, 3);
    }

    // ---------------- RemoveRange ----------------

    [Fact]
    public void RemoveRange_RemovesItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4, 5 });

        list.RemoveRange(1, 3);

        list.Should().Equal(1, 5);
    }

    [Fact]
    public void RemoveRange_WholeList_ClearsList()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.RemoveRange(0, 3);

        list.Should().BeEmpty();
    }

    [Fact]
    public void RemoveRange_ZeroLength_DoesNothing()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.RemoveRange(1, 0);

        list.Should().Equal(1, 2, 3);
    }

    [Theory]
    [InlineData(-1, 1)]
    [InlineData(1, -1)]
    [InlineData(0, 4)]
    [InlineData(3, 3)]
    public void RemoveRange_InvalidRange_Throws(int start, int length)
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        Action act = () => list.RemoveRange(start, length);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    // ---------------- RemoveAll ----------------

    [Fact]
    public void RemoveAll_RemovesMatchingItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4, 5, 6 });

        list.RemoveAll(x => x % 2 == 0);

        list.Should().Equal(1, 3, 5);
    }

    [Fact]
    public void RemoveAll_WithState_RemovesMatchingItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4 });

        list.RemoveAll(2, static (threshold, x) => x > threshold);

        list.Should().Equal(1, 2);
    }

    [Fact]
    public void RemoveAll_AllMatch_ClearsList()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.RemoveAll(_ => true);

        list.Should().BeEmpty();
    }

    [Fact]
    public void RemoveAll_NoMatch_KeepsList()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.RemoveAll(_ => false);

        list.Should().Equal(1, 2, 3);
    }

    // ---------------- Clear ----------------

    [Fact]
    public void Clear_RemovesAllItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Clear();

        list.Count.Should().Be(0);
        list.Should().BeEmpty();
    }

    [Fact]
    public void Clear_EmptyList_DoesNothing()
    {
        var list = new ObservableList<int>();

        list.Clear();

        list.Should().BeEmpty();
    }

    // ---------------- Indexer ----------------

    [Fact]
    public void Indexer_Get_ReturnsItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list[0].Should().Be(1);
        list[1].Should().Be(2);
        list[2].Should().Be(3);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(3)]
    public void Indexer_Get_InvalidIndex_Throws(int index)
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        Func<int> act = () => list[index];

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void Indexer_Set_ReplacesItem()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list[1] = 9;

        list.Count.Should().Be(3);
        list.Should().Equal(1, 9, 3);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(3)]
    public void Indexer_Set_InvalidIndex_Throws(int index)
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        Action act = () => list[index] = 9;

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    // ---------------- Replace ----------------

    [Fact]
    public void Replace_SameLength_ReplacesItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4 });

        list.Replace(1, 2, new[] { 9, 8 }.AsSpan());

        list.Should().Equal(1, 9, 8, 4);
    }

    [Fact]
    public void Replace_Shorter_RemovesExtraItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4, 5 });

        list.Replace(1, 3, new[] { 9 }.AsSpan());

        list.Should().Equal(1, 9, 5);
    }

    [Fact]
    public void Replace_Longer_InsertsExtraItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Replace(1, 1, new[] { 9, 8, 7 }.AsSpan());

        list.Should().Equal(1, 9, 8, 7, 3);
    }

    [Fact]
    public void Replace_EmptyWithItems_InsertsItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Replace(1, 0, new[] { 9, 8 }.AsSpan());

        list.Should().Equal(1, 9, 8, 2, 3);
    }

    [Fact]
    public void Replace_ItemsWithEmpty_RemovesItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Replace(1, 2, ReadOnlySpan<int>.Empty);

        list.Should().Equal(1);
    }

    [Fact]
    public void Replace_Nothing_DoesNothing()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Replace(1, 0, ReadOnlySpan<int>.Empty);

        list.Should().Equal(1, 2, 3);
    }

    [Fact]
    public void Replace_Tail_SameLength_ReplacesTail()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Replace(1, 2, new[] { 9, 8 }.AsSpan());

        list.Should().Equal(1, 9, 8);
    }

    [Fact]
    public void Replace_Tail_Longer_AppendsItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Replace(2, 1, new[] { 9, 8, 7 }.AsSpan());

        list.Should().Equal(1, 2, 9, 8, 7);
    }

    [Fact]
    public void Replace_Tail_Shorter_RemovesTail()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4 });

        list.Replace(1, 3, new[] { 9 }.AsSpan());

        list.Should().Equal(1, 9);
    }

    [Fact]
    public void Replace_WithOverlappingSourceSpan_ReplacesItems()
    {
        var list = new ObservableList<int>(16);
        list.AddRange(Yield(1, 2, 3, 4));

        list.Replace(2, 1, list.AsSpan());

        list.Should().Equal(1, 2, 1, 2, 3, 4, 4);

        static IEnumerable<int> Yield(params int[] values)
        {
            foreach (var value in values)
                yield return value;
        }
    }

    [Fact]
    public void Replace_ReferenceType_Middle_ReplacesItems()
    {
        var list = new ObservableList<string>(new[] { "a", "b", "c", "d" });

        list.Replace(1, 2, new[] { "x", "y", "z" }.AsSpan());

        list.Should().Equal("a", "x", "y", "z", "d");
    }

    // ---------------- Replace whole list ----------------

    [Fact]
    public void ReplaceWholeList_WithCollection_ReplacesAllItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Replace(new[] { 9, 8 });

        list.Should().Equal(9, 8);
    }

    [Fact]
    public void ReplaceWholeList_WithLazyEnumerable_ReplacesAllItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Replace(Yield(9, 8));

        list.Should().Equal(9, 8);

        static IEnumerable<int> Yield(params int[] values)
        {
            foreach (var value in values)
                yield return value;
        }
    }

    [Fact]
    public void ReplaceWholeList_WithSpan_ReplacesAllItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Replace(new[] { 9, 8 }.AsSpan());

        list.Should().Equal(9, 8);
    }

    [Fact]
    public void ReplaceWholeList_WithMoreItems_GrowsStorage()
    {
        var list = new ObservableList<int>(new[] { 1 });

        list.Replace(Enumerable.Range(0, 100));

        list.Should().Equal(Enumerable.Range(0, 100));
    }

    [Fact]
    public void ReplaceWholeList_WithEmptyCollection_ClearsList()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Replace(Array.Empty<int>());

        list.Should().BeEmpty();
    }

    [Fact]
    public void ReplaceWholeList_WithEmptySpan_ClearsList()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Replace(ReadOnlySpan<int>.Empty);

        list.Should().BeEmpty();
    }

    [Fact]
    public void ReplaceWholeList_EmptyList_AddsItems()
    {
        var list = new ObservableList<int>();

        list.Replace(new[] { 1, 2, 3 });

        list.Should().Equal(1, 2, 3);
    }

    [Fact]
    public void ReplaceWholeList_ReferenceType_ReplacesAllItems()
    {
        var list = new ObservableList<string>(new[] { "a", "b", "c", "d" });

        list.Replace(new[] { "x" });

        list.Should().Equal("x");
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, -1)]
    [InlineData(0, 4)]
    [InlineData(3, 1)]
    public void Replace_InvalidRange_Throws(int index, int length)
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        Action act = () => list.Replace(index, length, new[] { 9 }.AsSpan());

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    // ---------------- Replace range with IEnumerable ----------------

    [Fact]
    public void ReplaceEnumerable_SameLength_ReplacesItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4 });

        list.Replace(1, 2, new[] { 9, 8 });

        list.Should().Equal(1, 9, 8, 4);
    }

    [Fact]
    public void ReplaceEnumerable_Longer_InsertsExtraItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Replace(1, 1, new[] { 9, 8, 7 });

        list.Should().Equal(1, 9, 8, 7, 3);
    }

    [Fact]
    public void ReplaceEnumerable_Shorter_RemovesExtraItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4, 5 });

        list.Replace(1, 3, new[] { 9 });

        list.Count.Should().Be(3);
        list.Should().Equal(1, 9, 5);
    }

    [Fact]
    public void ReplaceEnumerable_Empty_RemovesItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Replace(1, 2, Array.Empty<int>());

        list.Should().Equal(1);
    }

    [Fact]
    public void ReplaceEnumerable_ZeroLength_InsertsItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Replace(1, 0, new[] { 9, 8 });

        list.Should().Equal(1, 9, 8, 2, 3);
    }

    [Fact]
    public void ReplaceEnumerable_LazySameLength_ReplacesItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4 });

        list.Replace(1, 2, Yield(9, 8));

        list.Should().Equal(1, 9, 8, 4);
    }

    [Fact]
    public void ReplaceEnumerable_LazyLonger_InsertsExtraItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Replace(1, 1, Yield(9, 8, 7));

        list.Should().Equal(1, 9, 8, 7, 3);
    }

    [Fact]
    public void ReplaceEnumerable_LazyShorter_RemovesExtraItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4, 5 });

        list.Replace(1, 3, Yield(9));

        list.Count.Should().Be(3);
        list.Should().Equal(1, 9, 5);
    }

    [Fact]
    public void ReplaceEnumerable_LazyEmpty_RemovesItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Replace(1, 2, Yield<int>());

        list.Should().Equal(1);
    }

    [Fact]
    public void ReplaceEnumerable_LazyZeroLength_InsertsItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Replace(1, 0, Yield(9, 8));

        list.Should().Equal(1, 9, 8, 2, 3);
    }

    [Fact]
    public void ReplaceEnumerable_TailSameLength_ReplacesTail()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Replace(1, 2, new[] { 9, 8 });

        list.Should().Equal(1, 9, 8);
    }

    [Fact]
    public void ReplaceEnumerable_TailLonger_AppendsItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Replace(2, 1, new[] { 9, 8, 7 });

        list.Should().Equal(1, 2, 9, 8, 7);
    }

    [Fact]
    public void ReplaceEnumerable_TailShorter_RemovesTail()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4 });

        list.Replace(1, 3, new[] { 9 });

        list.Should().Equal(1, 9);
    }

    [Fact]
    public void ReplaceEnumerable_TailEmpty_RemovesTail()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Replace(1, 2, Array.Empty<int>());

        list.Should().Equal(1);
    }

    [Fact]
    public void ReplaceEnumerable_TailLazyLonger_AppendsItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Replace(2, 1, Yield(9, 8, 7));

        list.Should().Equal(1, 2, 9, 8, 7);
    }

    [Fact]
    public void ReplaceEnumerable_TailLazyShorter_RemovesTail()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4 });

        list.Replace(1, 3, Yield(9));

        list.Should().Equal(1, 9);
    }

    [Fact]
    public void ReplaceEnumerable_WithSelf_ReplacesItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4 });

        list.Replace(1, 2, list);

        list.Should().Equal(1, 1, 2, 3, 4, 4);
    }

    [Fact]
    public void ReplaceEnumerable_WithSelfAtTail_ReplacesTail()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Replace(2, 1, list);

        list.Should().Equal(1, 2, 1, 2, 3);
    }

    [Fact]
    public void ReplaceEnumerable_LargeSource_GrowsStorage()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Replace(1, 1, Enumerable.Range(0, 100));

        list.Should().Equal(new[] { 1 }.Concat(Enumerable.Range(0, 100)).Append(3));
    }

    [Fact]
    public void ReplaceEnumerable_LazyLargeSource_GrowsStorage()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Replace(1, 1, Yield(Enumerable.Range(0, 100).ToArray()));

        list.Should().Equal(new[] { 1 }.Concat(Enumerable.Range(0, 100)).Append(3));
    }

    [Fact]
    public void ReplaceEnumerable_ReferenceType_ReplacesItems()
    {
        var list = new ObservableList<string>(new[] { "a", "b", "c", "d" });

        list.Replace(1, 2, new[] { "x", "y", "z" });

        list.Should().Equal("a", "x", "y", "z", "d");
    }

    [Fact]
    public void ReplaceEnumerable_EmptyList_InsertsItems()
    {
        var list = new ObservableList<int>();

        list.Replace(0, 0, new[] { 1, 2, 3 });

        list.Should().Equal(1, 2, 3);
    }

    [Fact]
    public void ReplaceEnumerable_EmptyListEmptyItems_DoesNothing()
    {
        var list = new ObservableList<int>();

        list.Replace(0, 0, Array.Empty<int>());

        list.Should().BeEmpty();
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, -1)]
    [InlineData(0, 4)]
    [InlineData(3, 1)]
    public void ReplaceEnumerable_InvalidRange_Throws(int index, int length)
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        Action act = () => list.Replace(index, length, new[] { 9 });

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    private static IEnumerable<T> Yield<T>(params T[] items)
    {
        foreach (var item in items)
            yield return item;
    }
    // ---------------- Move ----------------

    [Fact]
    public void Move_Forward_MovesItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4, 5 });

        list.Move(0, 2, 2);

        list.Should().Equal(3, 4, 1, 2, 5);
    }

    [Fact]
    public void Move_Backward_MovesItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4, 5 });

        list.Move(2, 0, 2);

        list.Should().Equal(3, 4, 1, 2, 5);
    }

    [Fact]
    public void Move_ZeroLength_DoesNothing()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Move(0, 2, 0);

        list.Should().Equal(1, 2, 3);
    }

    [Fact]
    public void Move_SameIndex_DoesNothing()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        list.Move(1, 1, 1);

        list.Should().Equal(1, 2, 3);
    }

    [Theory]
    [InlineData(-1, 0, 1)]
    [InlineData(0, -1, 1)]
    [InlineData(0, 0, -1)]
    [InlineData(2, 0, 2)]
    [InlineData(0, 2, 2)]
    public void Move_InvalidRange_Throws(int from, int to, int length)
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        Action act = () => list.Move(from, to, length);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    // ---------------- Sort ----------------

    [Fact]
    public void Sort_Default_SortsList()
    {
        var list = new ObservableList<int>(new[] { 3, 1, 2 });

        list.Sort();

        list.Should().Equal(1, 2, 3);
    }

    [Fact]
    public void Sort_WithComparer_SortsList()
    {
        var list = new ObservableList<int>(new[] { 1, 3, 2 });

        list.Sort(Comparer<int>.Create((x, y) => y.CompareTo(x)));

        list.Should().Equal(3, 2, 1);
    }

    [Fact]
    public void Sort_Range_SortsOnlyRange()
    {
        var list = new ObservableList<int>(new[] { 5, 3, 1, 4, 2 });

        list.Sort(1, 3);

        list.Should().Equal(5, 1, 3, 4, 2);
    }

    [Fact]
    public void Sort_SingleItem_DoesNothing()
    {
        var list = new ObservableList<int>(new[] { 2, 1 });

        list.Sort(0, 1);

        list.Should().Equal(2, 1);
    }

    [Theory]
    [InlineData(-1, 1)]
    [InlineData(1, -1)]
    [InlineData(0, 4)]
    public void Sort_InvalidRange_Throws(int start, int count)
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });

        Action act = () => list.Sort(start, count);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    // ---------------- Lookup / Copy ----------------

    [Fact]
    public void IndexOf_FindsItems()
    {
        var list = new ObservableList<string>(new[] { "a", "b", "c" });

        list.IndexOf("b").Should().Be(1);
        list.IndexOf("z").Should().Be(-1);
    }

    [Fact]
    public void Contains_ChecksItems()
    {
        var list = new ObservableList<string>(new[] { "a", "b", "c" });

        list.Contains("c").Should().BeTrue();
        list.Contains("z").Should().BeFalse();
    }

    [Fact]
    public void CopyTo_CopiesItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        var array = new int[5];

        list.CopyTo(array, 1);

        array.Should().Equal(0, 1, 2, 3, 0);
    }

    [Fact]
    public void IsReadOnly_IsFalse()
    {
        ICollection<int> collection = new ObservableList<int>();

        collection.IsReadOnly.Should().BeFalse();
    }
    // ---------------- Enumerator ----------------

    [Fact]
    public void GetEnumerator_YieldsItemsInOrder()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4 });

        EnumerateByStruct(list).Should().Equal(1, 2, 3, 4);
    }

    [Fact]
    public void GetEnumerator_MatchesIndexer()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4 });
        var items = EnumerateByStruct(list);

        items.Should().HaveCount(list.Count);
        for (var i = 0; i < items.Length; i++)
            items[i].Should().Be(list[i]);
    }

    [Fact]
    public void Enumerator_IsValueType()
    {
        typeof(ObservableList<int>.Enumerator).IsValueType.Should().BeTrue();
        typeof(ObservableList<string>.Enumerator).IsValueType.Should().BeTrue();
    }

    [Fact]
    public void Enumerator_OnEmptyList_YieldsNothing()
    {
        var list = new ObservableList<int>();
        var enumerator = list.GetEnumerator();

        enumerator.MoveNext().Should().BeFalse();
        enumerator.Current.Should().Be(0);
    }

    [Fact]
    public void Enumerator_CurrentBeforeMoveNext_IsDefault()
    {
        var list = new ObservableList<string>(new[] { "a", "b" });
        var enumerator = list.GetEnumerator();

        enumerator.Current.Should().BeNull();
    }

    [Fact]
    public void Enumerator_CurrentAfterEnd_IsDefault()
    {
        var list = new ObservableList<string>(new[] { "a" });
        var enumerator = list.GetEnumerator();

        while (enumerator.MoveNext()) { }

        enumerator.Current.Should().BeNull();
    }

    [Fact]
    public void Enumerator_MoveNextAfterEnd_KeepsReturningFalse()
    {
        var list = new ObservableList<int>(new[] { 1 });
        var enumerator = list.GetEnumerator();

        enumerator.MoveNext().Should().BeTrue();
        enumerator.MoveNext().Should().BeFalse();
        enumerator.MoveNext().Should().BeFalse();
    }

    [Fact]
    public void Enumerator_Reset_RestartsEnumeration()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        var enumerator = (IEnumerator)list.GetEnumerator();

        var first = new List<int>();
        while (enumerator.MoveNext())
            first.Add((int)enumerator.Current!);

        enumerator.Reset();

        var second = new List<int>();
        while (enumerator.MoveNext())
            second.Add((int)enumerator.Current!);

        first.Should().Equal(1, 2, 3);
        second.Should().Equal(1, 2, 3);
    }

    [Fact]
    public void Enumerator_NonGenericInterface_YieldsBoxedItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        var enumerator = (IEnumerator)list.GetEnumerator();

        var items = new List<int>();
        while (enumerator.MoveNext())
            items.Add((int)enumerator.Current!);

        items.Should().Equal(1, 2, 3);
    }

    [Fact]
    public void Enumerator_GenericInterface_YieldsItems()
    {
        IEnumerable<int> enumerable = new ObservableList<int>(new[] { 1, 2, 3 });

        enumerable.Should().Equal(1, 2, 3);
    }

    [Fact]
    public void Enumerator_WorksWithLinq()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4 });

        list.Where(i => i % 2 == 0).Should().Equal(2, 4);
        list.Select(i => i * 2).Should().Equal(2, 4, 6, 8);
        list.Reverse().Should().Equal(4, 3, 2, 1);
    }

    [Fact]
    public void Enumerator_InstancesAreIndependent()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        var a = list.GetEnumerator();
        var b = list.GetEnumerator();

        a.MoveNext().Should().BeTrue();
        a.Current.Should().Be(1);
        b.MoveNext().Should().BeTrue();
        b.Current.Should().Be(1);
        a.MoveNext().Should().BeTrue();
        a.Current.Should().Be(2);
        b.MoveNext().Should().BeTrue();
        b.Current.Should().Be(2);
    }

    [Fact]
    public void Enumerator_WithNullItems_YieldsNulls()
    {
        var list = new ObservableList<string?>(new[] { "a", null, "c" });

        EnumerateByStruct(list).Should().Equal("a", null, "c");
    }

    [Fact]
    public void EnumerateDuringAddRange_IncludesAddedItems()
    {
        var list = new ObservableList<int>(new[] { 1 });
        var captures = CaptureEventEnumerations(list);

        list.AddRange(new[] { 2, 3 });

        captures.Should().ContainSingle();
        captures[0].Should().Equal(1, 2, 3);
    }

    [Fact]
    public void EnumerateDuringRemoveAt_ExcludesRemovedItem()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4 });
        var captures = CaptureEventEnumerations(list);

        list.RemoveAt(1);

        captures.Should().ContainSingle();
        captures[0].Should().Equal(1, 3, 4);
    }

    [Fact]
    public void EnumerateDuringRemoveRange_ExcludesRemovedItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4, 5 });
        var captures = CaptureEventEnumerations(list);

        list.RemoveRange(1, 2);

        captures.Should().ContainSingle();
        captures[0].Should().Equal(1, 4, 5);
    }

    [Fact]
    public void EnumerateDuringRemoveRangeAtStart_ExcludesRemovedItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4, 5 });
        var captures = CaptureEventEnumerations(list);

        list.RemoveRange(0, 2);

        captures.Should().ContainSingle();
        captures[0].Should().Equal(3, 4, 5);
    }

    [Fact]
    public void EnumerateDuringRemoveRangeAtEnd_ExcludesRemovedItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4, 5 });
        var captures = CaptureEventEnumerations(list);

        list.RemoveRange(3, 2);

        captures.Should().ContainSingle();
        captures[0].Should().Equal(1, 2, 3);
    }

    [Fact]
    public void EnumerateDuringRemoveAll_ExcludesRemovedItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4, 5, 6 });
        var captures = CaptureEventEnumerations(list);

        list.RemoveAll(i => i % 2 == 0);

        // RemoveAll 的通知是逐段发出的, 每次事件内看到的都是"已移除段被跳过"的当前逻辑视图
        captures.Should().HaveCount(3);
        captures[0].Should().Equal(1, 3, 4, 5, 6);
        captures[1].Should().Equal(1, 3, 5, 6);
        captures[2].Should().Equal(1, 3, 5);
    }

    [Fact]
    public void EnumerateDuringClear_YieldsNothing()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        var captures = CaptureEventEnumerations(list);

        list.Clear();

        captures.Should().ContainSingle();
        captures[0].Should().BeEmpty();
    }

    [Fact]
    public void EnumerateDuringReplaceAll_YieldsNewItems()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        var captures = CaptureEventEnumerations(list);

        list.Replace(new[] { 9, 8 });

        captures.Should().ContainSingle();
        captures[0].Should().Equal(9, 8);
    }

    [Fact]
    public void EnumerateDuringReplaceAllWithEmpty_YieldsNothing()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        var captures = CaptureEventEnumerations(list);

        list.Replace(Array.Empty<int>());

        captures.Should().ContainSingle();
        captures[0].Should().BeEmpty();
    }

    [Fact]
    public void EnumerateDuringReplaceSpanWithEmpty_YieldsNothing()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3 });
        var captures = CaptureEventEnumerations(list);

        list.Replace(ReadOnlySpan<int>.Empty);

        captures.Should().ContainSingle();
        captures[0].Should().BeEmpty();
    }

    [Fact]
    public void EnumerateDuringMove_YieldsNewOrder()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4 });
        var captures = CaptureEventEnumerations(list);

        list.Move(0, 2, 1);

        captures.Should().ContainSingle();
        captures[0].Should().Equal(2, 3, 1, 4);
    }

    [Fact]
    public void EnumerateDuringSort_YieldsSortedItems()
    {
        var list = new ObservableList<int>(new[] { 3, 1, 2 });
        var captures = CaptureEventEnumerations(list);

        list.Sort();

        captures.Should().ContainSingle();
        captures[0].Should().Equal(1, 2, 3);
    }

    [Fact]
    public void EnumerateDuringEvent_AgreesWithIndexerAndCopyTo()
    {
        var list = new ObservableList<int>(new[] { 1, 2, 3, 4 });
        var count = -1;
        var enumerated = Array.Empty<int>();
        var byIndexer = Array.Empty<int>();
        var copied = Array.Empty<int>();

        list.CollectionChanged += (sender, _) =>
        {
            count = sender.Count;
            enumerated = EnumerateByStruct(sender);
            byIndexer = Enumerable.Range(0, sender.Count).Select(i => sender[i]).ToArray();
            copied = new int[sender.Count];
            sender.CopyTo(copied, 0);
        };

        list.RemoveAt(1);

        count.Should().Be(3);
        enumerated.Should().Equal(1, 3, 4);
        byIndexer.Should().Equal(1, 3, 4);
        copied.Should().Equal(1, 3, 4);
    }

    private static T[] EnumerateByStruct<T>(ObservableList<T> list)
    {
        var enumerator = list.GetEnumerator();
        var items = new List<T>();
        while (enumerator.MoveNext())
            items.Add(enumerator.Current);
        return items.ToArray();
    }

    private static List<T[]> CaptureEventEnumerations<T>(ObservableList<T> list)
    {
        var captures = new List<T[]>();
        list.CollectionChanged += (sender, _) => captures.Add(EnumerateByStruct(sender));
        return captures;
    }
}