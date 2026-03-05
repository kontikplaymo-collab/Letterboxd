using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Letterboxd.Platform;

/// <summary>
/// Defines rules for creating reviews.
/// Different platforms may have different rating scales.
/// </summary>
public interface IReviewPolicy
{
    byte MinRating { get; }

    byte MaxRating { get; }

    int MaxReviewLength { get; }

    void ValidateRating(byte rating);

    void ValidateText(string? text);
}