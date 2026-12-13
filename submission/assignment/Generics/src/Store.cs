public class Store<T> where T : IHasId
{
    private readonly Dictionary<int, T> items = new();

    public void Add(T item)
    {
        if (!items.TryAdd(item.Id, item))
            throw new ArgumentException($"Id {item.Id} already exists.");
    }

    public T? GetById(int id) => items.TryGetValue(id, out var item) ? item : default;

    public IEnumerable<T> GetAll() => items.Values;

    public void Remove(int id) => items.Remove(id);
}
