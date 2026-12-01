using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using SairBharari.BL;
using SairBharari.Models;
using SairBharari.Utility;

namespace SairBharari.Controllers
{
    public class AdminTreksController : Controller
    {
        private readonly AdminBL _adminBL;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AdminTreksController(AdminBL adminBL, IWebHostEnvironment webHostEnvironment)
        {
            _adminBL = adminBL;
            _webHostEnvironment = webHostEnvironment;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("IsAdmin") == "true";
        }

        private IActionResult RedirectToLogin()
        {
            TempData["LoginError"] = "Please login as admin.";
            return RedirectToAction("trek", "Dashboard");
        }

        public async Task<IActionResult> Index()
        {
            if (!IsAdmin())
                return RedirectToLogin();

            var treks = await _adminBL.GetAllTreksAsync();
            return View(treks);
        }

        public IActionResult Create()
        {
            if (!IsAdmin())
                return RedirectToLogin();

            var newTrek = new TrekModel
            {
                FromDate = DateTime.Today,
                ToDate = DateTime.Today
            };
            
            return View(newTrek);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TrekModel model, IFormFile? imageFile, IFormFile? detailImageFile)
        {
            if (!IsAdmin())
                return RedirectToLogin();

            // Handle main trek image upload
            if (imageFile != null && imageFile.Length > 0)
            {
                try
                {
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "MainTrek");
                    Directory.CreateDirectory(uploadsFolder);
                    
                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileNameWithoutExtension(imageFile.FileName) + ".jpg";
                    
                    await ImageProcessor.ResizeAndSaveImageAsync(imageFile, uploadsFolder, uniqueFileName, ImageProcessor.MainTrekSize);
                    
                    model.ImagePath = "/images/MainTrek/" + uniqueFileName;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Main image upload failed: " + ex.Message);
                    return View(model);
                }
            }

            // Handle trek detail image upload
            if (detailImageFile != null && detailImageFile.Length > 0)
            {
                try
                {
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "TrekDetails");
                    Directory.CreateDirectory(uploadsFolder);
                    
                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileNameWithoutExtension(detailImageFile.FileName) + ".jpg";
                    
                    await ImageProcessor.ResizeAndSaveImageAsync(detailImageFile, uploadsFolder, uniqueFileName, ImageProcessor.TrekDetailSize);
                    
                    model.TrekDetailImagePath = "/images/TrekDetails/" + uniqueFileName;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Detail image upload failed: " + ex.Message);
                    return View(model);
                }
            }

            if (!ModelState.IsValid)
            {
                // Add validation errors to TempData for debugging
                var errors = ModelState.Where(x => x.Value != null && x.Value.Errors.Count > 0)
                    .Select(x => x.Key + ": " + string.Join(", ", x.Value!.Errors.Select(e => e.ErrorMessage)))
                    .ToList();
                
                TempData["ValidationErrors"] = string.Join("; ", errors);
                return View(model);
            }

            var success = await _adminBL.CreateTrekAsync(model);
            if (success)
            {
                TempData["SuccessMessage"] = "Trek created successfully.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Failed to create trek.");
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdmin())
                return RedirectToLogin();

            var trek = await _adminBL.GetTrekByIdAsync(id);
            if (trek == null)
            {
                return NotFound();
            }

            return View(trek);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TrekModel model, IFormFile? imageFile, IFormFile? detailImageFile)
        {
            if (!IsAdmin())
                return RedirectToLogin();

            // Get the original trek to preserve image paths if no new files are uploaded
            var originalTrek = await _adminBL.GetTrekByIdAsync(model.TrekId);
            if (originalTrek == null)
                return NotFound();

            // Handle main trek image upload
            if (imageFile != null && imageFile.Length > 0)
            {
                try
                {
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "MainTrek");
                    Directory.CreateDirectory(uploadsFolder);
                    
                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileNameWithoutExtension(imageFile.FileName) + ".jpg";
                    
                    await ImageProcessor.ResizeAndSaveImageAsync(imageFile, uploadsFolder, uniqueFileName, ImageProcessor.MainTrekSize);
                    
                    model.ImagePath = "/images/MainTrek/" + uniqueFileName;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Main image upload failed: " + ex.Message);
                    return View(model);
                }
            }
            else
            {
                // Preserve original image path if no new file is uploaded
                // If model.ImagePath is empty, use the original
                if (string.IsNullOrEmpty(model.ImagePath))
                {
                    model.ImagePath = originalTrek.ImagePath;
                }
            }

            // Handle trek detail image upload
            if (detailImageFile != null && detailImageFile.Length > 0)
            {
                try
                {
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "TrekDetails");
                    Directory.CreateDirectory(uploadsFolder);
                    
                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileNameWithoutExtension(detailImageFile.FileName) + ".jpg";
                    
                    await ImageProcessor.ResizeAndSaveImageAsync(detailImageFile, uploadsFolder, uniqueFileName, ImageProcessor.TrekDetailSize);
                    
                    model.TrekDetailImagePath = "/images/TrekDetails/" + uniqueFileName;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Detail image upload failed: " + ex.Message);
                    return View(model);
                }
            }
            else
            {
                // Preserve original detail image path if no new file is uploaded
                // If model.TrekDetailImagePath is empty, use the original
                if (string.IsNullOrEmpty(model.TrekDetailImagePath))
                {
                    model.TrekDetailImagePath = originalTrek.TrekDetailImagePath;
                }
            }

            if (!ModelState.IsValid)
            {
                // Add validation errors to TempData for debugging
                var errors = ModelState.Where(x => x.Value != null && x.Value.Errors.Count > 0)
                    .Select(x => x.Key + ": " + string.Join(", ", x.Value!.Errors.Select(e => e.ErrorMessage)))
                    .ToList();
                
                TempData["ValidationErrors"] = string.Join("; ", errors);
                return View(model);
            }

            var success = await _adminBL.UpdateTrekAsync(model);
            if (success)
            {
                TempData["SuccessMessage"] = "Trek updated successfully.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Failed to update trek.");
            return View(model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin())
                return RedirectToLogin();

            var trek = await _adminBL.GetTrekByIdAsync(id);
            if (trek == null)
            {
                return NotFound();
            }

            return View(trek);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdmin())
                return RedirectToLogin();

            var trek = await _adminBL.GetTrekByIdAsync(id);
            var mainImage = trek?.ImagePath;
            var detailImage = trek?.TrekDetailImagePath;

            var success = await _adminBL.DeleteTrekAsync(id);
            if (success)
            {
                ImageProcessor.DeletePhysicalImage(_webHostEnvironment, mainImage);
                ImageProcessor.DeletePhysicalImage(_webHostEnvironment, detailImage);
                TempData["SuccessMessage"] = "Trek deleted successfully.";
            }
            else
            {
                TempData["LoginError"] = "Failed to delete trek.";
            }

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Users(int trekId)
        {
            if (!IsAdmin())
                return RedirectToLogin();

            var users = await _adminBL.GetUsersByTrekAsync(trekId);
            ViewBag.TrekId = trekId;
            return View(users);
        }
    }
}
