using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Letterboxd.Domain;

namespace Letterboxd.Domain;

/// <summary>
/// Represents a film in the user's Top 4 favorites.
/// </summary>
public sealed class FavoriteFilm : EntityBase
{
    public FavoriteFilm(Guid userId, Guid filmId, byte position)
    {
        UserId = userId;
        FilmId = filmId;
        Position = position;
    }

    public Guid UserId { get; }

    public Guid FilmId { get; }

    /// <summary>
    /// Favorite position (1–4).
    /// </summary>
    public byte Position { get; }
}