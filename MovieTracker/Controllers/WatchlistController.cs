using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieTracker.Services.Interfaces;
using System.Security.Claims;

namespace MovieTracker.Controllers
{
    [Authorize]
    public class WatchlistController : Controller
    {
        private readonly IWatchlistService watchlistService;

        public WatchlistController(IWatchlistService watchlistService)
        {
            this.watchlistService = watchlistService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var watchlist = await watchlistService.GetAllAsync(userId);

            return View(watchlist);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int movieId)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            bool success = await watchlistService.AddAsync(userId, movieId);

            if (success)
            {
                TempData["SuccessMessage"] =
                    "Movie added to your watchlist successfully!";
            }
            else
            {
                TempData["ErrorMessage"] =
                    "Unable to add movie. It may already be in your watchlist or no longer exist.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int movieId)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            bool success = await watchlistService.RemoveAsync(userId, movieId);

            if (success)
            {
                TempData["SuccessMessage"] =
                    "Movie removed from your watchlist successfully!";
            }
            else
            {
                TempData["ErrorMessage"] =
                    "This movie was not found in your watchlist.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleWatched(int movieId)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            bool success = await watchlistService.ToggleWatchedAsync(userId, movieId);

            if (success)
            {
                TempData["SuccessMessage"] =
                    "Movie watched status updated successfully!";
            }
            else
            {
                TempData["ErrorMessage"] =
                    "Unable to update the watched status.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}