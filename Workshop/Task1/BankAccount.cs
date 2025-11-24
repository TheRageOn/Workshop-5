using System;

public class BankAccount
{
    private string accountNumber;
    private double balance;

    // Constructor to set account number and initial balance
    public BankAccount(string accNumber, double initialBalance)
    {
        accountNumber = accNumber;

        if (initialBalance > 0)
        {
            balance = initialBalance;
        }
        else
        {
            Console.WriteLine("Initial balance must be greater than 0. Setting balance to 1.");
            balance = 1;
        }
    }

    // Property with only GET
    public string AccountNumber
    {
        get { return accountNumber; }
    }

    // Balance property with private SET
    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value > 0)
            {
                balance = value;
            }
            else
            {
                Console.WriteLine("Balance cannot be zero or negative.");
            }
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
            Console.WriteLine("Deposit amount must be positive.");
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
        else
        {
            Console.WriteLine("Invalid withdraw amount.");
        }
    }
}
