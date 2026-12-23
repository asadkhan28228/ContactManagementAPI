
using ContactManagement.DAL.Context;
using ContactManagement.DAL.Entities;
using ContactManagement.DAL.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ContactManagement.DAL.Repositories
{
    public class ContactRepository : IContactRepository
    {
        private readonly ApplicationDbContext _context;

        public ContactRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Contact>> GetAllAsync()
        {
            return await _context.Contacts
                .Where(c => !c.IsDeleted)
                .ToListAsync();
        }

        public async Task<Contact?> GetByIdAsync(int id)
        {
            return await _context.Contacts
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
        }

        public async Task AddAsync(Contact contact)
        {
            await _context.Contacts.AddAsync(contact);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Contact contact)
        {
            _context.Contacts.Update(contact);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Contact contact)
        {
            contact.IsDeleted = true;
            contact.IsActive = false;
            contact.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }

        public async Task<(List<Contact> Contacts, int TotalRecords)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? search,
            string? city,
            bool? isActive,
            string sortBy,
            string sortOrder)
        {
            var query = _context.Contacts
                .Where(c => !c.IsDeleted)
                .AsQueryable();

            // Search
            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();

                query = query.Where(c =>
                    c.FirstName.Contains(search) ||
                    c.LastName.Contains(search) ||
                    c.Email.Contains(search) ||
                    c.PhoneNumber.Contains(search));
            }

            // City Filter
            if (!string.IsNullOrWhiteSpace(city))
            {
                city = city.Trim();

                query = query.Where(c =>
                    c.City != null && c.City.Contains(city));
            }

            // Active / Inactive Filter
            if (isActive.HasValue)
            {
                query = query.Where(c =>
                    c.IsActive == isActive.Value);
            }

            int totalRecords = await query.CountAsync();

            bool descending = string.Equals(
                sortOrder,
                "desc",
                StringComparison.OrdinalIgnoreCase);

            query = (sortBy ?? "Id").ToLowerInvariant() switch
            {
                "firstname" => descending
                    ? query.OrderByDescending(c => c.FirstName)
                    : query.OrderBy(c => c.FirstName),

                "lastname" => descending
                    ? query.OrderByDescending(c => c.LastName)
                    : query.OrderBy(c => c.LastName),

                "email" => descending
                    ? query.OrderByDescending(c => c.Email)
                    : query.OrderBy(c => c.Email),

                "createdat" => descending
                    ? query.OrderByDescending(c => c.CreatedAt)
                    : query.OrderBy(c => c.CreatedAt),

                _ => descending
                    ? query.OrderByDescending(c => c.Id)
                    : query.OrderBy(c => c.Id)
            };

            var contacts = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (contacts, totalRecords);
        }

        public async Task<List<Contact>> GetActiveAsync()
        {
            return await _context.Contacts
                .Where(c => c.IsActive && !c.IsDeleted)
                .ToListAsync();
        }

        public async Task<bool> EmailExistsAsync(
            string email,
            int? excludeId = null)
        {
            email = email.Trim();

            var query = _context.Contacts
                .Where(c => !c.IsDeleted && c.Email == email);

            if (excludeId.HasValue)
            {
                query = query.Where(c => c.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<(int Total, int Active, int Inactive, int Deleted)>
            GetStatisticsAsync()
        {
            int total = await _context.Contacts.CountAsync();

            int active = await _context.Contacts.CountAsync(
                c => c.IsActive && !c.IsDeleted);

            int inactive = await _context.Contacts.CountAsync(
                c => !c.IsActive && !c.IsDeleted);

            int deleted = await _context.Contacts.CountAsync(
                c => c.IsDeleted);

            return (total, active, inactive, deleted);
        }
    }
}
