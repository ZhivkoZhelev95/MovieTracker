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

            await watchlistService.AddAsync(userId, movieId);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int movieId)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            await watchlistService.RemoveAsync(userId, movieId);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleWatched(int movieId)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            await watchlistService.ToggleWatchedAsync(userId, movieId);

            return RedirectToAction(nameof(Index));
        }
    }
}