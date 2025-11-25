// Program class
using BankApp;

class Program
{
    static void Main(string[] args)
    {
        // Create a BankAccount object
        BankAccount myAccount = new BankAccount("123456", 500);

        // Display account number
        Console.WriteLine($"Account Number: {myAccount.AccountNumber}");

        // Deposit money
        myAccount.Deposit(200);

        // Withdraw money
        myAccount.Withdraw(100);

        // Print remaining balance
        Console.WriteLine($"Remaining Balance: {myAccount.Balance}");
    }
}
