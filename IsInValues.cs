using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;

public static class IsInValues
{
    public static bool IsIn<T>(this T obj, params T[] values)
    {
        foreach (T val in values)
        {
            if (val.Equals(obj)) return true;
        }
        return false;
    }

    public static bool IsInReadOnly<T>(this T obj, params ReadOnlySpan<T> values)
    {
        foreach (T val in values)
        {
            if (val.Equals(obj)) return true;
        }
        return false;
    }
    public static bool IsInReadOnlyConstrained<T>(this T obj, params ReadOnlySpan<T> values)
        where T : IEquatable<T>
    {
        foreach (T val in values)
        {
            if (val.Equals(obj)) return true;
        }
        return false;
    }
    public static bool IsInSpanContains<T>(this T obj, params ReadOnlySpan<T> values)
        where T : IEquatable<T>
    {
        return values.IndexOf(obj) > 0;
    }
}