using System.Collections.ObjectModel;

public static class EnumerableExtensions
{
    public static IEnumerable<T> Page<T>(this IEnumerable<T> source, int pageNumber, int pageSize)
    {
        if (pageNumber < 1)
            throw new ArgumentOutOfRangeException(nameof(pageNumber));
        if (pageSize < 1)
            throw new ArgumentOutOfRangeException(nameof(pageSize));

        return ReadPage();

        IEnumerable<T> ReadPage()
        {
            long skip = (long)(pageNumber - 1) * pageSize;
            int taken = 0;
            foreach (var item in source)
            {
                if (skip-- > 0)
                    continue;
                yield return item;
                if (++taken == pageSize)
                    yield break;
            }
        }
    }

    public static T? FindById<T>(this IEnumerable<T> source, int id) where T : IHasId
    {
        foreach (var item in source)
            if (item.Id == id)
                return item;
        return default;
    }

    public static IReadOnlyDictionary<int, T> ToIdDictionary<T>(this IEnumerable<T> source) where T : IHasId
    {
        var result = new Dictionary<int, T>();
        foreach (var item in source)
            result.Add(item.Id, item);
        return new ReadOnlyDictionary<int, T>(result);
    }
}
