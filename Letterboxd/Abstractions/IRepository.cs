using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Letterboxd.Abstractions;

/// <summary>
/// Generic repository interface.
/// Provides basic operations for storing and retrieving entities.
/// </summary>
/// <typeparam name="T">Entity type</typeparam>
public interface IRepository<T>
{
    /// <summary>Adds or replaces an entity.</summary>
    void Add(T item);

    /// <summary>Gets entity by Id; returns null if not found.</summary>
    T? GetById(Guid id);

    /// <summary>Returns all entities as a snapshot list.</summary>
    IReadOnlyList<T> GetAll();

    /// <summary>Removes entity by Id. Returns true if removed.</summary>
    bool Remove(Guid id);

    /// <summary>Finds entities by a predicate.</summary>
    IReadOnlyList<T> Find(Func<T, bool> predicate);

    /// <summary>Returns first match or null.</summary>
    T? FirstOrDefault(Func<T, bool> predicate);
}