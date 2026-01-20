using Classes;
using Tools;

public class Program
{
    static void Main()
    {
        Car car = CreateCar();
        Console.WriteLine($"Car created: {car.model}");
    }

    public static Car CreateCar()
    {
        Console.WriteLine("Enter car model: ");
        string input = Console.ReadLine();
        Car car = new Car(input);
        return car;
    }
}