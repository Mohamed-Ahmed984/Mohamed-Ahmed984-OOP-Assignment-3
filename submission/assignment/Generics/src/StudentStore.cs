public class StudentStore
{
    private readonly List<Student> items = new();

    public void Add(Student item) => items.Add(item);

    public Student? GetById(int id)
    {
        foreach (var item in items)
            if (item.Id == id)
                return item;
        return default;
    }

    public IEnumerable<Student> GetAll() => items;

    public void Remove(int id)
    {
        foreach (var item in items)
            if (item.Id == id)
            {
                items.Remove(item);
                return;
            }
    }
}
