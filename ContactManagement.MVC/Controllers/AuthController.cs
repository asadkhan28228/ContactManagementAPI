
using ContactManagement.MVC.Models.ViewModels;
using ContactManagement.MVC.Models.ViewModels.Auth;
using ContactManagement.MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace ContactManagement.MVC.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApiService _apiService;

        public AuthController(ApiService apiService)
        {
            _apiService = apiService;
        }

        // GET: Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // GET: Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var response = await _apiService.PostAsync<
                    RegisterViewModel,
                    ApiResponseViewModel<AuthResponseViewModel>
                >("api/Auth/register", model);

                if (response == null || !response.Success)
                {
                    ModelState.AddModelError(
                        "",
                        response?.Message ?? "Registration failed."
                    );

                    return View(model);
                }

                TempData["Success"] = "Registration successful. Please login.";

                return RedirectToAction("Login");
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(
                    "",
                    "Unable to connect to the API."
                );

                return View(model);
            }
        }

        // POST: Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var response = await _apiService.PostAsync<
                    LoginViewModel,
                    ApiResponseViewModel<AuthResponseViewModel>
                >("api/Auth/login", model);

                if (response == null || !response.Success || response.Data == null)
                {
                    ModelState.AddModelError(
                        "",
                        response?.Message ?? "Invalid email or password."
                    );

                    return View(model);
                }

                HttpContext.Session.SetString(
                    "JWToken",
                    response.Data.Token
                );

                HttpContext.Session.SetString(
                    "FullName",
                    response.Data.FullName
                );

                HttpContext.Session.SetString(
                    "Email",
                    response.Data.Email
                );

                return RedirectToAction("Index", "Home");
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError(
                    "",
                    "Unable to connect to the API."
                );

                return View(model);
            }
        }

        // Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();

            return RedirectToAction("Login");
        }
    }
}
