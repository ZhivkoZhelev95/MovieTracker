using Microsoft.AspNetCore.Identity;

namespace MovieTracker.Models
{
    public class ApplicationUser : IdentityUser
    {
        public ICollection<Watchlist> Watchlists { get; set; }
            = new List<Watchlist>();
    }
}