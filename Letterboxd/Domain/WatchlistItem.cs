using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Letterboxd.Domain;

namespace Letterboxd.Domain;

/// <summary>
/// A film saved to user's watchlist.
/// </summary>
public sealed class WatchlistItem : EntityBase
{
    public WatchlistItem(Guid userId, Guid filmId)
    {
        UserId = userId;
        FilmId = filmId;
    }

    public Guid UserId { get; }
    public Guid FilmId { get; }
}