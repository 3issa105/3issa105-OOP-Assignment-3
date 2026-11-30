using Generics;

var store = new StudentStore();
store.Add(new Student(1, "Ahmed"));
store.Add(new Student(2, "Sara"));

Console.WriteLine(store.GetById(1));
Console.WriteLine($"Total students: {store.GetAll().Count}");
store.Remove(1);
Console.WriteLine($"After removing 1: {store.GetById(1)?.ToString() ?? "null"}");
