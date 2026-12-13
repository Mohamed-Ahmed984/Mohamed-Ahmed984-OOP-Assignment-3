var students = new Store<Student>();
string[] names = ["Omar", "Hana", "Ali", "Salma", "Nour"];
for (int i = 0; i < names.Length; i++)
    students.Add(new Student { Id = i + 1, Name = names[i] });

var courses = new Store<Course>();
var list = new List<Course>
{
    new Course { Id = 1, Title = "C#", Price = 500 },
    new Course { Id = 2, Title = "SQL", Price = 400 },
    new Course { Id = 3, Title = "OOP", Price = 450 }
};
foreach (var course in list)
    courses.Add(course);

Console.WriteLine(students.GetById(1)?.Name);
Console.WriteLine(courses.GetById(2)?.Title);
try
{
    students.Add(new Student { Id = 1, Name = "Mona" });
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}

Console.WriteLine("Page 2:");
foreach (var student in students.GetAll().Page(2, 2))
    Console.WriteLine(student.Name);

Console.WriteLine(list.FindById(3)?.Title);
// new Store<string>(); // must NOT compile
