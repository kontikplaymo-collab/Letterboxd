using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Letterboxd.Domain;

/// <summary>
/// Represents a comment left on a review.
/// Immutable record for simplicity.
/// </summary>
public sealed record Comment(Guid UserId, string Text, DateTimeOffset CreatedAt);