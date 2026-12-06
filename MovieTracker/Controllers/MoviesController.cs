using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MovieTracker.Models;
using MovieTracker.Models.ViewModels;
using MovieTracker.Services.Interfaces;
using System.Security.Claims;

namespace MovieTracker.Controllers
{
    public class MoviesController : Controller
    {
        private readonly IMovieService _movieService;
        private readonly IReviewService _reviewService;

        public MoviesController(
            IMovieService movieService,
            IReviewService reviewService)
        {
            _movieService = movieService;
            _reviewService = reviewService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            string? searchTerm,
            int? genreId,
            int? directorId,
            string? sortOrder,
            int page = 1)
        {
            const int pageSize = 10;

            var result = await _movieService.GetFilteredAsync(
                searchTerm,
                genreId,
                directorId,
                sortOrder,
                page,
                pageSize);

            int totalPages = Math.Max(1,
                (int)Math.Ceiling(
                    (double)result.TotalMovies / pageSize));

            page = Math.Clamp(page, 1, totalPages);

            var model = new MovieFilterViewModel
            {
                SearchTerm = searchTerm,
                GenreId = genreId,
                DirectorId = directorId,
                SortOrder = sortOrder ?? "title_asc",

                Movies = result.Movies,

                Genres = await _movieService.GetGenresAsync(),

                Directors = await _movieService.GetDirectorsAsync(),

                CurrentPage = page,
                PageSize = pageSize,
                TotalMovies = result.TotalMovies
            };

            return View(model);
        }

        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadDropdownsAsync();

            return View();
        }

        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Movie movie)
        {
            if (ModelState.IsValid)
            {
                await _movieService.CreateAsync(movie);

                return RedirectToAction(nameof(Index));
            }

            await LoadDropdownsAsync(
                movie.GenreId,
                movie.DirectorId
            );

            return View(movie);
        }

        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var movie = await _movieService.GetByIdAsync(id);

            if (movie == null)
            {
                return NotFound();
            }

            await LoadDropdownsAsync(
                movie.GenreId,
                movie.DirectorId
            );

            return View(movie);
        }

        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Movie movie)
        {
            if (id != movie.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                bool updated = await _movieService
                    .UpdateAsync(id, movie);

                if (!updated)
                {
                    return NotFound();
                }

                return RedirectToAction(nameof(Index));
            }

            await LoadDropdownsAsync(
                movie.GenreId,
                movie.DirectorId
            );

            return View(movie);
        }

        [Authorize(Roles = "Administrator")]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var movie = await _movieService.GetByIdAsync(id);

            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        [Authorize(Roles = "Administrator")]
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            bool deleted = await _movieService.DeleteAsync(id);

            if (!deleted)
            {
                return NotFound();
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _movieService.GetByIdAsync(id);

            if (movie == null)
            {
                return NotFound();
            }

            var reviews = await _reviewService.GetByMovieIdAsync(id);

            ViewBag.Reviews = reviews;

            string? userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            ViewBag.CurrentUserId = userId;

            ViewBag.HasReviewed = userId != null &&
                await _reviewService.ExistsAsync(userId, id);

            ViewBag.AverageRating = reviews.Any()
                ? reviews.Average(r => r.Rating)
                : 0.0;

            ViewBag.ReviewCount = reviews.Count;

            return View(movie);
        }

        private async Task LoadDropdownsAsync(
            int? genreId = null,
            int? directorId = null)
        {
            ViewBag.Genres = new SelectList(
                await _movieService.GetGenresAsync(),
                "Id",
                "Name",
                genreId
            );

            ViewBag.Directors = new SelectList(
                await _movieService.GetDirectorsAsync(),
                "Id",
                "Name",
                directorId
            );
        }
    }
}