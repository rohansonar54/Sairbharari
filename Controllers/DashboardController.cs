using Microsoft.AspNetCore.Mvc;
using SairBharari.BL;
using SairBharari.Models;
using SairBharari.Services;

namespace SairBharari.Controllers
{
    public class DashboardController : Controller
    {
        private readonly TrekBL _trekBL;
        private readonly IConfiguration _configuration;
        private readonly ISiteSettingsService _settingsService;

        public DashboardController(TrekBL trekBL, IConfiguration configuration, ISiteSettingsService settingsService)
        {
            _trekBL = trekBL;
            _configuration = configuration;
            _settingsService = settingsService;
        }

        public async Task<IActionResult> Index()
        {
            var results = await _trekBL.GetTrekListAsync();
            return View(results);
        }

        public async Task<IActionResult> Trek()
        {
            var trekList = await _trekBL.GetTrekListAsync();
            var galleryList = await _trekBL.GetGalleryListAsync();
            var pastTrekList = await _trekBL.GetPastTrekListAsync();
            var bannerSlides = await _trekBL.GetActiveBannerSlidesAsync();

            var model = new HomePageViewModel
            {
                Treks = trekList,
                GalleryImages = galleryList,
                PastTreks = pastTrekList,
                BannerSlides = bannerSlides
            };

            return View(model);
        }

        public async Task<IActionResult> TrekDetails(int id, string? source)
        {
            if (source == "PageA")
            {
                TempData["Success"] = "";
                TempData["SuccessMessage"] = "";
            }

            TrekModel? trek = await _trekBL.GetTrekByIdAsync(id);

            if (trek == null)
            {
                return NotFound();
            }

            return View(trek);
        }

        public async Task<IActionResult> About()
        {
            var leaders = await _trekBL.GetActiveTrailLeadersAsync();
            return View(leaders);
        }

        public async Task<IActionResult> Gallery()
        {
            var galleryItems = await _trekBL.GetGalleryByIdAsync();

            if (galleryItems == null || !galleryItems.Any())
            {
                return NotFound();
            }

            return View(galleryItems);
        }

        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> JoinTrek(JoinTrekModel model)
        {
            if (ModelState.IsValid)
            {
                bool success = await _trekBL.SaveTrekJoinerAsync(model);

                if (success)
                {
                    TempData["Success"] = "Successfully joined the trek!";
                    TempData["SuccessMessage"] = "Thanks for joining the trek!";
                }
                else
                {
                    TempData["Error"] = "Something went wrong while saving your details.";
                }

                return RedirectToAction("TrekDetails", new { id = model.TrekId });
            }

            return RedirectToAction("TrekDetails", "Dashboard", new { id = model.TrekId });
        }

        [HttpPost]
        public async Task<IActionResult> Contact(ContactUsModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            bool isSaved = await _trekBL.SaveContactUsAsync(model);

            if (isSaved)
            {
                string message =
                    $"New Contact Us Submission:\n" +
                    $"Name: {model.Name}\n" +
                    $"Email: {model.EmailAddress}\n" +
                    $"Phone: {model.PhoneNumber}\n" +
                    $"Website: {model.Website}\n" +
                    $"Query: {model.Query}";

                string waUrl = _settingsService.GetWhatsAppUrl(message);

                TempData["WaUrl"] = waUrl;
                TempData["SuccessMessage"] = "Your message has been sent successfully!";

                return View(model);
            }
            else
            {
                ModelState.AddModelError("", "An error occurred while saving your message. Please try again.");
                return View(model);
            }
        }
    }
}
