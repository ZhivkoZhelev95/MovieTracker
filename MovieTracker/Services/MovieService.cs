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

        public async Task<(List<Movie> Movies, int TotalMovies)> GetFilteredAsync(
            string? searchTerm,
            int? genreId,
            int? directorId,
            string? sortOrder,
            int page,
            int pageSize)
        {
            var query = _context.Movies
                .AsNoTracking()
                .Include(m => m.Genre)
                .Include(m => m.Director)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim();

                query = query.Where(m =>
                    m.Title.Contains(searchTerm));
            }

            if (genreId.HasValue)
            {
                query = query.Where(m =>
                    m.GenreId == genreId.Value);
            }

            if (directorId.HasValue)
            {
                query = query.Where(m =>
                    m.DirectorId == directorId.Value);
            }

            int totalMovies = await query.CountAsync();

            pageSize = Math.Clamp(pageSize, 1, 100);

            int totalPages = Math.Max(1,
                (int)Math.Ceiling((double)totalMovies / pageSize));

            page = Math.Clamp(page, 1, totalPages);

            var sortedQuery = sortOrder switch
            {
                "title_desc" => query.OrderByDescending(m => m.Title),

                "year_asc" => query.OrderBy(m => m.ReleaseYear),

                "year_desc" => query.OrderByDescending(m => m.ReleaseYear),

                "rating_asc" => query.OrderBy(m => m.Rating),

                "rating_desc" => query.OrderByDescending(m => m.Rating),

                _ => query.OrderBy(m => m.Title)
            };

            var movies = await sortedQuery
                .ThenBy(m => m.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (movies, totalMovies);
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