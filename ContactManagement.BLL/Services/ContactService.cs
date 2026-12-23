
using ContactManagement.BLL.DTOs;
using ContactManagement.BLL.Interfaces;
using ContactManagement.DAL.Entities;
using ContactManagement.DAL.Interfaces;
using Microsoft.Extensions.Logging;

namespace ContactManagement.BLL.Services
{
    public class ContactService : IContactService
    {
        private readonly IContactRepository _contactRepository;
        private readonly ILogger<ContactService> _logger;

        public ContactService(
            IContactRepository contactRepository,
            ILogger<ContactService> logger)
        {
            _contactRepository = contactRepository;
            _logger = logger;
        }

        public async Task<List<ContactResponseDto>> GetAllAsync()
        {
            var contacts = await _contactRepository.GetAllAsync();

            return contacts.Select(MapToResponseDto).ToList();
        }

        public async Task<ContactResponseDto?> GetByIdAsync(int id)
        {
            var contact = await _contactRepository.GetByIdAsync(id);

            if (contact == null)
                return null;

            return MapToResponseDto(contact);
        }

        public async Task<ContactResponseDto> CreateAsync(CreateContactDto dto)
        {
            dto.Email = dto.Email.Trim();

            if (await _contactRepository.EmailExistsAsync(dto.Email))
            {
                throw new InvalidOperationException(
                    "A contact with this email already exists.");
            }

            var contact = new Contact
            {
                FirstName = dto.FirstName.Trim(),
                LastName = dto.LastName.Trim(),
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber.Trim(),
                Address = dto.Address,
                City = dto.City,
                DateOfBirth = dto.DateOfBirth,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                IsDeleted = false
            };

            await _contactRepository.AddAsync(contact);

            _logger.LogInformation(
                "Contact created successfully. Contact ID: {ContactId}",
                contact.Id);

            return MapToResponseDto(contact);
        }

        public async Task<bool> UpdateAsync(int id, UpdateContactDto dto)
        {
            var contact = await _contactRepository.GetByIdAsync(id);

            if (contact == null)
                return false;

            dto.Email = dto.Email.Trim();

            if (await _contactRepository.EmailExistsAsync(dto.Email, id))
            {
                throw new InvalidOperationException(
                    "Another contact with this email already exists.");
            }

            contact.FirstName = dto.FirstName.Trim();
            contact.LastName = dto.LastName.Trim();
            contact.Email = dto.Email;
            contact.PhoneNumber = dto.PhoneNumber.Trim();
            contact.Address = dto.Address;
            contact.City = dto.City;
            contact.DateOfBirth = dto.DateOfBirth;
            contact.IsActive = dto.IsActive;
            contact.UpdatedAt = DateTime.UtcNow;

            await _contactRepository.UpdateAsync(contact);

            _logger.LogInformation(
                "Contact updated successfully. Contact ID: {ContactId}",
                id);

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var contact = await _contactRepository.GetByIdAsync(id);

            if (contact == null)
                return false;

            await _contactRepository.DeleteAsync(contact);

            _logger.LogInformation(
                "Contact soft deleted. Contact ID: {ContactId}",
                id);

            return true;
        }

        public async Task<PaginationResponseDto<ContactResponseDto>> GetPagedAsync(
            PaginationDto paginationDto)
        {
            int pageNumber = Math.Max(1, paginationDto.PageNumber);
            int pageSize = Math.Clamp(paginationDto.PageSize, 1, 100);

            string sortBy = string.IsNullOrWhiteSpace(paginationDto.SortBy)
                ? "Id"
                : paginationDto.SortBy;

            string sortOrder = string.IsNullOrWhiteSpace(paginationDto.SortOrder)
                ? "asc"
                : paginationDto.SortOrder;

            var result = await _contactRepository.GetPagedAsync(
                pageNumber,
                pageSize,
                paginationDto.Search,
                paginationDto.City,
                paginationDto.IsActive,
                sortBy,
                sortOrder
            );

            int totalPages = (int)Math.Ceiling(
                result.TotalRecords / (double)pageSize);

            return new PaginationResponseDto<ContactResponseDto>
            {
                Data = result.Contacts.Select(MapToResponseDto).ToList(),
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalRecords = result.TotalRecords,
                TotalPages = totalPages,
                HasPreviousPage = pageNumber > 1,
                HasNextPage = pageNumber < totalPages
            };
        }

        public async Task<List<ContactResponseDto>> GetActiveAsync()
        {
            var contacts = await _contactRepository.GetActiveAsync();

            return contacts.Select(MapToResponseDto).ToList();
        }

        public async Task<ContactStatisticsDto> GetStatisticsAsync()
        {
            var statistics = await _contactRepository.GetStatisticsAsync();

            return new ContactStatisticsDto
            {
                TotalContacts = statistics.Total,
                ActiveContacts = statistics.Active,
                InactiveContacts = statistics.Inactive,
                DeletedContacts = statistics.Deleted
            };
        }

        private static ContactResponseDto MapToResponseDto(Contact contact)
        {
            return new ContactResponseDto
            {
                Id = contact.Id,
                FirstName = contact.FirstName,
                LastName = contact.LastName,
                Email = contact.Email,
                PhoneNumber = contact.PhoneNumber,
                Address = contact.Address,
                City = contact.City,
                DateOfBirth = contact.DateOfBirth,
                CreatedAt = contact.CreatedAt,
                UpdatedAt = contact.UpdatedAt,
                IsActive = contact.IsActive
            };
        }
    }
}
