
using System;

abstract class Shape
{
    public abstract double GetArea();
}

class Circle : Shape
{
    public double radius;

    public Circle(double radius)
    {
        this.radius = radius;
    }

    public override double GetArea()
    {
        return Math.PI * radius * radius;
    }
}

class Rectangle : Shape
{
    public double width;
    public double height;

    public Rectangle(double width, double height)
    {
        this.width = width;
        this.height = height;
    }

    public override double GetArea()
    {
        return width * height;
    }
}

class Program
{
    static void Main()
    {
        Shape[] shapes = new Shape[]
        {
            new Circle(5),
            new Rectangle(4, 6),
            new Circle(3),
            new Rectangle(10, 8)
        };

        Shape biggest = shapes[0];

        foreach (Shape shape in shapes)
        {
            if (shape.GetArea() > biggest.GetArea())
            {
                biggest = shape;
            }
        }

        Console.WriteLine("Самая большая площадь: " + biggest.GetArea());
    }
}
