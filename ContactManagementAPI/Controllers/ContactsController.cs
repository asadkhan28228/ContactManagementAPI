
using ContactManagement.API.Models;
using ContactManagement.BLL.DTOs;
using ContactManagement.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ContactManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactsController : ControllerBase
    {
        private readonly IContactService _contactService;

        public ContactsController(IContactService contactService)
        {
            _contactService = contactService;
        }

        // Get All Contacts
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var contacts = await _contactService.GetAllAsync();

            return Ok(ApiResponse<object>.SuccessResponse(
                contacts,
                "Contacts retrieved successfully."));
        }

        // Get Contact By ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var contact = await _contactService.GetByIdAsync(id);

            if (contact == null)
            {
                return NotFound(
                    ApiResponse<object>.FailureResponse(
                        "Contact not found."));
            }

            return Ok(ApiResponse<object>.SuccessResponse(
                contact,
                "Contact retrieved successfully."));
        }

        // Create Contact
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateContactDto dto)
        {
            var contact = await _contactService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = contact.Id },
                ApiResponse<object>.SuccessResponse(
                    contact,
                    "Contact created successfully."));
        }

        // Update Contact
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateContactDto dto)
        {
            var result = await _contactService.UpdateAsync(id, dto);

            if (!result)
            {
                return NotFound(
                    ApiResponse<object>.FailureResponse(
                        "Contact not found."));
            }

            return Ok(ApiResponse<object>.SuccessResponse(
                (object?)null,
                "Contact updated successfully."));
        }

        // Soft Delete Contact
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _contactService.DeleteAsync(id);

            if (!result)
            {
                return NotFound(
                    ApiResponse<object>.FailureResponse(
                        "Contact not found."));
            }

            return Ok(ApiResponse<object>.SuccessResponse(
                (object?)null,
                "Contact deleted successfully."));
        }

        // Search, Filter, Sort and Pagination
        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged(
            [FromQuery] PaginationDto paginationDto)
        {
            var result = await _contactService.GetPagedAsync(
                paginationDto);

            return Ok(ApiResponse<object>.SuccessResponse(
                result,
                "Contacts retrieved successfully."));
        }

        // Get Active Contacts
        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
        {
            var contacts = await _contactService.GetActiveAsync();

            return Ok(ApiResponse<object>.SuccessResponse(
                contacts,
                "Active contacts retrieved successfully."));
        }

        // Contact Statistics
        [HttpGet("statistics")]
        public async Task<IActionResult> GetStatistics()
        {
            var statistics = await _contactService.GetStatisticsAsync();

            return Ok(ApiResponse<object>.SuccessResponse(
                statistics,
                "Contact statistics retrieved successfully."));
        }
    }
}
