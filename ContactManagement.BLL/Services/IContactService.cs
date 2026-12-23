
using ContactManagement.BLL.DTOs;

namespace ContactManagement.BLL.Interfaces
{
    public interface IContactService
    {
        Task<List<ContactResponseDto>> GetAllAsync();

        Task<ContactResponseDto?> GetByIdAsync(int id);

        Task<ContactResponseDto> CreateAsync(CreateContactDto dto);

        Task<bool> UpdateAsync(int id, UpdateContactDto dto);

        Task<bool> DeleteAsync(int id);

        Task<PaginationResponseDto<ContactResponseDto>> GetPagedAsync(
            PaginationDto paginationDto);

        Task<List<ContactResponseDto>> GetActiveAsync();

        Task<ContactStatisticsDto> GetStatisticsAsync();
    }
}
