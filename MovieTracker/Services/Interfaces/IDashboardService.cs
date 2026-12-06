using MovieTracker.Models.ViewModels;

namespace MovieTracker.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardViewModel> GetStatisticsAsync();
    }
}
