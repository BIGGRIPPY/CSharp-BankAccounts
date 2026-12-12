using System;

class Program
{
    static void Main()
    {
        BankAccount account = new BankAccount("Jordan", 1000m);
        Console.WriteLine($"{account.Owner}, account {account.Number}, opening balance {account.Balance:F2}");
        account.MakeWithdrawal(500m, DateTime.Today, "Rent");
        account.MakeDeposit(100m, DateTime.Today, "Repayment");

        // A rejected transaction should leave the balance unchanged.
        try
        {
            account.MakeWithdrawal(750m, DateTime.Today, "Overdraft test");
        }
        catch (InvalidOperationException error)
        {
            Console.WriteLine(error.Message);
        }

        try
        {
            new BankAccount("Test", -55m);
        }
        catch (ArgumentOutOfRangeException)
        {
            Console.WriteLine("Rejected a negative opening deposit.");
        }

        Console.WriteLine(account.GetAccountHistory());
        Console.WriteLine($"Final balance {account.Balance:F2}");
    }
}
