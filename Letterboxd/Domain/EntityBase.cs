using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Letterboxd.Domain;

/// <summary>
/// Base class for all entities in the system.
/// Provides common properties like Id and CreatedAt.
/// </summary>
public abstract class EntityBase
{
    /// <summary>
    /// Unique identifier for every entity.
    /// </summary>
    public Guid Id { get; } = Guid.NewGuid();

    /// <summary>
    /// Timestamp when the entity was created.
    /// </summary>
    public DateTimeOffset CreatedAt { get; } = DateTimeOffset.UtcNow;
}