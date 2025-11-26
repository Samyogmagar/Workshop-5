using DeviceApp;

class Smartphone : ElectronicDevice
{
    // Constructor (calls base constructor)
    public Smartphone(string brand, double price) : base(brand, price)
    {
    }

    // Unique method
    public void EnableCamera()
    {
        Console.WriteLine("Smartphone camera is now enabled.");
    }

    // Overridden method
    public override void ShowInfo()
    {
        Console.WriteLine($"Smartphone Brand: {Brand}, Price: {Price}");
    }
}
