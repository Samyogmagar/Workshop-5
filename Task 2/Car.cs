// Derived class Car
using VehicleApp;

class Car : Vehicle
{
    // Unique field
    public int Seats { get; set; }

    // Override DisplayInfo
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Seats: {Seats}");
    }
}
