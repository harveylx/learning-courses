// See https://aka.ms/new-console-template for more information
using static System.Console;

try
{
    Test();
}
catch (AggregateException ae)
{
    foreach (var e in ae.InnerExceptions)
    {
        WriteLine($"Handled elsewhere: ${e.GetType()}");
    }
}

WriteLine("Main program done");
ReadKey();

void Test()
{
    var t1 = Task.Run(() => throw new InvalidOperationException("Can't do this!") { Source = "t" });

    var t2 = Task.Run(() => throw new AccessViolationException("Can't access this") { Source = "t2" });

    try
    {
        Task.WaitAll(t1, t2);
    }
    catch (AggregateException ae)
    {
        ae.Handle(e =>
        {
            if (e is InvalidOperationException)
            {
                WriteLine("Invalid op");
                return true;
            }

            return false;
        });
    }
}