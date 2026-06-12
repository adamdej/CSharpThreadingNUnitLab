using NUnit.Framework;

namespace CSharpThreadingNUnitLab;

[Parallelizable(ParallelScope.All)]
public class BankAccountSharedStateTests
{
    private readonly BankAccount _account = new BankAccount(100);

    [Test]
    public void DepositTest()
    {
        _account.Deposit(50);
        Console.WriteLine($"Deposit Test Balance: {_account.GetBalance()} Thread: {Thread.CurrentThread.Name ?? "Unnamed"} ID: {Environment.CurrentManagedThreadId}");
        Assert.That(_account.GetBalance(), Is.GreaterThanOrEqualTo(100));
    }

    [Test]
    public void WithdrawTest()
    {
        _account.Withdraw(30);
        Console.WriteLine($"Withdraw Test Balance: {_account.GetBalance()} Thread: {Thread.CurrentThread.Name ?? "Unnamed"} ID: {Environment.CurrentManagedThreadId}");
        Assert.That(_account.GetBalance(), Is.LessThanOrEqualTo(100));
    }


    [Test]
    public void BalanceTest()
    {
        Console.WriteLine($"Balance Test Balance: {_account.GetBalance()} Thread: {Thread.CurrentThread.Name ?? "Unnamed"} ID: {Environment.CurrentManagedThreadId}");
        Assert.That(_account.GetBalance(), Is.EqualTo(100));
    }

}
