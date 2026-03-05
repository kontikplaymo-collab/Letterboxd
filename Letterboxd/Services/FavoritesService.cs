using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Letterboxd.Abstractions;
using Letterboxd.Domain;

namespace Letterboxd.Core.Services;

/// <summary>
/// Manages user's favorite films (Top 4 like Letterboxd).
/// </summary>
public sealed class FavoritesService
{
    private readonly IRepository<FavoriteFilm> _favorites;

    /// <summary>
    /// Maximum number of favorite films allowed.
    /// </summary>
    private const byte MAX_FAVORITES = 4;

    public FavoritesService(IRepository<FavoriteFilm> favorites, byte maxSlots = 4)
    {
        _favorites = favorites;
        _maxSlots = maxSlots;
    }

    private readonly byte _maxSlots;

    /// <summary>
    /// Sets a favorite film in a specific position (1–4).
    /// </summary>
    public void SetFavorite(User user, Film film, byte position)
    {
        if (position < 1 || position > MAX_FAVORITES)
            throw new ArgumentException("Favorite position must be between 1 and 4.");

        // check if slot already has film
        var existing = _favorites.FirstOrDefault(x =>
            x.UserId == user.Id && x.Position == position);

        if (existing != null)
            _favorites.Remove(existing.Id);

        var favorite = new FavoriteFilm(user.Id, film.Id, position);

        _favorites.Add(favorite);
    }

    /// <summary>
    /// Returns the user's Top 4 favorites.
    /// </summary>
    public IReadOnlyList<FavoriteFilm> GetFavorites(User user)
    {
        return _favorites
            .Find(x => x.UserId == user.Id)
            .OrderBy(x => x.Position)
            .ToList();
    }
}