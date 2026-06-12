using System.Security.Principal;

namespace CSharpThreadingNUnitLab;
public class BankAccount
{
    private int _balance;

    public BankAccount(int openingBalance)
    {
        _balance = openingBalance;
    }

    public void Deposit(int amount)
    {
        _balance += amount;
    }

    public void Withdraw(int amount)
    {
        _balance -= amount;
    }

    public int GetBalance()
    {
        return _balance;
    }

    public void TransferTo(BankAccount targetAccount, int amount)
    {
        targetAccount.Deposit(amount);
        Withdraw(amount);
    }
}