using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Letterboxd.Domain;

namespace Letterboxd.Domain;

/// <summary>
/// Represents a user profile in the Letterboxd-style platform.
/// </summary>
public sealed class User : EntityBase
{
    public User(string username, string displayName, byte age)
    {
        Username = string.IsNullOrWhiteSpace(username)
            ? throw new ArgumentException("Username is required.", nameof(username))
            : username.Trim();

        DisplayName = string.IsNullOrWhiteSpace(displayName)
            ? throw new ArgumentException("DisplayName is required.", nameof(displayName))
            : displayName.Trim();

        Age = age; // readonly byte requirement
    }

    /// <summary>User handle.</summary>
    public string Username { get; }

    /// <summary>Name visible on profile.</summary>
    public string DisplayName { get; private set; }

    /// <summary>
    /// Readonly age as byte (requirement).
    /// </summary>
    public byte Age { get; }

    /// <summary>Optional profile bio.</summary>
    public string? Bio { get; private set; }

    /* 
       Follow system (simple):
       - store only user Ids to avoid circular object references
       - HashSet prevents duplicates
    */
    private readonly HashSet<Guid> _followingUserIds = new();
    private readonly HashSet<Guid> _followerUserIds = new();

    public IReadOnlyCollection<Guid> FollowingUserIds => _followingUserIds;
    public IReadOnlyCollection<Guid> FollowerUserIds => _followerUserIds;

    public void UpdateBio(string? bio) => Bio = bio?.Trim();

    /// <summary>Follow another user.</summary>
    public void Follow(User target)
    {
        if (target.Id == Id) throw new InvalidOperationException("Cannot follow yourself.");

        _followingUserIds.Add(target.Id);
        target._followerUserIds.Add(Id);
    }

    /// <summary>Unfollow another user.</summary>
    public void Unfollow(User target)
    {
        _followingUserIds.Remove(target.Id);
        target._followerUserIds.Remove(Id);
    }
}