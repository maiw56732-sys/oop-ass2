using System;

struct Rectangle
{
    private double width;
    private double height;

    public double Width
    {
        get { return width; }
        set
        {
            if (value < 0)
                Console.WriteLine("Error: Width cannot be negative");
            else
                width = value;
        }
    }

    public double Height
    {
        get { return height; }
        set
        {
            if (value < 0)
                Console.WriteLine("Error: Height cannot be negative");
            else
                height = value;
        }
    }

    public double Area
    {
        get { return width * height; }
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Width: {width}, Height: {height}, Area: {Area}");
    }
}

class Program
{
    static void Main()
    {
        Rectangle r = new Rectangle();
        r.Width = 5;
        r.Height = 7;
        r.DisplayInfo();
    }
}
