using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        DateTime today = DateTime.Today;
        GiftCardAccount card = new GiftCardAccount("Gift card", 100m, 50m);
        card.MakeWithdrawal(20m, today, "Coffee");
        card.MakeWithdrawal(50m, today, "Groceries");

        InterestEarningAccount savings = new InterestEarningAccount("Savings", 10000m);
        savings.MakeDeposit(750m, today, "Paycheck");
        savings.MakeDeposit(1250m, today, "Bonus");
        savings.MakeWithdrawal(250m, today, "Bills");

        LineOfCreditAccount credit = new LineOfCreditAccount("Credit", 0m, 2000m);
        credit.MakeWithdrawal(1000m, today, "Advance");
        credit.MakeDeposit(50m, today, "Payment");
        credit.MakeWithdrawal(5000m, today, "Repairs");
        credit.MakeDeposit(150m, today, "Reimbursement");

        // The same method call runs a different override for each account.
        List<BankAccount> accounts = new List<BankAccount> { card, savings, credit };
        foreach (BankAccount account in accounts)
            account.PerformMonthEndTransactions();

        card.MakeDeposit(27.50m, today, "Extra funds");
        foreach (BankAccount account in accounts)
        {
            Console.WriteLine($"{account.Owner} {account.Number}");
            Console.WriteLine(account.GetAccountHistory());
            Console.WriteLine($"Final balance {account.Balance:F2}");
        }
    }
}
