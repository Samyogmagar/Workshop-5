using System;

class Program
{
    static void Main(string[] args)
    {
        // Create ElectronicsStore object
        ElectronicsStore store = new ElectronicsStore();

        // Create Laptop and Smartphone objects with brand and price
        Laptop laptop = new Laptop("Dell", 1200);
        Smartphone phone = new Smartphone("Samsung", 900);

        // Add them to the store
        store.AddDevice(laptop);
        store.AddDevice(phone);

        // Display all device details + child-specific behavior
        store.ShowAllDeviceDetails();
    }
}
