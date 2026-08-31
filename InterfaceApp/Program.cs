namespace InterfaceApp;

// Interface definition
public interface IMovable
{
    void Move();
}

// Class Car implements IMovable
public class Car : IMovable
{
    public void Move()
    {
        Console.WriteLine("Car is moving");
    }
}

// Class Bicycle implements IMovable
public class Bicycle : IMovable
{
    public void Move()
    {
        Console.WriteLine("Bicycle is moving");
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        Car car = new Car();
        Bicycle bicycle = new Bicycle();

        car.Move();     // Car is moving
        bicycle.Move(); // Bicycle is moving
    }
}
