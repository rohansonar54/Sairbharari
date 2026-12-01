using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using SairBharari.BL;
using SairBharari.Models.Entities;

namespace SairBharari.Controllers
{
    public class AdminBannerController : Controller
    {
        private readonly AdminBL _adminBL;

        public AdminBannerController(AdminBL adminBL)
        {
            _adminBL = adminBL;
        }

        private bool IsAdmin() => HttpContext.Session.GetString("IsAdmin") == "true";

        private IActionResult RedirectToLogin()
        {
            TempData["LoginError"] = "Please login as admin.";
            return RedirectToAction("trek", "Dashboard");
        }

        public async Task<IActionResult> Index()
        {
            if (!IsAdmin()) return RedirectToLogin();

            var slides = await _adminBL.GetAllBannerSlidesAsync();
            return View(slides);
        }

        public async Task<IActionResult> Create()
        {
            if (!IsAdmin()) return RedirectToLogin();

            var existing = await _adminBL.GetAllBannerSlidesAsync();
            int nextOrder = existing.Any() ? existing.Max(s => s.DisplayOrder) + 1 : 1;

            return View(new BannerSlide
            {
                DisplayOrder = nextOrder,
                IsActive = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BannerSlide model)
        {
            if (!IsAdmin()) return RedirectToLogin();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool success = await _adminBL.CreateBannerSlideAsync(model);
            if (success)
            {
                TempData["SuccessMessage"] = $"Banner slide '{model.PrimaryHeading} {model.HighlightedHeading}' added successfully!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Failed to save banner slide. Please try again.");
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdmin()) return RedirectToLogin();

            var slide = await _adminBL.GetBannerSlideByIdAsync(id);
            if (slide == null)
            {
                return NotFound();
            }

            return View(slide);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BannerSlide model)
        {
            if (!IsAdmin()) return RedirectToLogin();

            if (id != model.SlideId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool success = await _adminBL.UpdateBannerSlideAsync(model);
            if (success)
            {
                TempData["SuccessMessage"] = $"Banner slide '{model.PrimaryHeading} {model.HighlightedHeading}' updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Failed to update banner slide. Please try again.");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin()) return RedirectToLogin();

            var slide = await _adminBL.GetBannerSlideByIdAsync(id);
            string title = slide != null ? $"{slide.PrimaryHeading} {slide.HighlightedHeading}".Trim() : "Slide";

            bool success = await _adminBL.DeleteBannerSlideAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = $"Banner slide '{title}' was deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Could not delete banner slide.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            if (!IsAdmin()) return RedirectToLogin();

            bool success = await _adminBL.ToggleBannerSlideStatusAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = "Banner slide status updated.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
