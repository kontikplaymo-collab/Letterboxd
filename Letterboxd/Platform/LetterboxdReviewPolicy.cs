using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Letterboxd.Platform;

namespace Letterboxd.Platform;

/// <summary>
/// Default rules used by Letterboxd style platform.
/// </summary>
public sealed class LetterboxdReviewPolicy : IReviewPolicy
{
    public byte MinRating => 0;
    public byte MaxRating => 10;

    public int MaxReviewLength => 2000;

    public void ValidateRating(byte rating)
    {
        if (rating < MinRating || rating > MaxRating)
            throw new ArgumentOutOfRangeException(nameof(rating));
    }

    public void ValidateText(string? text)
    {
        if (text == null) return;

        if (text.Length > MaxReviewLength)
            throw new ArgumentException("Review too long");
    }
}