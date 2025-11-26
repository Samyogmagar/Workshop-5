namespace PrinterApp
{
    // Printer class
    class Printer
    {
        // Overloaded method: Print a string message
        public void Print(string message)
        {
            Console.WriteLine($"Message: {message}");
        }

        // Overloaded method: Print an integer number
        public void Print(int number)
        {
            Console.WriteLine($"Number: {number}");
        }

        // Overloaded method: Print a string message multiple times
        public void Print(string message, int count)
        {
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"Message {i + 1}: {message}");
            }
        }
    }
}
