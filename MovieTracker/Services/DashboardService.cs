using Microsoft.EntityFrameworkCore;
using MovieTracker.Data;
using MovieTracker.Models.ViewModels;
using MovieTracker.Services.Interfaces;

namespace MovieTracker.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;

        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardViewModel> GetStatisticsAsync()
        {
            return new DashboardViewModel
            {
                TotalMovies = await _context.Movies.CountAsync(),

                TotalUsers = await _context.Users.CountAsync(),

                TotalReviews = await _context.Reviews.CountAsync(),

                TotalWatchlistEntries = await _context.Watchlists.CountAsync(),

                TotalWatchedMovies = await _context.Watchlists
                    .CountAsync(w => w.IsWatched),

                TotalGenres = await _context.Genres.CountAsync(),

                TotalDirectors = await _context.Directors.CountAsync()
            };
        }
    }
}