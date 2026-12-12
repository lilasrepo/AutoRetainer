// porting-note(api13): TC-only gap-fill, copied from upstream ECommons (bd8644a) for AutoRetainer HEAD.
// The ReadOnlySpan IndexOf overload is TC-only: CS 6966 exposes Submersible.DataPointers as ReadOnlySpan,
// where newer CS returns Span (upstream's overload).
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace ECommons;

public static unsafe partial class GenericHelpers
{
    public static T? SafeSelectNullable<T>(this IReadOnlyList<T> list, int index) where T : struct
    {
        return list == null ? null : index < 0 || index >= list.Count ? null : list[index];
    }

    public static T? SafeSelectNullable<T>(this T[] array, int index) where T : struct
    {
        return index < 0 || index >= array.Length ? null : array[index];
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool ContainsNull<T>(params T[] objects)
    {
        return objects.Any(s => s == null);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool ContainsNull<T>(this IEnumerable<T> objects)
    {
        return objects.Any(s => s == null);
    }

    public static int IndexOf<T>(this Span<T> values, Predicate<T> predicate)
    {
        var ret = -1;
        foreach(var v in values)
        {
            ret++;
            if(predicate(v)) return ret;
        }
        return -1;
    }

    public static int IndexOf<T>(this ReadOnlySpan<T> values, Predicate<T> predicate)
    {
        var ret = -1;
        foreach(var v in values)
        {
            ret++;
            if(predicate(v)) return ret;
        }
        return -1;
    }
}
