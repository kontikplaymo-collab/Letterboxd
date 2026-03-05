using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Letterboxd.Abstractions;
using Letterboxd.Domain;

namespace Letterboxd.Core.Services;

/// <summary>
/// Watchlist operations (add/remove/get).
/// </summary>
public sealed class WatchlistService
{
    private readonly IRepository<WatchlistItem> _watchlist;

    public WatchlistService(IRepository<WatchlistItem> watchlist) => _watchlist = watchlist;

    public void Add(User user, Film film)
    {
        // Prevent duplicates
        var existing = _watchlist.FirstOrDefault(w => w.UserId == user.Id && w.FilmId == film.Id);
        if (existing is not null) return;

        _watchlist.Add(new WatchlistItem(user.Id, film.Id));
    }

    public void Remove(User user, Film film)
    {
        var existing = _watchlist.FirstOrDefault(w => w.UserId == user.Id && w.FilmId == film.Id);
        if (existing is null) return;

        _watchlist.Remove(existing.Id);
    }

    public IReadOnlyList<WatchlistItem> Get(User user)
        => _watchlist.Find(w => w.UserId == user.Id);
}