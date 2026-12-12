using System;

public class GiftCardAccount : BankAccount
{
    private readonly decimal monthlyDeposit;

    public GiftCardAccount(string name, decimal balance, decimal deposit = 0m)
        : base(name, balance)
    {
        monthlyDeposit = deposit;
    }

    public override void PerformMonthEndTransactions()
    {
        if (monthlyDeposit > 0)
            MakeDeposit(monthlyDeposit, DateTime.Today, "Monthly reload");
    }
}
