using Generics;

var studentStore = new Store<Student>();
studentStore.Add(new Student(1, "Ahmed"));
studentStore.Add(new Student(2, "Mona"));
studentStore.Add(new Student(3, "Omar"));
studentStore.Add(new Student(4, "Nour"));
studentStore.Add(new Student(5, "Youssef"));

var courseStore = new Store<Course>();
courseStore.Add(new Course(101, "C# Basics", 1000m));
courseStore.Add(new Course(102, "OOP & Patterns", 1500m));
courseStore.Add(new Course(103, "Generics & Collections", 1800m));

Console.WriteLine("=== Get one of each by Id ===");
Console.WriteLine(studentStore.GetById(3));
Console.WriteLine(courseStore.GetById(102));

Console.WriteLine();
Console.WriteLine("=== Duplicate Id check ===");
try
{
    studentStore.Add(new Student(3, "Duplicate"));
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Caught expected exception: {ex.Message}");
}

Console.WriteLine();
Console.WriteLine("=== Students Page 2 (size 2) ===");
foreach (var student in studentStore.GetAll().Page(2, 2))
{
    Console.WriteLine(student);
}

Console.WriteLine();
Console.WriteLine("=== FindById on plain List<Course> ===");
var plainCourses = new List<Course>
{
    new(201, "Databases", 1400m),
    new(202, "ASP.NET Core", 2000m),
    new(203, "Unit Testing", 1300m)
};
Console.WriteLine(plainCourses.FindById(202));

var courseMap = plainCourses.ToIdDictionary();
Console.WriteLine($"Course dictionary lookup (203): {courseMap[203]}");

// new Store<string>(); // must NOT compile
