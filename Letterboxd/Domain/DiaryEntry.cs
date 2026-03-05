using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Letterboxd.Domain;

namespace Letterboxd.Domain;

/// <summary>
/// Diary entry: a log that a user watched a film at a date.
/// This is the base for "Diary" and "Recently watched".
/// </summary>
public sealed class DiaryEntry : EntityBase
{
    public DiaryEntry(Guid userId, Guid filmId, DateOnly watchedOn, bool rewatch, Guid? reviewId = null)
    {
        UserId = userId;
        FilmId = filmId;
        WatchedOn = watchedOn;
        Rewatch = rewatch;
        ReviewId = reviewId;
    }

    public Guid UserId { get; }
    public Guid FilmId { get; }
    public DateOnly WatchedOn { get; }
    public bool Rewatch { get; }

    /// <summary>
    /// Optional link to a review entity (if user wrote a review for that watch).
    /// </summary>
    public Guid? ReviewId { get; }
}