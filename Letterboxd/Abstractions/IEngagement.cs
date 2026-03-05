using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Letterboxd.Abstractions;

using Letterboxd.Domain;

/// <summary>
/// Interface for objects that can receive likes.
/// </summary>
public interface ILikeable
{
    int LikeCount { get; }

    void Like(Guid userId);
}

/// <summary>
/// Interface for objects that support comments.
/// </summary>
public interface ICommentable
{
    IReadOnlyList<Comment> Comments { get; }

    void AddComment(Guid userId, string text);
}

/// <summary>
/// Interface for share functionality.
/// </summary>
public interface IShareable
{
    int ShareCount { get; }

    void Share(Guid userId);
}