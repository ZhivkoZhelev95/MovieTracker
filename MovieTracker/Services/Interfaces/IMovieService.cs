using MovieTracker.Models;

namespace MovieTracker.Services.Interfaces
{
    public interface IMovieService
    {
        Task<List<Movie>> GetAllAsync();

        Task<(List<Movie> Movies, int TotalMovies)> GetFilteredAsync(
            string? searchTerm,
            int? genreId,
            int? directorId,
            string? sortOrder,
            int page,
            int pageSize);

        Task<Movie?> GetByIdAsync(int id);

        Task CreateAsync(Movie movie);

        Task<bool> UpdateAsync(int id, Movie movie);

        Task<bool> DeleteAsync(int id);

        Task<List<Genre>> GetGenresAsync();

        Task<List<Director>> GetDirectorsAsync();
    }
}