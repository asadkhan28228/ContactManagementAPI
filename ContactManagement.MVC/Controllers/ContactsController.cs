
using ContactManagement.MVC.Models.ViewModels;
using ContactManagement.MVC.Services;
using Microsoft.AspNetCore.Mvc;

namespace ContactManagement.MVC.Controllers
{
    public class ContactsController : Controller
    {
        private readonly ApiService _apiService;

        public ContactsController(ApiService apiService)
        {
            _apiService = apiService;
        }

        // Contacts List, Search, Filter, Sort and Pagination
        [HttpGet]
        public async Task<IActionResult> Index(
            int pageNumber = 1,
            int pageSize = 10,
            string? search = null,
            string? city = null,
            bool? isActive = null,
            string sortBy = "Id",
            string sortOrder = "asc")
        {
            try
            {
                string endpoint =
                    $"api/Contacts/paged" +
                    $"?PageNumber={pageNumber}" +
                    $"&PageSize={pageSize}" +
                    $"&Search={Uri.EscapeDataString(search ?? "")}" +
                    $"&City={Uri.EscapeDataString(city ?? "")}" +
                    $"&SortBy={Uri.EscapeDataString(sortBy)}" +
                    $"&SortOrder={Uri.EscapeDataString(sortOrder)}";

                if (isActive.HasValue)
                {
                    endpoint += $"&IsActive={isActive.Value}";
                }

                var response = await _apiService.GetAsync<
                    ApiResponseViewModel<PaginationViewModel<ContactViewModel>>
                >(endpoint);

                var model = response?.Data ??
                    new PaginationViewModel<ContactViewModel>();

                model.Search = search;
                model.City = city;
                model.IsActive = isActive;
                model.SortBy = sortBy;
                model.SortOrder = sortOrder;

                return View(model);
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "Unable to connect to API.";
                return View(new PaginationViewModel<ContactViewModel>());
            }
        }

        // Create Contact - GET
        [HttpGet]
        public IActionResult Create()
        {
            return View(new ContactViewModel());
        }

        // Create Contact - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ContactViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var response = await _apiService.PostAsync<
                    ContactViewModel,
                    ApiResponseViewModel<ContactViewModel>
                >("api/Contacts", model);

                if (response == null || !response.Success)
                {
                    ModelState.AddModelError(
                        "",
                        response?.Message ?? "Unable to create contact.");

                    return View(model);
                }

                TempData["Success"] = "Contact created successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError("", "Unable to connect to API.");
                return View(model);
            }
        }

        // Edit Contact - GET
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var response = await _apiService.GetAsync<
                    ApiResponseViewModel<ContactViewModel>
                >($"api/Contacts/{id}");

                if (response == null ||
                    !response.Success ||
                    response.Data == null)
                {
                    TempData["Error"] = "Contact not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(response.Data);
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "Unable to connect to API.";
                return RedirectToAction(nameof(Index));
            }
        }

        // Edit Contact - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            ContactViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var response = await _apiService.PutAsync<
                    ContactViewModel,
                    ApiResponseViewModel<object>
                >($"api/Contacts/{id}", model);

                if (response == null || !response.Success)
                {
                    ModelState.AddModelError(
                        "",
                        response?.Message ?? "Unable to update contact.");

                    return View(model);
                }

                TempData["Success"] = "Contact updated successfully.";

                return RedirectToAction(nameof(Index));
            }
            catch (HttpRequestException)
            {
                ModelState.AddModelError("", "Unable to connect to API.");
                return View(model);
            }
        }

        // Delete Contact - POST (Soft Delete)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _apiService.DeleteAsync(
                    $"api/Contacts/{id}");

                if (!response)
                {
                    TempData["Error"] = "Unable to delete contact.";
                }
                else
                {
                    TempData["Success"] = "Contact deleted successfully.";
                }
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "Unable to connect to API.";
            }

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var response = await _apiService.GetAsync<
                    ApiResponseViewModel<ContactViewModel>
                >($"api/Contacts/{id}");

                if (response == null || !response.Success || response.Data == null)
                {
                    TempData["Error"] = "Contact not found.";
                    return RedirectToAction(nameof(Index));
                }

                return View(response.Data);
            }
            catch (HttpRequestException)
            {
                TempData["Error"] = "Unable to connect to API.";
                return RedirectToAction(nameof(Index));
            }
        }

    }
}
