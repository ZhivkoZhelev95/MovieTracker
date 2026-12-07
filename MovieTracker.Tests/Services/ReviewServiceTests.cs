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
    public class ReviewServiceTests
    {
        private ApplicationDbContext _context = null!;
        private ReviewService _service = null!;

        private const string UserId = "test-user-1";
        private const string OtherUserId = "test-user-2";
        private const string ValidContent = "This is an excellent movie.";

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

            _service = new ReviewService(_context);
        }

        [TearDown]
        public async Task TearDown()
        {
            await _context.Database.EnsureDeletedAsync();
            await _context.DisposeAsync();
        }

        [Test]
        public async Task AddAsync_ValidReview_ReturnsTrue()
        {
            var result = await _service.AddAsync(
                UserId, 101, 9, ValidContent);

            var review = await _context.Reviews.SingleAsync();

            Assert.That(result, Is.True);
            Assert.That(review.UserId, Is.EqualTo(UserId));
            Assert.That(review.MovieId, Is.EqualTo(101));
            Assert.That(review.Rating, Is.EqualTo(9));
            Assert.That(review.Content, Is.EqualTo(ValidContent));
        }

        [TestCase(0)]
        [TestCase(11)]
        public async Task AddAsync_InvalidRating_ReturnsFalse(int rating)
        {
            var result = await _service.AddAsync(
                UserId, 101, rating, ValidContent);

            Assert.That(result, Is.False);
            Assert.That(await _context.Reviews.CountAsync(), Is.Zero);
        }

        [TestCase(1)]
        [TestCase(10)]
        public async Task AddAsync_BoundaryRating_ReturnsTrue(int rating)
        {
            var result = await _service.AddAsync(
                UserId, 101, rating, ValidContent);

            Assert.That(result, Is.True);

            var review = await _context.Reviews.SingleAsync();

            Assert.That(review.Rating, Is.EqualTo(rating));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("     ")]
        [TestCase("Too short")]
        [TestCase("   Short   ")]
        public async Task AddAsync_InvalidContent_ReturnsFalse(string? content)
        {
            var result = await _service.AddAsync(
                UserId, 101, 8, content!);

            Assert.That(result, Is.False);
            Assert.That(await _context.Reviews.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task AddAsync_ContentTooLong_ReturnsFalse()
        {
            string content = new string('a', 1001);

            var result = await _service.AddAsync(
                UserId, 101, 8, content);

            Assert.That(result, Is.False);
            Assert.That(await _context.Reviews.CountAsync(), Is.Zero);
        }

        [TestCase(10)]
        [TestCase(1000)]
        public async Task AddAsync_BoundaryContentLength_ReturnsTrue(int length)
        {
            string content = new string('a', length);

            var result = await _service.AddAsync(
                UserId, 101, 8, content);

            Assert.That(result, Is.True);

            var review = await _context.Reviews.SingleAsync();

            Assert.That(review.Content.Length, Is.EqualTo(length));
        }

        [Test]
        public async Task AddAsync_TrimsContent()
        {
            var result = await _service.AddAsync(
                UserId, 101, 8, "   Excellent movie!   ");

            var review = await _context.Reviews.SingleAsync();

            Assert.That(result, Is.True);
            Assert.That(review.Content, Is.EqualTo("Excellent movie!"));
        }

        [Test]
        public async Task AddAsync_InvalidMovie_ReturnsFalse()
        {
            var result = await _service.AddAsync(
                UserId, 9999, 8, ValidContent);

            Assert.That(result, Is.False);
            Assert.That(await _context.Reviews.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task AddAsync_InvalidUser_ReturnsFalse()
        {
            var result = await _service.AddAsync(
                "invalid-user", 101, 8, ValidContent);

            Assert.That(result, Is.False);
            Assert.That(await _context.Reviews.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task AddAsync_DuplicateReview_ReturnsFalse()
        {
            await _service.AddAsync(
                UserId, 101, 8, ValidContent);

            var result = await _service.AddAsync(
                UserId, 101, 9, "Another excellent review.");

            Assert.That(result, Is.False);
            Assert.That(await _context.Reviews.CountAsync(), Is.EqualTo(1));
        }

        [Test]
        public async Task AddAsync_DifferentUsersCanReviewSameMovie()
        {
            var firstResult = await _service.AddAsync(
                UserId, 101, 8, ValidContent);

            var secondResult = await _service.AddAsync(
                OtherUserId, 101, 9, ValidContent);

            Assert.That(firstResult, Is.True);
            Assert.That(secondResult, Is.True);
            Assert.That(await _context.Reviews.CountAsync(), Is.EqualTo(2));
        }

        [Test]
        public async Task GetByMovieIdAsync_ReturnsOnlySelectedMovieReviews()
        {
            await _service.AddAsync(UserId, 101, 8, ValidContent);
            await _service.AddAsync(OtherUserId, 101, 9, ValidContent);
            await _service.AddAsync(UserId, 102, 7, ValidContent);

            var result = await _service.GetByMovieIdAsync(101);

            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result.All(r => r.MovieId == 101), Is.True);
            Assert.That(result.All(r => r.User != null), Is.True);
        }

        [Test]
        public async Task GetByMovieIdAsync_NoReviews_ReturnsEmptyList()
        {
            var result = await _service.GetByMovieIdAsync(101);

            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task GetByMovieIdAsync_ReturnsNewestReviewsFirst()
        {
            _context.Reviews.AddRange(
                new Review
                {
                    UserId = UserId,
                    MovieId = 101,
                    Rating = 8,
                    Content = ValidContent,
                    CreatedOn = DateTime.UtcNow.AddDays(-2)
                },
                new Review
                {
                    UserId = OtherUserId,
                    MovieId = 101,
                    Rating = 9,
                    Content = ValidContent,
                    CreatedOn = DateTime.UtcNow.AddDays(-1)
                });

            await _context.SaveChangesAsync();

            var result = await _service.GetByMovieIdAsync(101);

            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result.First().UserId, Is.EqualTo(OtherUserId));
            Assert.That(result.Last().UserId, Is.EqualTo(UserId));
        }

        [Test]
        public async Task GetByIdAsync_ExistingReview_ReturnsReview()
        {
            await _service.AddAsync(UserId, 101, 8, ValidContent);

            int id = await _context.Reviews
                .Select(r => r.Id)
                .SingleAsync();

            var result = await _service.GetByIdAsync(id);

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Id, Is.EqualTo(id));
            Assert.That(result.Movie, Is.Not.Null);
            Assert.That(result.User, Is.Not.Null);
            Assert.That(result.Content, Is.EqualTo(ValidContent));
        }

        [Test]
        public async Task GetByIdAsync_NonexistentReview_ReturnsNull()
        {
            var result = await _service.GetByIdAsync(9999);

            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task UpdateAsync_ValidReview_ReturnsTrue()
        {
            await _service.AddAsync(UserId, 101, 8, ValidContent);

            int id = await _context.Reviews
                .Select(r => r.Id)
                .SingleAsync();

            var result = await _service.UpdateAsync(
                id, UserId, 10, "   Updated movie review.   ");

            var review = await _context.Reviews
                .AsNoTracking()
                .SingleAsync();

            Assert.That(result, Is.True);
            Assert.That(review.Rating, Is.EqualTo(10));
            Assert.That(review.Content, Is.EqualTo("Updated movie review."));
        }

        [Test]
        public async Task UpdateAsync_InvalidRating_ReturnsFalse()
        {
            await _service.AddAsync(UserId, 101, 8, ValidContent);

            int id = await _context.Reviews
                .Select(r => r.Id)
                .SingleAsync();

            var result = await _service.UpdateAsync(
                id, UserId, 11, ValidContent);

            var review = await _context.Reviews
                .AsNoTracking()
                .SingleAsync();

            Assert.That(result, Is.False);
            Assert.That(review.Rating, Is.EqualTo(8));
        }

        [Test]
        public async Task UpdateAsync_InvalidContent_ReturnsFalse()
        {
            await _service.AddAsync(UserId, 101, 8, ValidContent);

            int id = await _context.Reviews
                .Select(r => r.Id)
                .SingleAsync();

            var result = await _service.UpdateAsync(
                id, UserId, 9, "Short");

            var review = await _context.Reviews
                .AsNoTracking()
                .SingleAsync();

            Assert.That(result, Is.False);
            Assert.That(review.Rating, Is.EqualTo(8));
            Assert.That(review.Content, Is.EqualTo(ValidContent));
        }

        [Test]
        public async Task UpdateAsync_NonexistentReview_ReturnsFalse()
        {
            var result = await _service.UpdateAsync(
                9999, UserId, 8, ValidContent);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task UpdateAsync_OtherUsersReview_ReturnsFalse()
        {
            await _service.AddAsync(OtherUserId, 101, 8, ValidContent);

            int id = await _context.Reviews
                .Select(r => r.Id)
                .SingleAsync();

            var result = await _service.UpdateAsync(
                id, UserId, 10, "Unauthorized modification.");

            var review = await _context.Reviews
                .AsNoTracking()
                .SingleAsync();

            Assert.That(result, Is.False);
            Assert.That(review.Rating, Is.EqualTo(8));
            Assert.That(review.Content, Is.EqualTo(ValidContent));
        }

        [Test]
        public async Task DeleteAsync_ExistingReview_ReturnsTrue()
        {
            await _service.AddAsync(UserId, 101, 8, ValidContent);

            int id = await _context.Reviews
                .Select(r => r.Id)
                .SingleAsync();

            var result = await _service.DeleteAsync(id, UserId);

            Assert.That(result, Is.True);
            Assert.That(await _context.Reviews.CountAsync(), Is.Zero);
        }

        [Test]
        public async Task DeleteAsync_NonexistentReview_ReturnsFalse()
        {
            var result = await _service.DeleteAsync(9999, UserId);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task DeleteAsync_OtherUsersReview_ReturnsFalse()
        {
            await _service.AddAsync(OtherUserId, 101, 8, ValidContent);

            int id = await _context.Reviews
                .Select(r => r.Id)
                .SingleAsync();

            var result = await _service.DeleteAsync(id, UserId);

            Assert.That(result, Is.False);
            Assert.That(await _context.Reviews.CountAsync(), Is.EqualTo(1));
        }

        [Test]
        public async Task ExistsAsync_ExistingReview_ReturnsTrue()
        {
            await _service.AddAsync(UserId, 101, 8, ValidContent);

            var result = await _service.ExistsAsync(UserId, 101);

            Assert.That(result, Is.True);
        }

        [Test]
        public async Task ExistsAsync_NonexistentReview_ReturnsFalse()
        {
            var result = await _service.ExistsAsync(UserId, 101);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task ExistsAsync_OtherUsersReview_ReturnsFalse()
        {
            await _service.AddAsync(OtherUserId, 101, 8, ValidContent);

            var result = await _service.ExistsAsync(UserId, 101);

            Assert.That(result, Is.False);
        }
    }
}
