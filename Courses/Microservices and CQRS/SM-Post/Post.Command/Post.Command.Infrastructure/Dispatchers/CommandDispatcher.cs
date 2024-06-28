using CQRS.Core.Commands;
using CQRS.Core.Infrastructure;

namespace Post.Command.Infrastructure.Dispatchers;
public class CommandDispatcher : ICommandDispatcher
{
    private readonly Dictionary<Type, Func<BaseCommand, Task>> _handlers = new();

    public void RegisterHandler<T>(Func<T, Task> handler) where T : BaseCommand
    {
        if (_handlers.ContainsKey(typeof(T)))
        {
            throw new IndexOutOfRangeException("Cannot register same command handler twice");
        }

        _handlers.Add(typeof(T), command => handler((T)command));
    }

    public async Task SendAsync(BaseCommand command)
    {
        if (_handlers.TryGetValue(command.GetType(), out var baseHandler))
        {
            await baseHandler(command);
        }
        else
        {
            throw new ArgumentNullException(nameof(baseHandler), "No command handler registered for this type");
        }
    }
}
