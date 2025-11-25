using System;

namespace VehicleApp
{
    // Base class
    class Vehicle
    {
        // Properties
        public string Brand { get; set; }
        public double Speed { get; set; }

        // Methods
        public void Start()
        {
            Console.WriteLine($"{Brand} is starting.");
        }

        public void Stop()
        {
            Console.WriteLine($"{Brand} is stopping.");
        }

        // Virtual method to allow overriding
        public virtual void DisplayInfo()
        {
            Console.WriteLine($"Brand: {Brand}, Speed: {Speed} km/h");
        }
    }
}
