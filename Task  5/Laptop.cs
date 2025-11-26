using DeviceApp;

class Laptop : ElectronicDevice
{
    // Constructor (calls base constructor)
    public Laptop(string brand, double price) : base(brand, price)
    {
    }

    // Unique method
    public void TurnOnBattery()
    {
        Console.WriteLine("Laptop battery is now ON.");
    }

    // Overridden method
    public override void ShowInfo()
    {
        Console.WriteLine($"Laptop Brand: {Brand}, Price: {Price}");
    }
}
