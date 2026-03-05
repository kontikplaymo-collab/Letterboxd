using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Letterboxd.Abstractions;
using Letterboxd.Domain;

namespace Letterboxd.Services;

/// <summary>
/// Service responsible for managing film catalog.
/// </summary>
public sealed class FilmService
{
    private readonly IRepository<Film> _films;

    public FilmService(IRepository<Film> films)
    {
        _films = films;
    }

    /// <summary>
    /// Adds a new film to the system.
    /// </summary>
    public Film AddFilm(string title, int year)
    {
        var film = new Film(title, year);

        _films.Add(film);

        return film;
    }
}