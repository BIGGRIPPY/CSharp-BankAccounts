using System;

public class LineOfCreditAccount : BankAccount
{
    // The credit limit is positive, but the lowest permitted balance is negative.
    public LineOfCreditAccount(string name, decimal balance, decimal creditLimit)
        : base(name, balance, -creditLimit)
    {
        if (creditLimit < 0)
            throw new ArgumentOutOfRangeException(nameof(creditLimit));
    }

    protected override Transaction CheckWithdrawalLimit(bool isOverdrawn)
    {
        if (isOverdrawn)
            return new Transaction(-20m, DateTime.Today, "Over-limit fee");
        return null;
    }

    public override void PerformMonthEndTransactions()
    {
        if (Balance < 0)
            MakeWithdrawal(-Balance * 0.07m, DateTime.Today, "Interest on debt");
    }
}
