using LearningActivity.Models;
using Microsoft.AspNetCore.Mvc;

namespace LearningActivity.Controllers
{
    public class AccountController : Controller
    {
        // Demo credentials
        private const string ValidUsername = "student";
        private const string ValidPassword = "password123";

        [HttpGet]
        public IActionResult Login()
        {
            // when logged in, go straight to the Student Profile
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("LoggedInUser")))
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            if (model.Username == ValidUsername && model.Password == ValidPassword)
            {
                HttpContext.Session.SetString("LoggedInUser", model.Username);
                TempData["SuccessMessage"] = $"Welcome, {model.Username}! You have logged in successfully.";
                return RedirectToAction("Index", "Home");
            }

            ViewBag.ErrorMessage = "Invalid username or password. Please try again.";
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["LogoutMessage"] = "You have been logged out successfully.";
            return RedirectToAction(nameof(Login));
        }
    }
}