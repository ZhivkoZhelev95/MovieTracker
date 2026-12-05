using System.ComponentModel.DataAnnotations;

namespace MovieTracker.Models
{
    public class Review
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = null!;

        public ApplicationUser User { get; set; } = null!;

        public int MovieId { get; set; }

        public Movie Movie { get; set; } = null!;

        [Required]
        [Range(1, 10,
            ErrorMessage = "Rating must be between 1 and 10.")]
        public int Rating { get; set; }

        [Required]
        [StringLength(1000, MinimumLength = 10,
            ErrorMessage = "Review must be between 10 and 1000 characters.")]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    }
}