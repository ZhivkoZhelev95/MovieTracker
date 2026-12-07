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
    public class MovieServiceTests
    {
        private ApplicationDbContext _context = null!;
        private MovieService _service = null!;

        [SetUp]
        public async Task Setup()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);

            await _context.Database.EnsureCreatedAsync();

            _service = new MovieService(_context);
        }

        [TearDown]
        public async Task TearDown()
        {
            await _context.Database.EnsureDeletedAsync();
            await _context.DisposeAsync();
        }

        [Test]
        public async Task GetAllAsync_ReturnsAllMovies()
        {
            var movies = await _service.GetAllAsync();

            Assert.That(movies.Count, Is.EqualTo(20));
            Assert.That(movies.All(m => m.Genre != null), Is.True);
            Assert.That(movies.All(m => m.Director != null), Is.True);
        }

        [Test]
        public async Task GetByIdAsync_ExistingMovie_ReturnsMovie()
        {
            var movie = await _service.GetByIdAsync(101);

            Assert.That(movie, Is.Not.Null);
            Assert.That(movie!.Title, Is.EqualTo("The Dark Knight"));
        }

        [Test]
        public async Task GetByIdAsync_InvalidId_ReturnsNull()
        {
            var movie = await _service.GetByIdAsync(9999);

            Assert.That(movie, Is.Null);
        }

        [Test]
        public async Task CreateAsync_AddsNewMovie()
        {
            var movie = CreateTestMovie();

            await _service.CreateAsync(movie);

            var movies = await _service.GetAllAsync();
            var createdMovie = movies.Single(m => m.Title == "Test Movie");

            Assert.That(movies.Count, Is.EqualTo(21));
            Assert.That(createdMovie.ReleaseYear, Is.EqualTo(2025));
            Assert.That(createdMovie.Rating, Is.EqualTo(8.5m));
            Assert.That(createdMovie.Description, Is.EqualTo(movie.Description));
            Assert.That(createdMovie.ImageUrl, Is.EqualTo(movie.ImageUrl));
            Assert.That(createdMovie.GenreId, Is.EqualTo(movie.GenreId));
            Assert.That(createdMovie.DirectorId, Is.EqualTo(movie.DirectorId));
        }

        [Test]
        public async Task UpdateAsync_ExistingMovie_ReturnsTrue()
        {
            var movie = CreateTestMovie();
            movie.Title = "Updated Movie";
            movie.GenreId = 3;
            movie.DirectorId = 2;

            var result = await _service.UpdateAsync(101, movie);
            var updatedMovie = await _service.GetByIdAsync(101);

            Assert.That(result, Is.True);
            Assert.That(updatedMovie, Is.Not.Null);
            Assert.That(updatedMovie!.Title, Is.EqualTo(movie.Title));
            Assert.That(updatedMovie.Description, Is.EqualTo(movie.Description));
            Assert.That(updatedMovie.ReleaseYear, Is.EqualTo(movie.ReleaseYear));
            Assert.That(updatedMovie.Rating, Is.EqualTo(movie.Rating));
            Assert.That(updatedMovie.ImageUrl, Is.EqualTo(movie.ImageUrl));
            Assert.That(updatedMovie.GenreId, Is.EqualTo(movie.GenreId));
            Assert.That(updatedMovie.DirectorId, Is.EqualTo(movie.DirectorId));
        }

        [Test]
        public async Task UpdateAsync_InvalidId_ReturnsFalse()
        {
            var result = await _service.UpdateAsync(
                9999, CreateTestMovie());

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task DeleteAsync_ExistingMovie_ReturnsTrue()
        {
            var result = await _service.DeleteAsync(101);

            var movie = await _service.GetByIdAsync(101);

            Assert.That(result, Is.True);
            Assert.That(movie, Is.Null);
        }

        [Test]
        public async Task DeleteAsync_InvalidId_ReturnsFalse()
        {
            var result = await _service.DeleteAsync(9999);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task GetGenresAsync_ReturnsOrderedGenres()
        {
            var genres = await _service.GetGenresAsync();

            Assert.That(genres.Count, Is.EqualTo(10));
            Assert.That(
                genres.Select(g => g.Name),
                Is.Ordered.Ascending);
        }

        [Test]
        public async Task GetDirectorsAsync_ReturnsOrderedDirectors()
        {
            var directors = await _service.GetDirectorsAsync();

            Assert.That(directors.Count, Is.EqualTo(20));
            Assert.That(
                directors.Select(d => d.Name),
                Is.Ordered.Ascending);
        }

        [Test]
        public async Task GetFilteredAsync_SearchByTitle_ReturnsMatchingMovie()
        {
            var result = await _service.GetFilteredAsync(
                "  Inception  ", null, null, null, 1, 10);

            Assert.That(result.TotalMovies, Is.EqualTo(1));
            Assert.That(result.Movies.Single().Title, Is.EqualTo("Inception"));
        }

        [Test]
        public async Task GetFilteredAsync_FilterByGenre_ReturnsMatchingMovies()
        {
            var result = await _service.GetFilteredAsync(
                null, 5, null, null, 1, 10);

            Assert.That(result.TotalMovies, Is.EqualTo(4));
            Assert.That(
                result.Movies.All(m => m.GenreId == 5),
                Is.True);
        }

        [Test]
        public async Task GetFilteredAsync_FilterByDirector_ReturnsMatchingMovies()
        {
            var result = await _service.GetFilteredAsync(
                null, null, 1, null, 1, 10);

            Assert.That(result.TotalMovies, Is.EqualTo(4));
            Assert.That(
                result.Movies.All(m => m.DirectorId == 1),
                Is.True);
        }

        [Test]
        public async Task GetFilteredAsync_CombinedFilters_ReturnsMatchingMovies()
        {
            var result = await _service.GetFilteredAsync(
                null, 5, 1, null, 1, 10);

            Assert.That(result.TotalMovies, Is.EqualTo(2));
            Assert.That(
                result.Movies.All(m =>
                    m.GenreId == 5 && m.DirectorId == 1),
                Is.True);
        }

        [Test]
        public async Task GetFilteredAsync_NoMatches_ReturnsEmptyList()
        {
            var result = await _service.GetFilteredAsync(
                "NonexistentMovie", null, null, null, 1, 10);

            Assert.That(result.TotalMovies, Is.Zero);
            Assert.That(result.Movies, Is.Empty);
        }

        [Test]
        public async Task GetFilteredAsync_SortByTitleAscending()
        {
            var result = await _service.GetFilteredAsync(
                null, null, null, "title_asc", 1, 100);

            Assert.That(
                result.Movies.Select(m => m.Title),
                Is.Ordered.Ascending);
        }

        [Test]
        public async Task GetFilteredAsync_SortByTitleDescending()
        {
            var result = await _service.GetFilteredAsync(
                null, null, null, "title_desc", 1, 100);

            Assert.That(
                result.Movies.Select(m => m.Title),
                Is.Ordered.Descending);
        }

        [Test]
        public async Task GetFilteredAsync_SortByYearAscending()
        {
            var result = await _service.GetFilteredAsync(
                null, null, null, "year_asc", 1, 100);

            Assert.That(
                result.Movies.Select(m => m.ReleaseYear),
                Is.Ordered.Ascending);
        }

        [Test]
        public async Task GetFilteredAsync_SortByYearDescending()
        {
            var result = await _service.GetFilteredAsync(
                null, null, null, "year_desc", 1, 100);

            Assert.That(
                result.Movies.Select(m => m.ReleaseYear),
                Is.Ordered.Descending);
        }

        [Test]
        public async Task GetFilteredAsync_SortByRatingAscending()
        {
            var result = await _service.GetFilteredAsync(
                null, null, null, "rating_asc", 1, 100);

            Assert.That(
                result.Movies.Select(m => m.Rating),
                Is.Ordered.Ascending);
        }

        [Test]
        public async Task GetFilteredAsync_SortByRatingDescending()
        {
            var result = await _service.GetFilteredAsync(
                null, null, null, "rating_desc", 1, 100);

            Assert.That(
                result.Movies.Select(m => m.Rating),
                Is.Ordered.Descending);
        }

        [Test]
        public async Task GetFilteredAsync_Pagination_ReturnsCorrectPage()
        {
            var firstPage = await _service.GetFilteredAsync(
                null, null, null, null, 1, 5);

            var secondPage = await _service.GetFilteredAsync(
                null, null, null, null, 2, 5);

            Assert.That(firstPage.TotalMovies, Is.EqualTo(20));
            Assert.That(secondPage.TotalMovies, Is.EqualTo(20));
            Assert.That(firstPage.Movies.Count, Is.EqualTo(5));
            Assert.That(secondPage.Movies.Count, Is.EqualTo(5));

            var duplicateIds = firstPage.Movies
                .Select(m => m.Id)
                .Intersect(secondPage.Movies.Select(m => m.Id));

            Assert.That(duplicateIds, Is.Empty);

            Assert.That(
                secondPage.Movies.First().Title,
                Is.EqualTo("Gladiator"));
        }

        [Test]
        public async Task GetFilteredAsync_InvalidPage_ClampsToFirstPage()
        {
            var result = await _service.GetFilteredAsync(
                null, null, null, null, -5, 5);

            Assert.That(result.Movies.Count, Is.EqualTo(5));
            Assert.That(result.Movies.First().Title, Is.EqualTo("Alien"));
        }

        [Test]
        public async Task GetFilteredAsync_PageTooHigh_ClampsToLastPage()
        {
            var result = await _service.GetFilteredAsync(
                null, null, null, null, 999, 5);

            Assert.That(result.Movies.Count, Is.EqualTo(5));
            Assert.That(result.Movies.Last().Title, Is.EqualTo("Titanic"));
        }

        [Test]
        public async Task GetFilteredAsync_InvalidPageSize_ClampsToOne()
        {
            var result = await _service.GetFilteredAsync(
                null, null, null, null, 1, 0);

            Assert.That(result.Movies.Count, Is.EqualTo(1));
            Assert.That(result.TotalMovies, Is.EqualTo(20));
        }

        [Test]
        public async Task GetFilteredAsync_LargePageSize_ReturnsAvailableMovies()
        {
            var result = await _service.GetFilteredAsync(
                null, null, null, null, 1, 500);

            Assert.That(result.Movies.Count, Is.EqualTo(20));
        }

        private static Movie CreateTestMovie()
        {
            return new Movie
            {
                Title = "Test Movie",
                Description = "This is a movie created for automated testing.",
                ReleaseYear = 2025,
                Rating = 8.5m,
                ImageUrl = "https://example.com/movie.jpg",
                GenreId = 1,
                DirectorId = 1
            };
        }
    }
}
