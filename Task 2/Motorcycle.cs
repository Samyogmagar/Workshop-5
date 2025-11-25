
// Derived class Motorcycle
using VehicleApp;

class Motorcycle : Vehicle
{
    // Unique field
    public bool HasCarrier { get; set; }

    // Override DisplayInfo
    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Has Carrier: {HasCarrier}");
    }
}