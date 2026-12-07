using Microsoft.EntityFrameworkCore;
using MovieTracker.Data;
using MovieTracker.Models;
using MovieTracker.Services;
using NUnit.Framework;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MovieTracker.Tests.Services
{
    [TestFixture]
    public class WatchlistServiceTests
    {
        private ApplicationDbContext _context = null!;
        private WatchlistService _service = null!;

        private const string UserId = "test-user-1";
        private const string OtherUserId = "test-user-2";

        [SetUp]
        public async Task Setup()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);

            await _context.Database.EnsureCreatedAsync();

            _context.Users.AddRange(
                new ApplicationUser
                {
                    Id = UserId,
                    UserName = "testuser1",
                    Email = "test1@example.com"
                },
                new ApplicationUser
                {
                    Id = OtherUserId,
                    UserName = "testuser2",
                    Email = "test2@example.com"
                });

            await _context.SaveChangesAsync();

            _service = new WatchlistService(_context);
        }

        [TearDown]
        public async Task TearDown()
        {
            await _context.Database.EnsureDeletedAsync();
            await _context.DisposeAsync();
        }

        [Test]
        public async Task AddAsync_ValidMovieAndUser_ReturnsTrue()
        {
            var result = await _service.AddAsync(UserId, 101);

            var entry = await _context.Watchlists
                .SingleAsync();

            Assert.That(result, Is.True);
            Assert.That(entry.UserId, Is.EqualTo(UserId));
            Assert.That(entry.MovieId, Is.EqualTo(101));
            Assert.That(entry.IsWatched, Is.False);
        }

        [Test]
        public async Task AddAsync_InvalidMovie_ReturnsFalse()
        {
            var result = await _service.AddAsync(UserId, 9999);

            Assert.That(result, Is.False);
            Assert.That(await _context.Watchlists.CountAsync(),
                Is.Zero);
        }

        [Test]
        public async Task AddAsync_InvalidUser_ReturnsFalse()
        {
            var result = await _service.AddAsync(
                "invalid-user", 101);

            Assert.That(result, Is.False);
            Assert.That(await _context.Watchlists.CountAsync(),
                Is.Zero);
        }

        [Test]
        public async Task AddAsync_DuplicateMovie_ReturnsFalse()
        {
            await _service.AddAsync(UserId, 101);

            var result = await _service.AddAsync(UserId, 101);

            Assert.That(result, Is.False);
            Assert.That(await _context.Watchlists.CountAsync(),
                Is.EqualTo(1));
        }

        [Test]
        public async Task AddAsync_DifferentUsersCanAddSameMovie()
        {
            var firstResult = await _service.AddAsync(
                UserId, 101);

            var secondResult = await _service.AddAsync(
                OtherUserId, 101);

            Assert.That(firstResult, Is.True);
            Assert.That(secondResult, Is.True);
            Assert.That(await _context.Watchlists.CountAsync(),
                Is.EqualTo(2));
        }

        [Test]
        public async Task GetAllAsync_ReturnsOnlyCurrentUserMovies()
        {
            await _service.AddAsync(UserId, 101);
            await _service.AddAsync(UserId, 102);
            await _service.AddAsync(OtherUserId, 103);

            var result = await _service.GetAllAsync(UserId);

            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result.All(w => w.UserId == UserId),
                Is.True);

            Assert.That(result.All(w => w.Movie != null),
                Is.True);

            Assert.That(result.All(w => w.Movie.Genre != null),
                Is.True);

            Assert.That(result.All(w => w.Movie.Director != null),
                Is.True);
        }

        [Test]
        public async Task GetAllAsync_EmptyWatchlist_ReturnsEmptyList()
        {
            var result = await _service.GetAllAsync(UserId);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task GetAllAsync_ReturnsNewestEntriesFirst()
        {
            _context.Watchlists.AddRange(
                new Watchlist
                {
                    UserId = UserId,
                    MovieId = 101,
                    IsWatched = false,
                    AddedOn = DateTime.UtcNow.AddDays(-2)
                },
                new Watchlist
                {
                    UserId = UserId,
                    MovieId = 102,
                    IsWatched = false,
                    AddedOn = DateTime.UtcNow.AddDays(-1)
                });

            await _context.SaveChangesAsync();

            var result = await _service.GetAllAsync(UserId);

            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result.First().MovieId, Is.EqualTo(102));
            Assert.That(result.Last().MovieId, Is.EqualTo(101));
        }

        [Test]
        public async Task RemoveAsync_ExistingEntry_ReturnsTrue()
        {
            await _service.AddAsync(UserId, 101);

            var result = await _service.RemoveAsync(UserId, 101);

            Assert.That(result, Is.True);
            Assert.That(await _service.ExistsAsync(UserId, 101),
                Is.False);
        }

        [Test]
        public async Task RemoveAsync_NonexistentEntry_ReturnsFalse()
        {
            var result = await _service.RemoveAsync(UserId, 101);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task RemoveAsync_OtherUsersEntry_ReturnsFalse()
        {
            await _service.AddAsync(OtherUserId, 101);

            var result = await _service.RemoveAsync(UserId, 101);

            Assert.That(result, Is.False);
            Assert.That(
                await _service.ExistsAsync(OtherUserId, 101),
                Is.True);
        }

        [Test]
        public async Task ToggleWatchedAsync_UnwatchedMovie_BecomesWatched()
        {
            await _service.AddAsync(UserId, 101);

            var result = await _service.ToggleWatchedAsync(
                UserId, 101);

            var entry = await _context.Watchlists.SingleAsync();

            Assert.That(result, Is.True);
            Assert.That(entry.IsWatched, Is.True);
        }

        [Test]
        public async Task ToggleWatchedAsync_WatchedMovie_BecomesUnwatched()
        {
            await _service.AddAsync(UserId, 101);

            await _service.ToggleWatchedAsync(UserId, 101);

            var result = await _service.ToggleWatchedAsync(
                UserId, 101);

            var entry = await _context.Watchlists.SingleAsync();

            Assert.That(result, Is.True);
            Assert.That(entry.IsWatched, Is.False);
        }

        [Test]
        public async Task ToggleWatchedAsync_NonexistentEntry_ReturnsFalse()
        {
            var result = await _service.ToggleWatchedAsync(
                UserId, 101);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task ToggleWatchedAsync_OtherUsersEntry_ReturnsFalse()
        {
            await _service.AddAsync(OtherUserId, 101);

            var result = await _service.ToggleWatchedAsync(
                UserId, 101);

            var entry = await _context.Watchlists.SingleAsync();

            Assert.That(result, Is.False);
            Assert.That(entry.IsWatched, Is.False);
        }

        [Test]
        public async Task ExistsAsync_ExistingEntry_ReturnsTrue()
        {
            await _service.AddAsync(UserId, 101);

            var result = await _service.ExistsAsync(UserId, 101);

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task ExistsAsync_NonexistentEntry_ReturnsFalse()
        {
            var result = await _service.ExistsAsync(UserId, 101);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task ExistsAsync_OtherUsersEntry_ReturnsFalse()
        {
            await _service.AddAsync(OtherUserId, 101);

            var result = await _service.ExistsAsync(UserId, 101);

            Assert.That(result, Is.False);
        }
    }
}
