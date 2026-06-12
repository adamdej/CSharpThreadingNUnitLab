using NUnit.Framework;

namespace CSharpThreadingNUnitLab;

[Parallelizable(ParallelScope.All)]
public class BankAccountThreadLocalTests
{
    private readonly ThreadLocal<BankAccount> Account = new();

    [SetUp]
    public void SetUp()
    {
        Account.Value = new BankAccount(100);
    }

    [Test]
    public void DepositTest()
    {
        BankAccount account = Account.Value!;
        account.Deposit(50);
        Console.WriteLine($"Deposit Test Balance: {account.GetBalance()} Thread: {Thread.CurrentThread.Name ?? "Unnamed"} ID: {Environment.CurrentManagedThreadId}");
        Assert.That(account.GetBalance(), Is.EqualTo(150));
    }

    [Test]
    public void WithdrawTest()
    {
        BankAccount account = Account.Value!;
        account.Withdraw(30);
        Console.WriteLine($"Withdraw Test Balance: {account.GetBalance()} Thread: {Thread.CurrentThread.Name ?? "Unnamed"} ID: {Environment.CurrentManagedThreadId}");
        Assert.That(account.GetBalance(), Is.EqualTo(70));
    }


    [Test]
    public void BalanceTest()
    {
        BankAccount account = Account.Value!;
        Console.WriteLine($"Balance Test Balance: {account.GetBalance()} Thread: {Thread.CurrentThread.Name ?? "Unnamed"} ID: {Environment.CurrentManagedThreadId}");
        Assert.That(account.GetBalance(), Is.EqualTo(100));
    }

    [Test]
    public void DepositZeroTest()
    {
        BankAccount account = Account.Value!;
        account.Deposit(0);
        Console.WriteLine($"Deposit Zero Test Balance: {account.GetBalance()} Thread: {Thread.CurrentThread.Name ?? "Unnamed"} ID: {Environment.CurrentManagedThreadId}");
        Assert.That(account.GetBalance(), Is.EqualTo(100));
    }

    [Test]
    public void WithdrawZeroTest()
    {
        BankAccount account = Account.Value!;
        account.Withdraw(0);
        Console.WriteLine($"Withdraw Zero Test Balance: {account.GetBalance()} Thread: {Thread.CurrentThread.Name ?? "Unnamed"} ID: {Environment.CurrentManagedThreadId}");
        Assert.That(account.GetBalance(), Is.EqualTo(100));
    }

    [Test]  
    public void WithdrawMoreThanBalanceTest()
    {
        BankAccount account = Account.Value!;
        account.Withdraw(150);
        Console.WriteLine($"Withdraw More Than Balance Test Balance: {account.GetBalance()} Thread: {Thread.CurrentThread.Name ?? "Unnamed"} ID: {Environment.CurrentManagedThreadId}");
        Assert.That(account.GetBalance(), Is.EqualTo(-50));
    }

    [Test]
    public void WithdrawFullBalanceTest()
    {
        BankAccount account = Account.Value!;
        account.Withdraw(100);
        Console.WriteLine($"Withdraw Full Balance Test Balance: {account.GetBalance()} Thread: {Thread.CurrentThread.Name ?? "Unnamed"} ID: {Environment.CurrentManagedThreadId}");
        Assert.That(account.GetBalance(), Is.EqualTo(0));
    }

    [Test]
    public void MultipleDepositsTest()
    {
        BankAccount account = Account.Value!;
        account.Deposit(50);
        account.Deposit(50);
        account.Deposit(50);
        Console.WriteLine($"Multiple Deposits Test Balance: {account.GetBalance()} Thread: {Thread.CurrentThread.Name ?? "Unnamed"} ID: {Environment.CurrentManagedThreadId}");
        Assert.That(account.GetBalance(), Is.EqualTo(250));
    }

    [Test]
    public void WithdrawMultipleTimesTest()
    {
        BankAccount account = Account.Value!;
        account.Withdraw(20);
        account.Withdraw(20);
        account.Withdraw(20);
        Console.WriteLine($"Withdraw Multiple Times Test Balance: {account.GetBalance()} Thread: {Thread.CurrentThread.Name ?? "Unnamed"} ID: {Environment.CurrentManagedThreadId}");
        Assert.That(account.GetBalance(), Is.EqualTo(40));
    }

}
