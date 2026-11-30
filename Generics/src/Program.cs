using Generics;

var students = new Store<Student>();
students.Add(new Student(1, "Ahmed"));
students.Add(new Student(2, "Sara"));

var courses = new Store<Course>();
courses.Add(new Course(101, "C# Fundamentals", 1200m));

Console.WriteLine(students.GetById(1));
Console.WriteLine(courses.GetById(101));
