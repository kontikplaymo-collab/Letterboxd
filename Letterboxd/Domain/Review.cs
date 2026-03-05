using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Letterboxd.Domain;

namespace Letterboxd.Domain;

/// <summary>
/// Represents a review written for a film.
/// </summary>
public sealed class Review : ContentBase
{
    public Review(Guid authorId, Guid filmId, byte rating, string? text)
        : base(authorId)
    {
        FilmId = filmId;
        Rating = rating;
        Text = text;
    }

    /// <summary>
    /// Film being reviewed.
    /// </summary>
    public Guid FilmId { get; }

    /// <summary>
    /// Rating given by the user.
    /// </summary>
    public byte Rating { get; private set; }

    /// <summary>
    /// Review text written by the user.
    /// </summary>
    public string? Text { get; private set; }

    /// <summary>
    /// Updates the rating.
    /// </summary>
    public void UpdateRating(byte rating)
    {
        Rating = rating;
    }

    /// <summary>
    /// Updates review text.
    /// </summary>
    public void UpdateText(string? text)
    {
        Text = text;
    }
}