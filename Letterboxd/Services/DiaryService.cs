using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Letterboxd.Abstractions;
using Letterboxd.Domain;

namespace Letterboxd.Services;

/// <summary>
/// Diary operations:
/// - add watch logs
/// - get recently watched
/// - fetch diary timeline
/// </summary>
public sealed class DiaryService
{
    private readonly IRepository<DiaryEntry> _diary;

    public DiaryService(IRepository<DiaryEntry> diary) => _diary = diary;

    /// <summary>
    /// Logs that a user watched a film.
    /// </summary>
    public DiaryEntry LogWatched(User user, Film film, DateOnly watchedOn, bool rewatch, Review? linkedReview = null)
    {
        var entry = new DiaryEntry(
            userId: user.Id,
            filmId: film.Id,
            watchedOn: watchedOn,
            rewatch: rewatch,
            reviewId: linkedReview?.Id
        );

        _diary.Add(entry);
        return entry;
    }

    /// <summary>
    /// Returns user's diary entries ordered by date desc.
    /// </summary>
    public IReadOnlyList<DiaryEntry> GetDiary(User user)
        => _diary.Find(d => d.UserId == user.Id)
                 .OrderByDescending(d => d.WatchedOn)
                 .ToList();

    /// <summary>
    /// "Recently watched" = latest N diary items.
    /// </summary>
    public IReadOnlyList<DiaryEntry> GetRecentlyWatched(User user, int take = 5)
        => GetDiary(user).Take(take).ToList();
}