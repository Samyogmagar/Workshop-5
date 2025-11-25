// Program class
class Program
{
    static void Main(string[] args)
    {
        // Create Car object
        Car myCar = new Car
        {
            Brand = "Toyota",
            Speed = 180,
            Seats = 5
        };

        // Create Motorcycle object
        Motorcycle myBike = new Motorcycle
        {
            Brand = "Honda",
            Speed = 120,
            HasCarrier = true
        };

        // Demonstrate methods and DisplayInfo
        myCar.Start();
        myCar.DisplayInfo();
        myCar.Stop();

        Console.WriteLine();

        myBike.Start();
        myBike.DisplayInfo();
        myBike.Stop();
    }
}
