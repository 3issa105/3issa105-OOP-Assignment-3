namespace Generics;

public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public Student(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public override string ToString() => $"Student({Id}: {Name})";
}
