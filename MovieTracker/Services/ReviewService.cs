using Microsoft.EntityFrameworkCore;
using MovieTracker.Data;
using MovieTracker.Models;
using MovieTracker.Services.Interfaces;

namespace MovieTracker.Services
{
    public class ReviewService : IReviewService
    {
        private readonly ApplicationDbContext _context;

        public ReviewService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Review>> GetByMovieIdAsync(int movieId)
        {
            return await _context.Reviews
                .AsNoTracking()
                .Where(r => r.MovieId == movieId)
                .Include(r => r.User)
                .OrderByDescending(r => r.CreatedOn)
                .ToListAsync();
        }

        public async Task<Review?> GetByIdAsync(int id)
        {
            return await _context.Reviews
                .AsNoTracking()
                .Include(r => r.Movie)
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task<bool> AddAsync(
            string userId,
            int movieId,
            int rating,
            string content)
        {
            if (!IsValidReview(rating, content))
            {
                return false;
            }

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

            var review = new Review
            {
                UserId = userId,
                MovieId = movieId,
                Rating = rating,
                Content = content.Trim(),
                CreatedOn = DateTime.UtcNow
            };

            _context.Reviews.Add(review);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateAsync(
            int id,
            string userId,
            int rating,
            string content)
        {
            if (!IsValidReview(rating, content))
            {
                return false;
            }

            var review = await _context.Reviews
                .FirstOrDefaultAsync(r =>
                    r.Id == id &&
                    r.UserId == userId);

            if (review == null)
            {
                return false;
            }

            review.Rating = rating;
            review.Content = content.Trim();

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id, string userId)
        {
            var review = await _context.Reviews
                .FirstOrDefaultAsync(r =>
                    r.Id == id &&
                    r.UserId == userId);

            if (review == null)
            {
                return false;
            }

            _context.Reviews.Remove(review);

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ExistsAsync(
            string userId, int movieId)
        {
            return await _context.Reviews
                .AnyAsync(r =>
                    r.UserId == userId &&
                    r.MovieId == movieId);
        }

        private static bool IsValidReview(
            int rating, string content)
        {
            if (rating < 1 || rating > 10)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(content))
            {
                return false;
            }

            int length = content.Trim().Length;

            return length >= 10 && length <= 1000;
        }
    }
}