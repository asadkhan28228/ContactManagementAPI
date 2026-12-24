
using System.Diagnostics;
using ContactManagement.MVC.Models;
using ContactManagement.MVC.Models.ViewModels;
using ContactManagement.MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace ContactManagement.MVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApiService _apiService;

        public HomeController(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            var token = HttpContext.Session.GetString("JWToken");

            if (string.IsNullOrEmpty(token))
            {
                return RedirectToAction("Login", "Auth");
            }

            ViewBag.FullName = HttpContext.Session.GetString("FullName");

            try
            {
                var response = await _apiService.GetAsync<
                    ApiResponseViewModel<ContactStatisticsViewModel>
                >("api/Contacts/statistics");

                if (response != null && response.Success)
                {
                    return View(response.Data ??
                        new ContactStatisticsViewModel());
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "Unable to connect to API.";
            }

            return View(new ContactStatisticsViewModel());
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
