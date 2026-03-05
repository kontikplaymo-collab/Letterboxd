using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Letterboxd.Abstractions;
using Letterboxd.Abstractions;
using Letterboxd.Domain;

namespace Letterboxd.Domain;

/// <summary>
/// Base class for social content such as reviews and lists.
/// This class implements engagement interfaces.
/// </summary>
public abstract class ContentBase : EntityBase, ILikeable, ICommentable, IShareable
{
    protected ContentBase(Guid authorId)
    {
        AuthorId = authorId;
    }

    /// <summary>
    /// User who created the content.
    /// </summary>
    public Guid AuthorId { get; }

    /* 
       Internal collections used to store likes and comments.
       HashSet prevents duplicate likes.
    */

    private readonly HashSet<Guid> _likes = new();
    private readonly List<Comment> _comments = new();
    private int _shareCount;

    /// <summary>
    /// Number of likes.
    /// </summary>
    public int LikeCount => _likes.Count;

    /// <summary>
    /// Number of shares.
    /// </summary>
    public int ShareCount => _shareCount;

    /// <summary>
    /// Comments on this content.
    /// </summary>
    public IReadOnlyList<Comment> Comments => _comments;

    /// <summary>
    /// Adds a like from a user.
    /// </summary>
    public void Like(Guid userId)
    {
        _likes.Add(userId);
    }

    /// <summary>
    /// Adds a share.
    /// </summary>
    public void Share(Guid userId)
    {
        _shareCount++;
    }

    /// <summary>
    /// Adds a comment.
    /// </summary>
    public void AddComment(Guid userId, string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Comment text cannot be empty.");

        _comments.Add(new Comment(userId, text.Trim(), DateTimeOffset.UtcNow));
    }
}