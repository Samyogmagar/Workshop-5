using DeviceApp;
using System;
using System.Collections.Generic;

class ElectronicsStore
{
    // Maintain a list of ElectronicDevice objects
    private List<ElectronicDevice> devices = new List<ElectronicDevice>();

    // Add a device to the store
    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
        Console.WriteLine("Device added to the store.");
    }

    // Remove a device from the store
    public void RemoveDevice(ElectronicDevice device)
    {
        if (devices.Remove(device))
            Console.WriteLine("Device removed from the store.");
        else
            Console.WriteLine("Device not found in store.");
    }

    // Show details of all devices
    public void ShowAllDeviceDetails()
    {
        Console.WriteLine("\n--- Store Device Details ---");

        foreach (var device in devices)
        {
            // Call overridden ShowInfo() method
            device.ShowInfo();

            // DOWNCASTING to access child-specific methods
            if (device is Laptop laptop)
            {
                laptop.TurnOnBattery();
            }
            else if (device is Smartphone phone)
            {
                phone.EnableCamera();
            }

            Console.WriteLine();
        }
    }
}
