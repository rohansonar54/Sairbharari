using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using SairBharari.BL;
using SairBharari.Models;

namespace SairBharari.Controllers
{
    public class AdminContactsController : Controller
    {
        private readonly AdminBL _adminBL;

        public AdminContactsController(AdminBL adminBL)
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

            var contacts = await _adminBL.GetContactsAsync();
            return View(contacts);
        }

        public async Task<IActionResult> Details(int id)
        {
            if (!IsAdmin()) return RedirectToLogin();

            var contact = await _adminBL.GetContactByIdAsync(id);
            if (contact == null) return NotFound();

            return View(contact);
        }
    }
}
