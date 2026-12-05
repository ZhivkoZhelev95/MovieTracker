using MovieTracker.Models;

namespace MovieTracker.Services.Interfaces
{
    public interface IWatchlistService
    {
        Task<List<Watchlist>> GetAllAsync(string userId);

        Task<bool> AddAsync(string userId, int movieId);

        Task<bool> RemoveAsync(string userId, int movieId);

        Task<bool> ToggleWatchedAsync(string userId, int movieId);

        Task<bool> ExistsAsync(string userId, int movieId);
    }
}
