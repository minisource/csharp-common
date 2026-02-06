namespace Minisource.Common.Domain;

/// <summary>
/// Marker interface for domain events.
/// Domain events represent something that happened in the domain.
/// </summary>
public interface IDomainEvent
{
    /// <summary>Unique identifier for the event</summary>
    Guid EventId { get; }

    /// <summary>When the event occurred</summary>
    DateTime OccurredAt { get; }
}

/// <summary>
/// Base implementation of a domain event.
/// </summary>
public abstract record DomainEvent : IDomainEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
    public DateTime OccurredAt { get; } = DateTime.UtcNow;
}

/// <summary>
/// Interface for entities that can raise domain events.
/// </summary>
public interface IHasDomainEvents
{
    /// <summary>Gets the domain events raised by this entity</summary>
    IReadOnlyList<IDomainEvent> DomainEvents { get; }

    /// <summary>Clears all domain events</summary>
    void ClearDomainEvents();
}
