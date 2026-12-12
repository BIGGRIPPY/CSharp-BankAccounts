using System;

public class InterestEarningAccount : BankAccount
{
    public InterestEarningAccount(string name, decimal balance) : base(name, balance) { }

    public override void PerformMonthEndTransactions()
    {
        if (Balance > 500m)
            MakeDeposit(Balance * 0.02m, DateTime.Today, "Monthly interest");
    }
}
