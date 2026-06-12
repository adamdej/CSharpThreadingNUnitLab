using NUnit.Framework;

namespace CSharpThreadingNUnitLab;

[Parallelizable(ParallelScope.All)]

public class BankAccountTransferTests
{
    private static readonly ThreadLocal<BankAccount> Account = new ();
    private static readonly ThreadLocal<BankAccount> TargetAccount = new ();

    [SetUp]
    public void SetUp()
    {
        Account.Value = new BankAccount(100);
        TargetAccount.Value = new BankAccount(50);
    }

    [Test]
    public void TransferTest()
    {
        Account.Value!.TransferTo(TargetAccount.Value!, 30);
        Console.WriteLine($"Transfer Test Source Balance: {Account.Value.GetBalance()} Target Balance: {TargetAccount.Value.GetBalance()} Thread: {Thread.CurrentThread.Name ?? "Unnamed"} ID: {Environment.CurrentManagedThreadId}");
        Assert.That(Account.Value.GetBalance(), Is.EqualTo(70));
        Assert.That(TargetAccount.Value.GetBalance(), Is.EqualTo(80));
    }

    [Test]
    public void TransferZeroTest()
    {
        Account.Value!.TransferTo(TargetAccount.Value!, 0);
        Console.WriteLine($"Transfer Test Source Balance: {Account.Value.GetBalance()} Target Balance: {TargetAccount.Value.GetBalance()} Thread: {Thread.CurrentThread.Name ?? "Unnamed"} ID: {Environment.CurrentManagedThreadId}");
        Assert.That(Account.Value.GetBalance(), Is.EqualTo(100));
        Assert.That(TargetAccount.Value.GetBalance(), Is.EqualTo(50));
    }

    [Test]
    public void TransferFullBalance()
    {
        Account.Value!.TransferTo(TargetAccount.Value!, 100);
        Console.WriteLine($"Transfer Test Source Balance: {Account.Value.GetBalance()} Target Balance: {TargetAccount.Value.GetBalance()} Thread: {Thread.CurrentThread.Name ?? "Unnamed"} ID: {Environment.CurrentManagedThreadId}");
        Assert.That(Account.Value.GetBalance(), Is.EqualTo(0));
        Assert.That(TargetAccount.Value.GetBalance(), Is.EqualTo(150));
    }

    [Test]
    public void TransferMoreThanBalanceTest()
    {
        Account.Value!.TransferTo(TargetAccount.Value!, 150);
        Console.WriteLine($"Transfer Test Source Balance: {Account.Value.GetBalance()} Target Balance: {TargetAccount.Value.GetBalance()} Thread: {Thread.CurrentThread.Name ?? "Unnamed"} ID: {Environment.CurrentManagedThreadId}");
        Assert.That(Account.Value.GetBalance(), Is.EqualTo(-50));
        Assert.That(TargetAccount.Value.GetBalance(), Is.EqualTo(200));
    }

}