using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Letterboxd.Domain;

namespace Letterboxd.Domain;

/// <summary>
/// Represents a film in the catalog.
/// </summary>
public sealed class Film : EntityBase
{
    public Film(string title, int releaseYear)
    {
        Title = title;
        ReleaseYear = releaseYear;
    }

    /// <summary>
    /// Title of the movie.
    /// </summary>
    public string Title { get; }

    /// <summary>
    /// Year the movie was released.
    /// </summary>
    public int ReleaseYear { get; }
}