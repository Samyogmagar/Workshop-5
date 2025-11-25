using System;

namespace BankApp
{
    // BankAccount class
    class BankAccount
    {
        // Private fields
        private string accountNumber;
        private double balance;

        // Constructor to set account number and initial balance
        public BankAccount(string accNumber, double initialBalance)
        {
            accountNumber = accNumber;

            // Ensure initial balance is positive
            if (initialBalance > 0)
            {
                balance = initialBalance;
            }
            else
            {
                balance = 0;
                Console.WriteLine("Initial balance must be positive. Set to 0 by default.");
            }
        }

        // Public property for AccountNumber (read-only)
        public string AccountNumber
        {
            get { return accountNumber; }
        }

        // Public property for Balance (read-only externally)
        public double Balance
        {
            get { return balance; }
            private set
            {
                if (value > 0)
                    balance = value;
            }
        }

        // Deposit method
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"Deposited: {amount}");
            }
            else
            {
                Console.WriteLine("Deposit amount must be greater than 0.");
            }
        }

        // Withdraw method
        public void Withdraw(double amount)
        {
            if (amount > 0 && amount <= balance)
            {
                balance -= amount;
                Console.WriteLine($"Withdrawn: {amount}");
            }
            else if (amount > balance)
            {
                Console.WriteLine("Insufficient balance to withdraw.");
            }
            else
            {
                Console.WriteLine("Withdraw amount must be greater than 0.");
            }
        }
    }
}
    
