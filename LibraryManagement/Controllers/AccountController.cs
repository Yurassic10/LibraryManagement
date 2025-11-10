using BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Models;

namespace LibraryManagement.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;
        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (_userService.Login(username, password))
            {
                HttpContext.Session.SetString("Username", username);
                return RedirectToAction("Index", "Books");
            }
            ViewBag.Error = "Невірний логін або пароль";
            return View();
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Register(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                ViewBag.Error = "Заповніть усі поля";
                return View(user);
            }

            _userService.Register(user);
            return RedirectToAction("Login");
        }

    }
}
