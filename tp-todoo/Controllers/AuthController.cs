using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace tp_todoo.Controllers
{
    public class AuthController
    {
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username))
            {
                ViewBag.Error = "Nom d'utilisateur invalide";
                return View();
            }
            HttpContext.Session.SetString("Username", username);

            return RedirectToAction("Index", "Todos");
        }

        public IActionResult Logout()
        {

            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
