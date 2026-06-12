using NUnit.Framework;

namespace CSharpThreadingNUnitLab;

//[Parallelizable(ParallelScope.All)]
public class ThreadInfoTests
{
    [Test]
    public void TestOne()
    {
        Console.WriteLine($"Test One running on thread: {Environment.CurrentManagedThreadId}");
        Thread.Sleep(2000);
    }

    [Test]
    public void TestTwo()
    {
        Console.WriteLine($"Test Two running on thread: {Environment.CurrentManagedThreadId}");
        Thread.Sleep(2000);
    }

    [Test]
    public void TestThree()
    {
        Console.WriteLine($"Test Three running on thread: {Environment.CurrentManagedThreadId}");
        Thread.Sleep(2000);
    }

    [Test]
    public void TestFour()
    {
        Console.WriteLine($"Test Four running on thread: {Environment.CurrentManagedThreadId}");
        Thread.Sleep(2000);
    }
}
