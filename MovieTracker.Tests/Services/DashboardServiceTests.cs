using Microsoft.EntityFrameworkCore;
using MovieTracker.Data;
using MovieTracker.Models;
using MovieTracker.Services;
using NUnit.Framework;
using System;
using System.Threading.Tasks;

namespace MovieTracker.Tests.Services
{
    [TestFixture]
    public class DashboardServiceTests
    {
        private ApplicationDbContext _context = null!;
        private DashboardService _service = null!;

        private const string UserId = "test-user-1";

        [SetUp]
        public async Task Setup()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);

            await _context.Database.EnsureCreatedAsync();

            _service = new DashboardService(_context);
        }

        [TearDown]
        public async Task TearDown()
        {
            await _context.Database.EnsureDeletedAsync();
            await _context.DisposeAsync();
        }

        private async Task AddTestUserAsync()
        {
            _context.Users.Add(new ApplicationUser
            {
                Id = UserId,
                UserName = "testuser",
                Email = "test@example.com"
            });

            await _context.SaveChangesAsync();
        }

        [Test]
        public async Task GetStatisticsAsync_ReturnsCorrectMovieCount()
        {
            var result = await _service.GetStatisticsAsync();

            Assert.That(result.TotalMovies, Is.EqualTo(20));
        }

        [Test]
        public async Task GetStatisticsAsync_ReturnsCorrectGenreCount()
        {
            var result = await _service.GetStatisticsAsync();

            Assert.That(result.TotalGenres, Is.EqualTo(10));
        }

        [Test]
        public async Task GetStatisticsAsync_ReturnsCorrectDirectorCount()
        {
            var result = await _service.GetStatisticsAsync();

            Assert.That(result.TotalDirectors, Is.EqualTo(20));
        }

        [Test]
        public async Task GetStatisticsAsync_ReturnsCorrectUserCount()
        {
            await AddTestUserAsync();

            var result = await _service.GetStatisticsAsync();

            Assert.That(result.TotalUsers, Is.EqualTo(1));
        }

        [Test]
        public async Task GetStatisticsAsync_ReturnsCorrectReviewCount()
        {
            await AddTestUserAsync();

            _context.Reviews.Add(new Review
            {
                UserId = UserId,
                MovieId = 101,
                Rating = 9,
                Content = "This is an excellent movie.",
                CreatedOn = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();

            var result = await _service.GetStatisticsAsync();

            Assert.That(result.TotalReviews, Is.EqualTo(1));
        }

        [Test]
        public async Task GetStatisticsAsync_ReturnsCorrectWatchlistCount()
        {
            await AddTestUserAsync();

            _context.Watchlists.AddRange(
                new Watchlist
                {
                    UserId = UserId,
                    MovieId = 101,
                    IsWatched = false,
                    AddedOn = DateTime.UtcNow
                },
                new Watchlist
                {
                    UserId = UserId,
                    MovieId = 102,
                    IsWatched = true,
                    AddedOn = DateTime.UtcNow
                });

            await _context.SaveChangesAsync();

            var result = await _service.GetStatisticsAsync();

            Assert.That(result.TotalWatchlistEntries, Is.EqualTo(2));
        }

        [Test]
        public async Task GetStatisticsAsync_CountsOnlyWatchedMovies()
        {
            await AddTestUserAsync();

            _context.Watchlists.AddRange(
                new Watchlist
                {
                    UserId = UserId,
                    MovieId = 101,
                    IsWatched = true,
                    AddedOn = DateTime.UtcNow
                },
                new Watchlist
                {
                    UserId = UserId,
                    MovieId = 102,
                    IsWatched = true,
                    AddedOn = DateTime.UtcNow
                },
                new Watchlist
                {
                    UserId = UserId,
                    MovieId = 103,
                    IsWatched = false,
                    AddedOn = DateTime.UtcNow
                });

            await _context.SaveChangesAsync();

            var result = await _service.GetStatisticsAsync();

            Assert.That(result.TotalWatchlistEntries, Is.EqualTo(3));
            Assert.That(result.TotalWatchedMovies, Is.EqualTo(2));
        }

        [Test]
        public async Task GetStatisticsAsync_NoUserActivity_ReturnsZero()
        {
            var result = await _service.GetStatisticsAsync();

            Assert.That(result.TotalUsers, Is.Zero);
            Assert.That(result.TotalReviews, Is.Zero);
            Assert.That(result.TotalWatchlistEntries, Is.Zero);
            Assert.That(result.TotalWatchedMovies, Is.Zero);
        }

        [Test]
        public async Task GetStatisticsAsync_ReflectsUpdatedWatchedStatus()
        {
            await AddTestUserAsync();

            var entry = new Watchlist
            {
                UserId = UserId,
                MovieId = 101,
                IsWatched = false,
                AddedOn = DateTime.UtcNow
            };

            _context.Watchlists.Add(entry);

            await _context.SaveChangesAsync();

            var before = await _service.GetStatisticsAsync();

            entry.IsWatched = true;

            await _context.SaveChangesAsync();

            var after = await _service.GetStatisticsAsync();

            Assert.That(before.TotalWatchedMovies, Is.Zero);
            Assert.That(after.TotalWatchedMovies, Is.EqualTo(1));
            Assert.That(after.TotalWatchlistEntries, Is.EqualTo(1));
        }

        [Test]
        public async Task GetStatisticsAsync_EmptyDatabase_ReturnsAllZeros()
        {
            _context.Reviews.RemoveRange(_context.Reviews);
            _context.Watchlists.RemoveRange(_context.Watchlists);
            _context.Movies.RemoveRange(_context.Movies);
            _context.Users.RemoveRange(_context.Users);
            _context.Genres.RemoveRange(_context.Genres);
            _context.Directors.RemoveRange(_context.Directors);

            await _context.SaveChangesAsync();

            var result = await _service.GetStatisticsAsync();

            Assert.That(result.TotalMovies, Is.Zero);
            Assert.That(result.TotalUsers, Is.Zero);
            Assert.That(result.TotalReviews, Is.Zero);
            Assert.That(result.TotalWatchlistEntries, Is.Zero);
            Assert.That(result.TotalWatchedMovies, Is.Zero);
            Assert.That(result.TotalGenres, Is.Zero);
            Assert.That(result.TotalDirectors, Is.Zero);
        }
    }
}
