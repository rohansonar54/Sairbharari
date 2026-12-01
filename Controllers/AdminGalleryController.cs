using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using SairBharari.BL;
using SairBharari.Models;
using SairBharari.Utility;

namespace SairBharari.Controllers
{
    public class AdminGalleryController : Controller
    {
        private readonly AdminBL _adminBL;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AdminGalleryController(AdminBL adminBL, IWebHostEnvironment webHostEnvironment)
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

            var items = await _adminBL.GetGalleryAsync();
            return View(items);
        }

        public IActionResult Create()
        {
            if (!IsAdmin()) return RedirectToLogin();

            return View(new GalleryModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GalleryModel model, IFormFile imageFile)
        {
            if (!IsAdmin()) return RedirectToLogin();

            // Handle file upload
            if (imageFile != null && imageFile.Length > 0)
            {
                try
                {
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "Gallery");
                    Directory.CreateDirectory(uploadsFolder); // Create if doesn't exist
                    
                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileNameWithoutExtension(imageFile.FileName) + ".jpg";
                    
                    await ImageProcessor.ResizeAndSaveImageAsync(imageFile, uploadsFolder, uniqueFileName, ImageProcessor.GallerySize);
                    
                    model.ImagePath = "/images/Gallery/" + uniqueFileName;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "File upload failed: " + ex.Message);
                    return View(model);
                }
            }

            if (!ModelState.IsValid)
                return View(model);

            var success = await _adminBL.CreateGalleryAsync(model);
            if (success)
            {
                TempData["SuccessMessage"] = "Gallery item created.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Failed to create gallery item.");
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (!IsAdmin()) return RedirectToLogin();

            var items = await _adminBL.GetGalleryAsync();
            var item = items.FirstOrDefault(g => g.Id == id);
            if (item == null) return NotFound();

            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(GalleryModel model, IFormFile imageFile)
        {
            if (!IsAdmin()) return RedirectToLogin();

            var items = await _adminBL.GetGalleryAsync();
            var originalItemData = items.FirstOrDefault(x => x.Id == model.Id);

            // Handle file upload
            if (imageFile != null && imageFile.Length > 0)
            {
                try
                {
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "Gallery");
                    Directory.CreateDirectory(uploadsFolder);
                    
                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileNameWithoutExtension(imageFile.FileName) + ".jpg";
                    
                    await ImageProcessor.ResizeAndSaveImageAsync(imageFile, uploadsFolder, uniqueFileName, ImageProcessor.GallerySize);
                    
                    // Delete old physical image if replaced
                    if (!string.IsNullOrEmpty(originalItemData?.ImagePath))
                    {
                        ImageProcessor.DeletePhysicalImage(_webHostEnvironment, originalItemData.ImagePath);
                    }

                    model.ImagePath = "/images/Gallery/" + uniqueFileName;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "File upload failed: " + ex.Message);
                    return View(model);
                }
            }

            if (!ModelState.IsValid)
                return View(model);

            var success = await _adminBL.UpdateGalleryAsync(model);
            if (success)
            {
                TempData["SuccessMessage"] = "Gallery item updated.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Failed to update gallery item.");
            return View(model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            if (!IsAdmin()) return RedirectToLogin();

            var items = await _adminBL.GetGalleryAsync();
            var item = items.FirstOrDefault(g => g.Id == id);
            if (item == null) return NotFound();

            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (!IsAdmin()) return RedirectToLogin();

            var items = await _adminBL.GetGalleryAsync();
            var item = items.FirstOrDefault(g => g.Id == id);
            var imagePath = item?.ImagePath;

            var success = await _adminBL.DeleteGalleryAsync(id);
            if (success)
            {
                ImageProcessor.DeletePhysicalImage(_webHostEnvironment, imagePath);
                TempData["SuccessMessage"] = "Gallery item deleted.";
            }
            else
                TempData["LoginError"] = "Failed to delete gallery item.";

            return RedirectToAction(nameof(Index));
        }
    }
}
