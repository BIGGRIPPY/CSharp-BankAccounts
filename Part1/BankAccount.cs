using System;
using System.Collections.Generic;
using System.Text;

public class BankAccount
{
    private static int nextNumber = 1234567890;
    private readonly List<Transaction> history = new List<Transaction>();

    public string Number { get; }
    public string Owner { get; set; }

    // Each deposit is positive and each withdrawal is negative.
    public decimal Balance
    {
        get
        {
            decimal total = 0;
            foreach (Transaction entry in history)
                total += entry.Amount;
            return total;
        }
    }

    public BankAccount(string name, decimal initialBalance)
    {
        Owner = name;
        Number = (nextNumber++).ToString();
        MakeDeposit(initialBalance, DateTime.Now, "Opening deposit");
    }

    public void MakeDeposit(decimal amount, DateTime date, string note)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Deposit must be positive.");

        history.Add(new Transaction(amount, date, note));
    }

    public void MakeWithdrawal(decimal amount, DateTime date, string note)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Withdrawal must be positive.");

        if (Balance - amount < 0)
            throw new InvalidOperationException("Insufficient funds.");

        history.Add(new Transaction(-amount, date, note));
    }

    public string GetAccountHistory()
    {
        StringBuilder report = new StringBuilder();
        report.AppendLine("Date        Amount      Balance  Note");
        decimal runningBalance = 0;
        foreach (Transaction entry in history)
        {
            runningBalance += entry.Amount;
            report.AppendLine($"{entry.Date:yyyy-MM-dd} {entry.Amount,9:F2} {runningBalance,12:F2}  {entry.Notes}");
        }
        return report.ToString();
    }
}
