using System;

namespace TeacherApp
{
    // Base class
    class Teacher
    {
        // Property
        public string Name { get; set; }

        // Virtual method that can be overridden
        public virtual void Teaching()
        {
            Console.WriteLine("Teacher teaches in English");
        }

        // Sealed method: cannot be overridden
        public void SalaryInfo()
        {
            Console.WriteLine("Salary information: Standard pay scale.");
        }
    }
}
