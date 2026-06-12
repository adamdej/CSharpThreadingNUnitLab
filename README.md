# CSharp Threading NUnit Lab

A hands-on C# lab exploring multi-threading concepts through parallel test execution using NUnit. Built as part of an SDET training programme.

## Project Overview

This project tests a simple Bank Account service to demonstrate the real-world impact of multi-threading in automated test suites. It covers parallel test execution, race conditions, and thread-safe solutions using `ThreadLocal<T>`.

## What the Project Covers

- Running NUnit tests in parallel using `[Parallelizable(ParallelScope.All)]`
- Observing race conditions caused by shared state across threads
- Fixing thread-safety issues using `ThreadLocal<T>`
- Writing parallel tests for deposit, withdraw, balance, and transfer operations

## Project Structure

```
CSharpThreadingNUnitLab/
├── BankAccount.cs                    # Bank account service with deposit, withdraw, and transfer
├── ThreadInfoTests.cs                # Demonstrates parallel execution and thread IDs
├── BankAccountSharedStateTests.cs    # Shows race condition caused by shared state
├── BankAccountThreadLocalTests.cs    # Thread-safe tests using ThreadLocal<T>
└── BankAccountTransferTests.cs       # Parallel tests for the TransferTo method
```

## The Bank Account Service

`BankAccount.cs` is a simple class that supports:

- `Deposit(int amount)` — adds an amount to the balance
- `Withdraw(int amount)` — subtracts an amount from the balance
- `GetBalance()` — returns the current balance
- `TransferTo(BankAccount targetAccount, int amount)` — transfers an amount from this account to a target account

## Key Concepts Demonstrated

### Parallel Test Execution

`ThreadInfoTests.cs` runs four tests simultaneously, each printing its thread ID and thread name. This shows that NUnit spins up separate worker threads (`ParallelWorker-1`, `ParallelWorker-2` etc.) when `[Parallelizable(ParallelScope.All)]` is applied.

### Race Condition

`BankAccountSharedStateTests.cs` intentionally shares a single `BankAccount` object across all parallel tests:

```csharp
private readonly BankAccount _account = new BankAccount(100);
```

Because all threads modify the same object simultaneously, the balance becomes unpredictable. Tests pass sometimes and fail other times — this is called a flaky test, caused by a race condition.

### Thread-Safe Fix with ThreadLocal

`BankAccountThreadLocalTests.cs` fixes the problem by giving each thread its own private copy of `BankAccount` using `ThreadLocal<T>`:

```csharp
private static readonly ThreadLocal<BankAccount> Account = new();

[SetUp]
public void SetUp()
{
    Account.Value = new BankAccount(100);
}
```

Each thread gets a fresh account before every test. No sharing, no interference, no flakiness.

### Transfer Tests

`BankAccountTransferTests.cs` uses two `ThreadLocal<BankAccount>` instances — a source account and a target account — to test the `TransferTo` method safely in parallel.

## Running the Tests

```bash
dotnet test
```

Expected results:

- `ThreadInfoTests` — 4 passed
- `BankAccountSharedStateTests` — may fail intermittently (intentional, demonstrates race condition)
- `BankAccountThreadLocalTests` — 9 passed consistently
- `BankAccountTransferTests` — 4 passed consistently

To run a specific test class:

```bash
dotnet test --filter "ClassName=BankAccountThreadLocalTests"
```

## Key Takeaways

| Approach | Thread Safe | Consistent Results |
|---|---|---|
| Shared state (`BankAccountSharedStateTests`) | No | No — flaky |
| ThreadLocal (`BankAccountThreadLocalTests`) | Yes | Yes — reliable |

- Shared state across parallel tests causes race conditions and flaky results
- `ThreadLocal<T>` gives each thread its own isolated copy of an object
- `[SetUp]` in NUnit runs before every test, ensuring a clean state for each thread
- Parallel testing exposes hidden design problems that sequential testing misses

## Technologies Used

- C# / .NET
- NUnit 3
- Visual Studio
- Git / GitHub
