using MovieTracker.Models;

namespace MovieTracker.Services.Interfaces
{
    public interface IReviewService
    {
        Task<List<Review>> GetByMovieIdAsync(int movieId);

        Task<Review?> GetByIdAsync(int id);

        Task<bool> AddAsync(
            string userId, int movieId, int rating, string content);

        Task<bool> UpdateAsync(
            int id, string userId, int rating, string content);

        Task<bool> DeleteAsync(int id, string userId);

        Task<bool> ExistsAsync(string userId, int movieId);
    }
}