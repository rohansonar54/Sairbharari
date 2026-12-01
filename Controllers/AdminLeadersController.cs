using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using SairBharari.BL;
using SairBharari.Models.Entities;
using SairBharari.Utility;

namespace SairBharari.Controllers
{
    public class AdminLeadersController : Controller
    {
        private readonly AdminBL _adminBL;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AdminLeadersController(AdminBL adminBL, IWebHostEnvironment webHostEnvironment)
        {
            _adminBL = adminBL;
            _webHostEnvironment = webHostEnvironment;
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

            var leaders = await _adminBL.GetAllTrailLeadersAsync();
            return View(leaders);
        }

        public IActionResult Create()
        {
            if (!IsAdmin()) return RedirectToLogin();

            return View(new TrailLeader
            {
                DisplayOrder = 1,
                IsActive = true
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TrailLeader model, IFormFile? imageFile)
        {
            if (!IsAdmin()) return RedirectToLogin();

            if (imageFile != null && imageFile.Length > 0)
            {
                try
                {
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "Leaders");
                    Directory.CreateDirectory(uploadsFolder);

                    var uniqueFileName = Guid.NewGuid().ToString("N")[..8] + "_" + Path.GetFileNameWithoutExtension(imageFile.FileName).Replace(" ", "_") + ".jpg";

                    await ImageProcessor.ResizeAndSaveImageAsync(imageFile, uploadsFolder, uniqueFileName, ImageProcessor.LeaderSize);
                    model.ImagePath = "/images/Leaders/" + uniqueFileName;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Photo upload failed: " + ex.Message);
                    return View(model);
                }
            }
            else if (string.IsNullOrWhiteSpace(model.ImagePath))
            {
                model.ImagePath = "/images/trail.jpg";
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool success = await _adminBL.CreateTrailLeaderAsync(model);
            if (success)
            {
                TempData["SuccessMessage"] = $"Leader '{model.FullName}' added successfully!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Failed to save the trail leader. Please try again.");
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdmin()) return RedirectToLogin();

            var leader = await _adminBL.GetTrailLeaderByIdAsync(id);
            if (leader == null)
            {
                return NotFound();
            }

            return View(leader);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TrailLeader model, IFormFile? imageFile)
        {
            if (!IsAdmin()) return RedirectToLogin();

            if (id != model.LeaderId)
            {
                return BadRequest();
            }

            if (imageFile != null && imageFile.Length > 0)
            {
                try
                {
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "Leaders");
                    Directory.CreateDirectory(uploadsFolder);

                    var uniqueFileName = Guid.NewGuid().ToString("N")[..8] + "_" + Path.GetFileNameWithoutExtension(imageFile.FileName).Replace(" ", "_") + ".jpg";

                    await ImageProcessor.ResizeAndSaveImageAsync(imageFile, uploadsFolder, uniqueFileName, ImageProcessor.LeaderSize);
                    model.ImagePath = "/images/Leaders/" + uniqueFileName;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Photo upload failed: " + ex.Message);
                    return View(model);
                }
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool success = await _adminBL.UpdateTrailLeaderAsync(model);
            if (success)
            {
                TempData["SuccessMessage"] = $"Leader '{model.FullName}' updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Failed to update the trail leader. Please try again.");
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin()) return RedirectToLogin();

            var leader = await _adminBL.GetTrailLeaderByIdAsync(id);
            string name = leader?.FullName ?? "Leader";
            string? imagePath = leader?.ImagePath;

            bool success = await _adminBL.DeleteTrailLeaderAsync(id);
            if (success)
            {
                ImageProcessor.DeletePhysicalImage(_webHostEnvironment, imagePath);
                TempData["SuccessMessage"] = $"Trail leader '{name}' was deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Could not delete trail leader.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            if (!IsAdmin()) return RedirectToLogin();

            bool success = await _adminBL.ToggleTrailLeaderStatusAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = "Leader status toggled successfully.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
