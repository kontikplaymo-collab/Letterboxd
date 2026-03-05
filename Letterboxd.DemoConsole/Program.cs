using Letterboxd.Core.Repositories;
using Letterboxd.Core.Services;
using Letterboxd.Domain;
using Letterboxd.Platform;
using Letterboxd.Services;

namespace Letterboxd.DemoConsole;

/// <summary>
/// Demo console app to show Letterboxd-like features:
/// - users
/// - films
/// - reviews (like/comment/share)
/// - diary (recently watched)
/// - watchlist
/// - favorites (Top 4)
/// - lists
/// - follow
/// </summary>
internal static class Program
{
    private static void Main()
    {
        // -----------------------------
        // Repositories (in-memory demo)
        // -----------------------------
        var userRepo = new InMemoryRepository<User>();
        var filmRepo = new InMemoryRepository<Film>();
        var reviewRepo = new InMemoryRepository<Review>();

        var diaryRepo = new InMemoryRepository<DiaryEntry>();
        var watchlistRepo = new InMemoryRepository<WatchlistItem>();
        var favoritesRepo = new InMemoryRepository<FavoriteFilm>();
        var listRepo = new InMemoryRepository<FilmList>();

        // -----------------------------
        // Services
        // -----------------------------
        var userService = new UserService(userRepo);
        var filmService = new FilmService(filmRepo);

        IReviewPolicy policy = new LetterboxdReviewPolicy();
        var reviewService = new ReviewService(reviewRepo, policy);

        var diaryService = new DiaryService(diaryRepo);
        var watchlistService = new WatchlistService(watchlistRepo);
        var favoritesService = new FavoritesService(favoritesRepo, maxSlots: 4);
        var listService = new ListService(listRepo);

        // -----------------------------
        // Create users
        // -----------------------------
        var dulguun = userService.Register("dulguun", "Dulguun", 23);
        var ariuna = userService.Register("ariuna", "Ariuna", 22);

        // Follow
        userService.Follow(dulguun, ariuna);

        // -----------------------------
        // Film catalog
        // -----------------------------
        var kingOfComedy = filmService.AddFilm("The King of Comedy", 1982);
        var gladiator = filmService.AddFilm("Gladiator", 2000);
        var inception = filmService.AddFilm("Inception", 2010);
        var batman = filmService.AddFilm("Batman", 2022);

        // -----------------------------
        // Watchlist
        // -----------------------------
        watchlistService.Add(dulguun, gladiator);
        watchlistService.Add(dulguun, kingOfComedy);

        // -----------------------------
        // Review + engagements
        // -----------------------------
        var review = reviewService.CreateReview(
            author: dulguun,
            film: kingOfComedy,
            rating: 9,
            text: "Ego, fame, and obsession — still hits hard."
        );

        reviewService.Like(review, ariuna);
        reviewService.Comment(review, ariuna, "Agree! The tone is unsettling.");
        reviewService.Share(review, ariuna);

        // -----------------------------
        // Diary (log watched)
        // -----------------------------
        diaryService.LogWatched(dulguun, kingOfComedy, DateOnly.FromDateTime(DateTime.Now), rewatch: false, linkedReview: review);
        diaryService.LogWatched(dulguun, gladiator, DateOnly.FromDateTime(DateTime.Now.AddDays(-1)), rewatch: true);

        // -----------------------------
        // Favorites (Top 4)
        // -----------------------------
        favoritesService.SetFavorite(dulguun, kingOfComedy, position: 1);
        favoritesService.SetFavorite(dulguun, gladiator, position: 2);
        favoritesService.SetFavorite(dulguun, inception, position: 3);
        favoritesService.SetFavorite(dulguun, batman, position: 4);

        // -----------------------------
        // Lists
        // -----------------------------
        var myList = listService.CreateList(dulguun, "Top Movies I Rewatch", "Personal favorites to revisit.");
        listService.AddFilm(myList, gladiator);
        listService.Like(myList, ariuna);
        listService.Comment(myList, ariuna, "Nice list!");

        // -----------------------------
        // PRINT: Letterboxd-like profile
        // -----------------------------
        Console.WriteLine("=== PROFILE ===");
        Console.WriteLine($"User: {dulguun.Username} ({dulguun.DisplayName}) Age={dulguun.Age}");
        Console.WriteLine($"Followers: {dulguun.FollowerUserIds.Count} | Following: {dulguun.FollowingUserIds.Count}");
        Console.WriteLine();

        Console.WriteLine("Favorites (Top 4):");
        foreach (var fav in favoritesService.GetFavorites(dulguun))
            Console.WriteLine($" - slot {fav.Position}: FilmId={fav.FilmId}");
        Console.WriteLine();

        Console.WriteLine("Recently Watched:");
        foreach (var entry in diaryService.GetRecentlyWatched(dulguun, take: 5))
            Console.WriteLine($" - FilmId={entry.FilmId} on {entry.WatchedOn} rewatch={entry.Rewatch} reviewId={entry.ReviewId}");
        Console.WriteLine();

        Console.WriteLine("Watchlist:");
        foreach (var item in watchlistService.Get(dulguun))
            Console.WriteLine($" - FilmId={item.FilmId}");
        Console.WriteLine();

        Console.WriteLine("Latest Review Engagements:");
        Console.WriteLine($"Likes={review.LikeCount}, Shares={review.ShareCount}, Comments={review.Comments.Count}");
        foreach (var c in review.Comments)
            Console.WriteLine($" - {c.UserId}: {c.Text} ({c.CreatedAt})");
        Console.WriteLine();

        Console.WriteLine("Lists:");
        Console.WriteLine($" - {myList.Title} | Films={myList.FilmIds.Count} | Likes={myList.LikeCount} | Comments={myList.Comments.Count}");

        Console.WriteLine("\nDONE.");
    }
}