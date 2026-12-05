
using Microsoft.AspNetCore.Identity;

namespace MovieTracker.Models
{
    public class ApplicationUser : IdentityUser
    {
        public ICollection<Watchlist> Watchlists { get; set; }
            = new List<Watchlist>();

        public ICollection<Review> Reviews { get; set; }
            = new List<Review>();
    }
}