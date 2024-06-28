
var padlock = new ReaderWriterLockSlim(LockRecursionPolicy.SupportsRecursion);
var random = new Random();

var x = 0;

var tasks = new List<Task>();
for (var i = 0; i < 10; i++)
{
    tasks.Add(Task.Run(() =>
    {
        padlock.EnterReadLock();

        Console.WriteLine($"Entered read lock, x = {x}");
        Thread.Sleep(5000);

        padlock.ExitReadLock();

        Console.WriteLine($"Exited read lock, x = {x}");
    }));
}

try
{
    Task.WaitAll(tasks.ToArray());
}
catch (AggregateException e)
{
    e.Handle(ie =>
    {
        Console.WriteLine(ie);
        return true;
    });
}

while (true)
{
    Console.ReadKey();

    padlock.EnterWriteLock();
    Console.WriteLine("Write lock acquired");

    x = random.Next(10);
    Console.WriteLine($"Set x = {x}");

    padlock.ExitWriteLock();
    Console.WriteLine("Write lock released");
}

internal class BankAccount
{
    public int Balance { get; private set; }

    public void Deposit(int amount)
    {
        Balance += amount;
    }

    public void Withdraw(int amount)
    {
        Balance -= amount;
    }

    public void Transfer(BankAccount account, int amount)
    {
        Balance -= amount;
        account.Deposit(amount);
    }
}