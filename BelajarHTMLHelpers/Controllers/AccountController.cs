using BelajarHTMLHelpers.Models;
using Microsoft.AspNetCore.Mvc;

namespace BelajarHTMLHelpers.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginModel model)
        {
            if (ModelState.IsValid)
            {
                return RedirectToAction("Index", "Home");
            }
            // If invalid, redisplay the form
            return View(model);
        }
    }
}
