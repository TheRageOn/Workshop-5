using System;

class Program
{
    static void Main(string[] args)
    {
        // Create object
        BankAccount acc = new BankAccount("ACC1234", 1000);

        // Display account number
        Console.WriteLine("Account Number: " + acc.AccountNumber);
        Console.WriteLine("Initial Balance: " + acc.Balance);

        // Deposit
        acc.Deposit(500);

        // Withdraw
        acc.Withdraw(300);

        // Final Balance
        Console.WriteLine("Remaining Balance: " + acc.Balance);

        Console.ReadLine();
    }
}
