using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Letterboxd.Abstractions;
using Letterboxd.Domain;

namespace Letterboxd.Services;

/// <summary>
/// Service responsible for user operations (register, follow).
/// </summary>
public sealed class UserService
{
    private readonly IRepository<User> _users;

    public UserService(IRepository<User> users) => _users = users;

    public User Register(string username, string displayName, byte age)
    {
        var user = new User(username, displayName, age);
        _users.Add(user);
        return user;
    }

    public void Follow(User follower, User target) => follower.Follow(target);
    public void Unfollow(User follower, User target) => follower.Unfollow(target);
}