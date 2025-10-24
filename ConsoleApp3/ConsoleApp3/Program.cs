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
        for (int i = 0; i < 3; i++)
        {
            Console.Write("Enter name: ");
            people[i].Name = Console.ReadLine()!;
            Console.Write("Enter age: ");
            people[i].Age = int.Parse(Console.ReadLine()!);
        }

        Person oldest = people[0];
        foreach (var p in people)
            if (p.Age > oldest.Age) oldest = p;

        Console.WriteLine($"Oldest: {oldest.Name}, Age: {oldest.Age}");
    }
}
