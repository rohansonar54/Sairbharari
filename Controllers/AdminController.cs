using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using SairBharari.BL;
using SairBharari.Models;
using SairBharari.Services;

namespace SairBharari.Controllers
{
    public class AdminController : Controller
    {
        private readonly AdminBL _adminBL;
        private readonly ISiteSettingsService _settingsService;
        private readonly string _adminUsername;
        private readonly string _adminPassword;

        public AdminController(AdminBL adminBL, ISiteSettingsService settingsService, IConfiguration config)
        {
            _adminBL = adminBL;
            _settingsService = settingsService;
            _adminUsername = config["AppSettings:AdminUsername"] ?? "admin";
            _adminPassword = config["AppSettings:AdminPassword"] ?? string.Empty;
        }

        [HttpPost]
        public IActionResult Index(string Username, string Password)
        {
            if (Username == _adminUsername && Password.Trim() == _adminPassword)
            {
                HttpContext.Session.SetString("IsAdmin", "true");
                return RedirectToAction("Index");
            }

            TempData["LoginError"] = "Invalid credentials";
            return RedirectToAction("trek", "Dashboard");
        }

        public async Task<IActionResult> Index()
        {
            var isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin != "true")
            {
                TempData["LoginError"] = "Please login as admin.";
                return RedirectToAction("trek", "Dashboard");
            }

            var summary = await _adminBL.GetDashboardSummaryAsync();
            return View(summary);
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Remove("IsAdmin");
            return RedirectToAction("trek", "Dashboard");
        }

        [HttpGet]
        public IActionResult Settings()
        {
            var isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin != "true")
            {
                TempData["LoginError"] = "Please login as admin.";
                return RedirectToAction("trek", "Dashboard");
            }

            var settings = _settingsService.GetSettings();
            return View(settings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Settings(SiteSettingsModel model)
        {
            var isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin != "true")
            {
                TempData["LoginError"] = "Please login as admin.";
                return RedirectToAction("trek", "Dashboard");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            await _settingsService.SaveSettingsAsync(model);
            TempData["SuccessMessage"] = "Site contact and WhatsApp settings updated successfully!";
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> CheckNewEnrollments()
        {
            var isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin != "true")
            {
                return Json(new { count = 0, enrollments = new List<object>() });
            }

            int lastViewedUserId = await _adminBL.GetLastViewedUserIdAsync(_adminUsername);
            var newEnrollments = await _adminBL.GetUnviewedEnrollmentsAsync(lastViewedUserId);

            return Json(new
            {
                count = newEnrollments.Count,
                enrollments = newEnrollments.Select(e => new
                {
                    userId = e.UserId,
                    fullName = e.FullName,
                    email = e.Email,
                    phone = e.Phone,
                    trekId = e.TrekId,
                    createdOn = e.CreatedOn.ToString("dd-MMM-yyyy HH:mm")
                })
            });
        }

        [HttpPost]
        public async Task<IActionResult> MarkEnrollmentsViewed([FromBody] MarkViewedRequest request)
        {
            var isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin != "true")
            {
                return Json(new { success = false });
            }

            if (request.HighestUserId > 0)
            {
                await _adminBL.UpdateLastViewedUserIdAsync(_adminUsername, request.HighestUserId);
            }

            return Json(new { success = true });
        }
    }

    public class MarkViewedRequest
    {
        public int HighestUserId { get; set; }
    }
}
