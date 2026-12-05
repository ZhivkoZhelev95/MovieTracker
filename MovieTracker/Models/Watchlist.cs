
using System.ComponentModel.DataAnnotations;

namespace MovieTracker.Models
{
    public class Watchlist
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = null!;

        public ApplicationUser User { get; set; } = null!;

        public int MovieId { get; set; }

        public Movie Movie { get; set; } = null!;

        public bool IsWatched { get; set; }

        public DateTime AddedOn { get; set; } = DateTime.UtcNow;
    }
}