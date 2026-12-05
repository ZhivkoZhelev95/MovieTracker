using Microsoft.EntityFrameworkCore;
using MovieTracker.Data;
using MovieTracker.Models;
using MovieTracker.Services.Interfaces;

namespace MovieTracker.Services
{
    public class WatchlistService : IWatchlistService
    {
        private readonly ApplicationDbContext _context;

        public WatchlistService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Watchlist>> GetAllAsync(string userId)
        {
            return await _context.Watchlists
                .AsNoTracking()
                .Where(w => w.UserId == userId)
                .Include(w => w.Movie)
                    .ThenInclude(m => m.Genre)
                .Include(w => w.Movie)
                    .ThenInclude(m => m.Director)
                .OrderByDescending(w => w.AddedOn)
                .ToListAsync();
        }

        public async Task<bool> AddAsync(string userId, int movieId)
        {
            bool movieExists = await _context.Movies
                .AnyAsync(m => m.Id == movieId);

            if (!movieExists)
            {
                return false;
            }

            bool userExists = await _context.Users
                .AnyAsync(u => u.Id == userId);

            if (!userExists)
            {
                return false;
            }

            if (await ExistsAsync(userId, movieId))
            {
                return false;
            }

            var watchlist = new Watchlist
            {
                UserId = userId,
                MovieId = movieId,
                IsWatched = false,
                AddedOn = DateTime.UtcNow
            };

            _context.Watchlists.Add(watchlist);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> RemoveAsync(
            string userId, int movieId)
        {
            var watchlist = await _context.Watchlists
                .FirstOrDefaultAsync(w =>
                    w.UserId == userId &&
                    w.MovieId == movieId);

            if (watchlist == null)
            {
                return false;
            }

            _context.Watchlists.Remove(watchlist);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ToggleWatchedAsync(
            string userId, int movieId)
        {
            var watchlist = await _context.Watchlists
                .FirstOrDefaultAsync(w =>
                    w.UserId == userId &&
                    w.MovieId == movieId);

            if (watchlist == null)
            {
                return false;
            }

            watchlist.IsWatched = !watchlist.IsWatched;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ExistsAsync(
            string userId, int movieId)
        {
            return await _context.Watchlists
                .AnyAsync(w =>
                    w.UserId == userId &&
                    w.MovieId == movieId);
        }
    }
}