// Program class
class Program
{
    static void Main(string[] args)
    {
        // Car object
        Car myCar = new Car();
        myCar.Display();
        myCar.StartEngine();
        myCar.StopEngine();

        Console.WriteLine();

        // Bike object
        Bike myBike = new Bike();
        myBike.Display();
        myBike.StartEngine();
        myBike.StopEngine();
    }
}
