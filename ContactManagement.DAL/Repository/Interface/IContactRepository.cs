
using ContactManagement.DAL.Entities;

namespace ContactManagement.DAL.Interfaces
{
    public interface IContactRepository
    {
        Task<List<Contact>> GetAllAsync();

        Task<Contact?> GetByIdAsync(int id);

        Task AddAsync(Contact contact);

        Task UpdateAsync(Contact contact);

        Task DeleteAsync(Contact contact);

        Task<(List<Contact> Contacts, int TotalRecords)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            string? search,
            string? city,
            bool? isActive,
            string sortBy,
            string sortOrder
        );

        Task<List<Contact>> GetActiveAsync();

        Task<bool> EmailExistsAsync(string email, int? excludeId = null);

        Task<(int Total, int Active, int Inactive, int Deleted)>
            GetStatisticsAsync();
    }
}
