using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Letterboxd.Domain;

namespace Letterboxd.Domain;

/// <summary>
/// User-curated film list (e.g., "Top 10 Sci-Fi").
/// Supports social engagements via ContentBase.
/// </summary>
public sealed class FilmList : ContentBase
{
    public FilmList(Guid authorId, string title, string? description)
        : base(authorId)
    {
        Title = string.IsNullOrWhiteSpace(title)
            ? throw new ArgumentException("List title is required.", nameof(title))
            : title.Trim();

        Description = description?.Trim();
    }

    public string Title { get; private set; }
    public string? Description { get; private set; }

    private readonly List<Guid> _filmIds = new();
    public IReadOnlyList<Guid> FilmIds => _filmIds;

    public void AddFilm(Guid filmId)
    {
        if (_filmIds.Contains(filmId)) return;
        _filmIds.Add(filmId);
    }

    public void RemoveFilm(Guid filmId) => _filmIds.Remove(filmId);
}