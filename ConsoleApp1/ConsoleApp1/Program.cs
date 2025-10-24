using System;

struct Person
{
    public string Name;
    public int Age;
}

class Program
{
    static void Main()
    {
        Person[] people = new Person[3];
        people[0].Name = "Ali"; people[0].Age = 22;
        people[1].Name = "Sara"; people[1].Age = 25;
        people[2].Name = "Omar"; people[2].Age = 30;

        foreach (var p in people)
            Console.WriteLine($"Name: {p.Name}, Age: {p.Age}");
    }
}
