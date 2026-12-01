using System.Buffers;
using System.Diagnostics;

namespace Trarizon.Notification.Collections;

internal static class ArrayHelpers
{
    public static void Grow<T>(ref T[] array, int copyLength, int expectedCapacity)
    {
        Debug.Assert(expectedCapacity > array.Length);
        var newCapacity = GetNextCapacity(array.Length, expectedCapacity);
        var newArray = new T[newCapacity];
        Array.Copy(array, newArray, copyLength);
        array = newArray;
    }

    public static void GrowForInsertion<T>(ref T[] array, int insertStart, int insertLength, int originalCount)
    {
        Debug.Assert(originalCount + insertLength > array.Length);
        var newCapacity = GetNextCapacity(array.Length, originalCount + insertLength);
        var newArray = new T[newCapacity];
        Array.Copy(array, newArray, insertStart);
        Array.Copy(array, insertStart, newArray, insertStart + insertLength, originalCount - insertStart);
        array = newArray;
    }

    public static T[] GrowArray<T>(ref T[] array, int expectedCapacity)
    {
        Debug.Assert(expectedCapacity > array.Length);
        var newCapacity = GetNextCapacity(array.Length, expectedCapacity);
        var newArray = new T[newCapacity];
        var oldArray = array;
        array = newArray;
        return oldArray;
    }

    private static int GetNextCapacity(int currentCapacity, int expectedCapacity)
    {
        var result = currentCapacity == 0 ? 4 : currentCapacity * 2;
        if (result > Array.MaxLength) result = Array.MaxLength;
        if (result < expectedCapacity) result = expectedCapacity;
        return result;
    }

    internal static PooledArray<T> RentAsSpan<T>(this ArrayPool<T> pool, int length, out Span<T> span)
    {
        var array = pool.Rent(length);
        span = array.AsSpan(0, length);
        return new PooledArray<T>(pool, array);
    }

    internal struct PooledArray<T> : IDisposable
    {
        public readonly ArrayPool<T> _pool;
        public readonly T[] _array;

        public PooledArray(ArrayPool<T> pool, T[] array)
        {
            _pool = pool;
            _array = array;
        }

        public void Dispose()
        {
            _pool.Return(_array);
        }
    }
}
