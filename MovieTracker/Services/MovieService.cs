using Microsoft.EntityFrameworkCore;
using MovieTracker.Data;
using MovieTracker.Models;
using MovieTracker.Services.Interfaces;

namespace MovieTracker.Services
{
    public class MovieService : IMovieService
    {
        private readonly ApplicationDbContext _context;

        public MovieService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Movie>> GetAllAsync()
        {
            return await _context.Movies
                .AsNoTracking()
                .Include(m => m.Genre)
                .Include(m => m.Director)
                .ToListAsync();
        }

        public async Task<Movie?> GetByIdAsync(int id)
        {
            return await _context.Movies
                .AsNoTracking()
                .Include(m => m.Genre)
                .Include(m => m.Director)
                .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task CreateAsync(Movie movie)
        {
            var newMovie = new Movie
            {
                Title = movie.Title,
                Description = movie.Description,
                ReleaseYear = movie.ReleaseYear,
                Rating = movie.Rating,
                ImageUrl = movie.ImageUrl,
                IsWatched = movie.IsWatched,
                GenreId = movie.GenreId,
                DirectorId = movie.DirectorId
            };

            _context.Movies.Add(newMovie);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> UpdateAsync(int id, Movie movie)
        {
            var existingMovie = await _context.Movies.FindAsync(id);

            if (existingMovie == null)
            {
                return false;
            }

            existingMovie.Title = movie.Title;
            existingMovie.Description = movie.Description;
            existingMovie.ReleaseYear = movie.ReleaseYear;
            existingMovie.Rating = movie.Rating;
            existingMovie.ImageUrl = movie.ImageUrl;
            existingMovie.IsWatched = movie.IsWatched;
            existingMovie.GenreId = movie.GenreId;
            existingMovie.DirectorId = movie.DirectorId;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var movie = await _context.Movies.FindAsync(id);

            if (movie == null)
            {
                return false;
            }

            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<Genre>> GetGenresAsync()
        {
            return await _context.Genres
                .AsNoTracking()
                .OrderBy(g => g.Name)
                .ToListAsync();
        }

        public async Task<List<Director>> GetDirectorsAsync()
        {
            return await _context.Directors
                .AsNoTracking()
                .OrderBy(d => d.Name)
                .ToListAsync();
        }
    }
}