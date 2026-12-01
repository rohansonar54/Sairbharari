using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using SairBharari.BL;
using SairBharari.Models;
using SairBharari.Utility;

namespace SairBharari.Controllers
{
    public class AdminGalleryPageController : Controller
    {
        private readonly AdminBL _adminBL;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public AdminGalleryPageController(AdminBL adminBL, IWebHostEnvironment webHostEnvironment)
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

            var items = await _adminBL.GetGalleryPageAsync();
            return View(items);
        }

        public IActionResult Create()
        {
            if (!IsAdmin()) return RedirectToLogin();

            return View(new GalleryItem());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(GalleryItem model, IFormFile imageFile)
        {
            if (!IsAdmin()) return RedirectToLogin();
        
            // Handle file upload
            if (imageFile != null && imageFile.Length > 0)
            {
                try
                {
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "GalleryPage");
                    Directory.CreateDirectory(uploadsFolder);
                                
                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileNameWithoutExtension(imageFile.FileName) + ".jpg";
                                
                    await ImageProcessor.ResizeAndSaveImageAsync(imageFile, uploadsFolder, uniqueFileName, ImageProcessor.GalleryPageSize);
                                
                    model.ImageUrl = "/images/GalleryPage/" + uniqueFileName;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "File upload failed: " + ex.Message);
                    return View(model);
                }
            }
            
            // Set CreatedOn if not already set
            if (model.CreatedOn == default(DateTime))
            {
                model.CreatedOn = DateTime.Now;
            }
            
            if (!ModelState.IsValid)
                return View(model);
            
            try
            {
                var success = await _adminBL.CreateGalleryPageAsync(model);
                if (success)
                {
                    TempData["SuccessMessage"] = "Gallery page item created.";
                    return RedirectToAction(nameof(Index));
                }
            
                ModelState.AddModelError("", "Failed to create gallery page item. Please check your inputs and try again.");
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while creating the gallery page item: " + ex.Message);
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(int? id, int? seqNo)
        {
            if (!IsAdmin()) return RedirectToLogin();

            int targetSeq = id ?? seqNo ?? 0;
            if (targetSeq <= 0) return NotFound();
        
            var items = await _adminBL.GetGalleryPageAsync();
            var item = items.FirstOrDefault(g => g.SeqNo == targetSeq);
            if (item == null) return NotFound();
        
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(GalleryItem model, IFormFile? imageFile)
        {
            if (!IsAdmin()) return RedirectToLogin();

            // Get the original gallery item to preserve existing data if needed
            var originalItem = await _adminBL.GetGalleryPageAsync();
            var originalItemData = originalItem.FirstOrDefault(x => x.SeqNo == model.SeqNo);
            
            // Handle file upload only if a new image is provided
            if (imageFile != null && imageFile.Length > 0)
            {
                try
                {
                    var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "images", "GalleryPage");
                    Directory.CreateDirectory(uploadsFolder);
                    
                    var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileNameWithoutExtension(imageFile.FileName) + ".jpg";
                    
                    await ImageProcessor.ResizeAndSaveImageAsync(imageFile, uploadsFolder, uniqueFileName, ImageProcessor.GalleryPageSize);
                    
                    // Delete old physical image if replaced
                    if (!string.IsNullOrEmpty(originalItemData?.ImageUrl))
                    {
                        ImageProcessor.DeletePhysicalImage(_webHostEnvironment, originalItemData.ImageUrl);
                    }

                    model.ImageUrl = "/images/GalleryPage/" + uniqueFileName;
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "File upload failed: " + ex.Message);
                    return View(model);
                }
            }
            else
            {
                // If no new image is uploaded, preserve the original ImageUrl
                if (originalItemData != null)
                {
                    model.ImageUrl = originalItemData.ImageUrl;
                }
            }

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var success = await _adminBL.UpdateGalleryPageAsync(model);
                if (success)
                {
                    TempData["SuccessMessage"] = "Gallery page item updated.";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddModelError("", "Failed to update gallery page item. Please check your inputs and try again.");
                return View(model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while updating the gallery page item: " + ex.Message);
                return View(model);
            }
        }

        public async Task<IActionResult> Delete(int? id, int? seqNo)
        {
            if (!IsAdmin()) return RedirectToLogin();

            int targetSeq = id ?? seqNo ?? 0;
            if (targetSeq <= 0) return NotFound();

            var items = await _adminBL.GetGalleryPageAsync();
            var item = items.FirstOrDefault(g => g.SeqNo == targetSeq);
            if (item == null) return NotFound();

            return View(item);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int? id, int? seqNo)
        {
            if (!IsAdmin()) return RedirectToLogin();

            int targetSeq = id ?? seqNo ?? 0;
            if (targetSeq <= 0) return NotFound();

            var items = await _adminBL.GetGalleryPageAsync();
            var item = items.FirstOrDefault(g => g.SeqNo == targetSeq);
            var imageUrl = item?.ImageUrl;

            try
            {
                var success = await _adminBL.DeleteGalleryPageAsync(targetSeq);
                if (success)
                {
                    ImageProcessor.DeletePhysicalImage(_webHostEnvironment, imageUrl);
                    TempData["SuccessMessage"] = "Gallery page item deleted.";
                }
                else
                    TempData["LoginError"] = "Failed to delete gallery page item. Please try again.";
            }
            catch (Exception ex)
            {
                TempData["LoginError"] = "An error occurred while deleting the gallery page item: " + ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
