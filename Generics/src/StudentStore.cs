namespace Generics;

public class StudentStore
{
    private readonly List<Student> _students = new();

    public void Add(Student student)
    {
        _students.Add(student);
    }

    public Student? GetById(int id)
    {
        foreach (var student in _students)
        {
            if (student.Id == id)
                return student;
        }
        return null;
    }

    public List<Student> GetAll()
    {
        return _students;
    }

    public bool Remove(int id)
    {
        for (var i = 0; i < _students.Count; i++)
        {
            if (_students[i].Id == id)
            {
                _students.RemoveAt(i);
                return true;
            }
        }
        return false;
    }
}
