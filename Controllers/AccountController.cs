using Microsoft.AspNetCore.Mvc;
using TaskManager.Models;

namespace TaskManager.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (model.UserName == "admin" &&
                model.Password == "adminpwd")
            {
                HttpContext.Session.SetString("User", "admin");

                return RedirectToAction("Index", "Task");
            }

            ViewBag.Error = "Invalid Username or Password";

            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
    }
}