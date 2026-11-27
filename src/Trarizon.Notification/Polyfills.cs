using System.Collections;

namespace Trarizon.Notification
{
    internal static class Polyfills
    {
        extension(Array)
        {
            public static int MaxLength => 0x7FFFFFC7;
        }

        extension<T>(IEnumerable<T> source)
        {
            public bool TryGetNonEnumeratedCount(out int count)
            {
                if (source is ICollection<T> gc)
                {
                    count = gc.Count;
                    return true;
                }
                if (source is ICollection c)
                {
                    count = c.Count;
                    return true;
                }
                count = 0;
                return false;
            }
        }
    }
}