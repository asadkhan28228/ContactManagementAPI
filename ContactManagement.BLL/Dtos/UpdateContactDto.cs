
namespace ContactManagement.BLL.DTOs
{
    public class UpdateContactDto
    {
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string? Address { get; set; }

        public string? City { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public bool IsActive { get; set; }
    }
}
