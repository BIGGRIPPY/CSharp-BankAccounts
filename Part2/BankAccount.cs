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

    private readonly decimal minimumBalance;

    public BankAccount(string name, decimal initialBalance, decimal minimum = 0m)
    {
        Owner = name;
        Number = (nextNumber++).ToString();
        minimumBalance = minimum;
        if (initialBalance != 0)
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

        // Check the limit before changing the transaction history.
        Transaction fee = CheckWithdrawalLimit(Balance - amount < minimumBalance);
        history.Add(new Transaction(-amount, date, note));
        if (fee != null)
            history.Add(new Transaction(fee.Amount, date, fee.Notes));
    }

    protected virtual Transaction CheckWithdrawalLimit(bool isOverdrawn)
    {
        if (isOverdrawn)
            throw new InvalidOperationException("Insufficient funds.");
        return null;
    }

    public virtual void PerformMonthEndTransactions()
    {
        // A regular account has no automatic monthly transactions.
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
