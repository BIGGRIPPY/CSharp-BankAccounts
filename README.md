# C# bank accounts

Two independent .NET 8 console projects based on Microsoft Learn. Open either project file in Visual Studio or run these commands from the repository root with the .NET 8 SDK.

```sh
dotnet run --project Part1
dotnet run --project Part2
```

## Part I — Classes and collections

[Microsoft Learn tutorial on classes](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/tutorials/classes)

BankAccount calculates its balance from a private List<Transaction>. A $1,000 opening deposit, $500 rent payment and $100 repayment leave $600. The program catches an overdraft and an invalid opening deposit, then prints the transaction history.

## Part II — Inheritance and polymorphism

[Microsoft Learn tutorial on object-oriented programming](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/tutorials/oop)

A loop calls PerformMonthEndTransactions on each account in a List<BankAccount>. Each derived class supplies its own rule.

| Account | Monthly activity | Final balance |
| --- | --- | ---: |
| Gift card | $50 reload followed by a separate $27.50 deposit | $107.50 |
| Savings | 2% interest on $11,750 | $11,985.00 |
| Line of credit | 7% interest on $5,820 of debt, plus a second fee | -$6,247.40 |

The credit account charges $20 for each withdrawal that leaves it beyond its $2,000 limit. The repair withdrawal triggers the first fee. The interest charge counts as another withdrawal and triggers the second.
