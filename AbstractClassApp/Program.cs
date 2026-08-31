namespace AbstractClassApp;

// Abstract base class
public abstract class Shape
{
    public abstract double GetArea();
}

// Derived class Circle implements GetArea()
public class Circle : Shape
{
    public double Radius { get; set; }

    public Circle(double radius)
    {
        Radius = radius;
    }

    public override double GetArea()
    {
        return Math.PI * Radius * Radius;
    }
}

// Derived class Rectangle implements GetArea()
public class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public override double GetArea()
    {
        return Width * Height;
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Circle circle = new Circle(5.0);
        Rectangle rectangle = new Rectangle(4.0, 6.0);

        Console.WriteLine($"Circle area (radius = {circle.Radius}): {circle.GetArea():F2}");
        Console.WriteLine($"Rectangle area ({rectangle.Width} x {rectangle.Height}): {rectangle.GetArea():F2}");
    }
}
