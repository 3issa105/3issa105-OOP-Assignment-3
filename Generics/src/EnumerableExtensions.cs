using System.Collections.ObjectModel;

namespace Generics;

public static class EnumerableExtensions
{
    public static IEnumerable<T> Page<T>(this IEnumerable<T> source, int pageNumber, int pageSize)
    {
        if (source is null)
            throw new ArgumentNullException(nameof(source));
        if (pageNumber < 1)
            throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number must be at least 1.");
        if (pageSize < 1)
            throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be at least 1.");

        return PageIterator(source, pageNumber, pageSize);
    }

    private static IEnumerable<T> PageIterator<T>(IEnumerable<T> source, int pageNumber, int pageSize)
    {
        var skipCount = (pageNumber - 1) * pageSize;
        var index = 0;
        var yielded = 0;

        foreach (var item in source)
        {
            if (index >= skipCount)
            {
                yield return item;
                yielded++;

                if (yielded == pageSize)
                    yield break;
            }
            index++;
        }
    }

    public static T? FindById<T>(this IEnumerable<T> source, int id) where T : IHasId
    {
        if (source is null)
            throw new ArgumentNullException(nameof(source));

        foreach (var item in source)
        {
            if (item.Id == id)
                return item;
        }
        return default;
    }

    public static IReadOnlyDictionary<int, T> ToIdDictionary<T>(this IEnumerable<T> source) where T : IHasId
    {
        if (source is null)
            throw new ArgumentNullException(nameof(source));

        var dict = new Dictionary<int, T>();
        foreach (var item in source)
        {
            dict.Add(item.Id, item);
        }
        return new ReadOnlyDictionary<int, T>(dict);
    }
}
