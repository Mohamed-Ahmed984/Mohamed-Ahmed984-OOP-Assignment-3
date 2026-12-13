public class CourseStore
{
    private readonly List<Course> items = new();

    public void Add(Course item) => items.Add(item);

    public Course? GetById(int id)
    {
        foreach (var item in items)
            if (item.Id == id)
                return item;
        return default;
    }

    public IEnumerable<Course> GetAll() => items;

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
