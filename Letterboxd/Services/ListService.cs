using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Letterboxd.Abstractions;
using Letterboxd.Domain;

namespace Letterboxd.Services;

/// <summary>
/// User list operations (create list, add film, engagements).
/// </summary>
public sealed class ListService
{
    private readonly IRepository<FilmList> _lists;

    public ListService(IRepository<FilmList> lists) => _lists = lists;

    public FilmList CreateList(User author, string title, string? description)
    {
        var list = new FilmList(author.Id, title, description);
        _lists.Add(list);
        return list;
    }

    public void AddFilm(FilmList list, Film film) => list.AddFilm(film.Id);
    public void RemoveFilm(FilmList list, Film film) => list.RemoveFilm(film.Id);

    // Engagement actions for lists:
    public void Like(FilmList list, User byUser) => list.Like(byUser.Id);
    public void Comment(FilmList list, User byUser, string text) => list.AddComment(byUser.Id, text);
    public void Share(FilmList list, User byUser) => list.Share(byUser.Id);
}