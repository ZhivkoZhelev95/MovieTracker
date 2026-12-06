using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MovieTracker.Services.Interfaces;
using System.Security.Claims;

namespace MovieTracker.Controllers
{
    [Authorize]
    public class ReviewController : Controller
    {
        private readonly IReviewService reviewService;

        public ReviewController(IReviewService reviewService)
        {
            this.reviewService = reviewService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(
            int movieId, int rating, string content)
        {
            string userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier)!;

            bool success = await reviewService.AddAsync(
                userId, movieId, rating, content);

            if (!success)
            {
                TempData["ErrorMessage"] =
                    "Unable to add review. Check your rating, review length or existing reviews.";
            }
            else
            {
                TempData["SuccessMessage"] =
                    "Your review was added successfully.";
            }

            return RedirectToAction(
                "Details", "Movies", new { id = movieId });
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            string userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier)!;

            var review = await reviewService.GetByIdAsync(id);

            if (review == null)
            {
                return NotFound();
            }

            if (review.UserId != userId)
            {
                return Forbid();
            }

            return View(review);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, int rating, string content)
        {
            string userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier)!;

            var review = await reviewService.GetByIdAsync(id);

            if (review == null)
            {
                return NotFound();
            }

            if (review.UserId != userId)
            {
                return Forbid();
            }

            bool success = await reviewService.UpdateAsync(
                id, userId, rating, content);

            if (!success)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Rating must be between 1 and 10 and review must contain between 10 and 1000 characters.");

                review.Rating = rating;
                review.Content = content ?? string.Empty;

                return View(review);
            }

            TempData["SuccessMessage"] =
                "Your review was updated successfully.";

            return RedirectToAction(
                "Details", "Movies", new { id = review.MovieId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            string userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier)!;

            var review = await reviewService.GetByIdAsync(id);

            if (review == null)
            {
                return NotFound();
            }

            if (review.UserId != userId)
            {
                return Forbid();
            }

            bool success = await reviewService.DeleteAsync(
                id, userId);

            if (!success)
            {
                TempData["ErrorMessage"] =
                    "Unable to delete your review.";
            }
            else
            {
                TempData["SuccessMessage"] =
                    "Your review was deleted successfully.";
            }

            return RedirectToAction(
                "Details", "Movies", new { id = review.MovieId });
        }
    }
}
