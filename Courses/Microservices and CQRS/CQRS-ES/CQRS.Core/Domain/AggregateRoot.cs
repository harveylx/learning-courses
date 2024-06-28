using CQRS.Core.Events;

namespace CQRS.Core.Domain;

public abstract class AggregateRoot
{
    public Guid Id { get; protected set; }
    public int Version { get; set; } = -1;
    private readonly List<BaseEvent> _changes = new();

    public IEnumerable<BaseEvent> GetUncommittedChanges()
    {
        return _changes;
    }

    public void MarkChangesAsCommitted()
    {
        _changes.Clear();
    }

    public void ReplayEvents(IEnumerable<BaseEvent> events)
    {
        foreach (var @event in events)
        {
            ApplyChange(@event, false);
        }
    }

    protected void RaiseEvent(BaseEvent @event)
    {
        ApplyChange(@event, true);
    }

    protected abstract void ApplyEvent(BaseEvent @event);

    private void ApplyChange(BaseEvent @event, bool isNew)
    {
        ApplyEvent(@event);

        if (isNew)
        {
            _changes.Add(@event);
        }
    }
}
