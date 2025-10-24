using System;

struct Point
{
    public double X;
    public double Y;
}

class Program
{
    static void Main()
    {
        Point p1, p2;
        Console.Write("Enter X1: "); p1.X = double.Parse(Console.ReadLine()!);
        Console.Write("Enter Y1: "); p1.Y = double.Parse(Console.ReadLine()!);
        Console.Write("Enter X2: "); p2.X = double.Parse(Console.ReadLine()!);
        Console.Write("Enter Y2: "); p2.Y = double.Parse(Console.ReadLine()!);

        double d = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));
        Console.WriteLine("Distance: " + d);
    }
}
