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
    }
}