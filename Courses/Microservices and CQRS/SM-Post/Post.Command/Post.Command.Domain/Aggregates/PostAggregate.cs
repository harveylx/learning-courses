using CQRS.Core.Domain;
using CQRS.Core.Events;
using Post.Common.Events;

namespace Post.Command.Domain.Aggregates;
internal class PostAggregate : AggregateRoot
{
    private readonly Dictionary<Guid, Tuple<string, string>> _comments = new();

    public PostAggregate(Guid id, string author, string message)
    {
        RaiseEvent(new PostCreatedEvent
        {
            Id = id,
            Author = author,
            Message = message,
            DatePosted = DateTimeOffset.UtcNow
        });
    }

    public bool Active { get; set; }
    private string Author { get; set; }

    public void EditPost(string message)
    {
        if (!Active)
        {
            throw new InvalidOperationException("You cannot edit the message of an inactive post!");
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            throw new InvalidOperationException($"The value of {nameof(message)} cannot be null or empty.");
        }

        RaiseEvent(new PostUpdatedEvent
        {
            Id = Id,
            Message = message
        });
    }

    public void LikePost()
    {
        if (!Active)
        {
            throw new InvalidOperationException("You cannot like an inactive post!");
        }

        RaiseEvent(new PostLikedEvent
        {
            Id = Id,
        });
    }

    public void DeletePost(Guid id, string username)
    {
        if (!Active)
        {
            throw new InvalidOperationException("You cannot delete an inactive post!");
        }

        if (!Author.Equals(username, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("You are not allowed to remove a post that is made by another user!");
        }

        RaiseEvent(new PostRemovedEvent
        {
            Id = Id
        });
    }

    public void AddComment(string comment, string username)
    {
        if (!Active)
        {
            throw new InvalidOperationException("You cannot add a comment to an inactive post!");
        }

        if (string.IsNullOrWhiteSpace(comment))
        {
            throw new InvalidOperationException($"The value of {nameof(comment)} cannot be null or empty.");
        }

        RaiseEvent(new CommentAddedEvent
        {
            Id = Id,
            CommentId = Guid.NewGuid(),
            Comment = comment,
            Username = username,
            CommentDate = DateTimeOffset.UtcNow
        });
    }

    public void EditComment(Guid commentId, string comment, string username)
    {
        if (!Active)
        {
            throw new InvalidOperationException("You cannot add a comment of an inactive post!");
        }

        if (!_comments[commentId].Item2.Equals(username, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("You are not allowed to edit a comment that is made by another user!");
        }

        RaiseEvent(new CommentUpdatedEvent
        {
            Id = Id,
            CommentId = commentId,
            Comment = comment,
            Username = username,
            EditDate = DateTimeOffset.UtcNow
        });
    }

    public void RemoveComment(Guid commentId, string username)
    {
        if (!Active)
        {
            throw new InvalidOperationException("You cannot remove a comment of an inactive post!");
        }

        if (!_comments[commentId].Item2.Equals(username, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException("You are not allowed to remove a comment that is made by another user!");
        }

        RaiseEvent(new CommentRemovedEvent
        {
            Id = Id,
            CommentId = commentId
        });
    }

    protected override void ApplyEvent(BaseEvent @event)
    {
        switch (@event)
        {
            case PostCreatedEvent postCreatedEvent:
                Apply(postCreatedEvent);
                break;
            case PostRemovedEvent postRemovedEvent:
                Apply(postRemovedEvent);
                break;
            case PostUpdatedEvent messageUpdatedEvent:
                Apply(messageUpdatedEvent);
                break;
            case PostLikedEvent postLikedEvent:
                Apply(postLikedEvent);
                break;
            case CommentAddedEvent commentAddedEvent:
                Apply(commentAddedEvent);
                break;
            case CommentUpdatedEvent commentUpdatedEvent:
                Apply(commentUpdatedEvent);
                break;
            case CommentRemovedEvent commentRemovedEvent:
                Apply(commentRemovedEvent);
                break;
            default:
                throw new ArgumentException($"Unsupported event type: {@event.GetType()}");
        }
    }

    private void Apply(PostCreatedEvent @event)
    {
        Id = @event.Id;
        Active = true;
        Author = @event.Author;
    }

    private void Apply(PostRemovedEvent @event)
    {
        Id = @event.Id;
    }

    private void Apply(PostUpdatedEvent @event)
    {
        Id = @event.Id;
    }

    private void Apply(PostLikedEvent @event)
    {
        Id = @event.Id;
    }

    private void Apply(CommentAddedEvent @event)
    {
        Id = @event.Id;
        _comments.Add(@event.CommentId, new Tuple<string, string>(@event.Comment, @event.Username));
    }

    private void Apply(CommentUpdatedEvent @event)
    {
        Id = @event.Id;
        _comments[@event.Id] = new Tuple<string, string>(@event.Comment, @event.Username);
    }

    private void Apply(CommentRemovedEvent @event)
    {
        Id = @event.Id;
        _comments.Remove(@event.CommentId);
    }
}
