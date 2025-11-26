// Program class
using PrinterApp;

class Program
{
    static void Main(string[] args)
    {
        // Create Printer object
        Printer myPrinter = new Printer();

        // Call overloaded methods
        myPrinter.Print("Hello World");
        myPrinter.Print(123);
        myPrinter.Print("Repeat this", 3);

        // Create NepaliTeacher object
        NepaliTeacher nepaliTeacher = new NepaliTeacher { Name = "Sita" };
        Console.WriteLine($"Teacher Name: {nepaliTeacher.Name}");
        nepaliTeacher.Teaching();
        nepaliTeacher.SalaryInfo();

        Console.WriteLine();

        // Create EnglishTeacher object
        EnglishTeacher englishTeacher = new EnglishTeacher { Name = "John" };
        Console.WriteLine($"Teacher Name: {englishTeacher.Name}");
        englishTeacher.Teaching();
        englishTeacher.SalaryInfo();
    }
}
