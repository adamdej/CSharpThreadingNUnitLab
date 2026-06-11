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
        Console.WriteLine($"Deposit Test Balance: {account.GetBalance()} Thread: {Environment.CurrentManagedThreadId}");
        Assert.That(account.GetBalance(), Is.EqualTo(150));
    }

    [Test]
    public void WithdrawTest()
    {
        BankAccount account = Account.Value!;
        account.Withdraw(30);
        Console.WriteLine($"Withdraw Test Balance: {account.GetBalance()} Thread: {Environment.CurrentManagedThreadId}");
        Assert.That(account.GetBalance(), Is.EqualTo(70));
    }


    [Test]
    public void BalanceTest()
    {
        BankAccount account = Account.Value!;
        Console.WriteLine($"Balance Test Balance: {account.GetBalance()} Thread: {Environment.CurrentManagedThreadId}");
        Assert.That(account.GetBalance(), Is.EqualTo(100));
    }

}
