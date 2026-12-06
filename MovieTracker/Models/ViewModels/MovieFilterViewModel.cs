namespace MovieTracker.Models.ViewModels
{
    public class MovieFilterViewModel
    {
        public string? SearchTerm { get; set; }

        public int? GenreId { get; set; }

        public int? DirectorId { get; set; }

        public string? SortOrder { get; set; }

        public List<Movie> Movies { get; set; } = new();

        public List<Genre> Genres { get; set; } = new();

        public List<Director> Directors { get; set; } = new();

        public int CurrentPage { get; set; } = 1;

        public int PageSize { get; set; } = 10;

        public int TotalMovies { get; set; }

        public int TotalPages =>
            (int)Math.Ceiling((double)TotalMovies / PageSize);

        public bool HasPreviousPage => CurrentPage > 1;

        public bool HasNextPage => CurrentPage < TotalPages;
    }
}