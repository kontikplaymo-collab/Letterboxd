using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Letterboxd.Abstractions;
using Letterboxd.Domain;

namespace Letterboxd.Core.Repositories;

/// <summary>
/// In-memory repository for demo and testing.
/// Replace with database repository later without changing services.
/// </summary>
/// <typeparam name="T">Entity type</typeparam>
public sealed class InMemoryRepository<T> : IRepository<T> where T : EntityBase
{
    private readonly Dictionary<Guid, T> _store = new();

    public void Add(T item)
    {
        // Upsert behavior: if same Id exists, replace it.
        _store[item.Id] = item;
    }

    public T? GetById(Guid id)
        => _store.TryGetValue(id, out var value) ? value : null;

    public IReadOnlyList<T> GetAll()
        => _store.Values.ToList();

    public bool Remove(Guid id)
        => _store.Remove(id);

    public IReadOnlyList<T> Find(Func<T, bool> predicate)
        => _store.Values.Where(predicate).ToList();

    public T? FirstOrDefault(Func<T, bool> predicate)
        => _store.Values.FirstOrDefault(predicate);
}