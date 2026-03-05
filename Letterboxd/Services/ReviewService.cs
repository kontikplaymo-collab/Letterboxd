using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Letterboxd.Abstractions;
using Letterboxd.Domain;
using Letterboxd.Platform;

namespace Letterboxd.Services;

/// <summary>
/// Handles review creation and engagement actions.
/// </summary>
public sealed class ReviewService
{
    private readonly IRepository<Review> _reviews;

    private readonly IReviewPolicy _policy;

    public ReviewService(IRepository<Review> reviews, IReviewPolicy policy)
    {
        _reviews = reviews;
        _policy = policy;
    }

    /// <summary>
    /// Creates a new film review.
    /// </summary>
    public Review CreateReview(User author, Film film, byte rating, string? text)
    {
        _policy.ValidateRating(rating);

        _policy.ValidateText(text);

        var review = new Review(author.Id, film.Id, rating, text);

        _reviews.Add(review);

        return review;
    }

    /// <summary>
    /// Adds a like to a review.
    /// </summary>
    public void Like(Review review, User user)
    {
        review.Like(user.Id);
    }

    /// <summary>
    /// Adds a comment.
    /// </summary>
    public void Comment(Review review, User user, string text)
    {
        review.AddComment(user.Id, text);
    }

    /// <summary>
    /// Shares a review.
    /// </summary>
    public void Share(Review review, User user)
    {
        review.Share(user.Id);
    }
}