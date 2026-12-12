using System;

class BankAccount
{
    private int balance;

    public void DepositAmount(int amount)
    {
        Console.WriteLine("\n");
        balance += amount;
        Console.WriteLine("Money Deposited: " + amount);
    }
    public void WithdrawMoney(int amount)
    {
        if (amount > balance)
        {
            Console.WriteLine("Insufficient balance.");
            return;
        }
        balance -= amount;
        Console.WriteLine("Money withdrawn: " + amount);
    }
    public void DisplayBalance()
    {
        Console.WriteLine("Current Balance: " + balance);
        Console.WriteLine("\n");
    }
}

class Program
{
    static void Main()
    {
        BankAccount account = new BankAccount();

        account.DepositAmount(555);
        account.DisplayBalance();

        account.WithdrawMoney(111);
        account.DisplayBalance();
    }
}
