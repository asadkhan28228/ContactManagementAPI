
namespace ContactManagement.BLL.DTOs
{
    public class ContactStatisticsDto
    {
        public int TotalContacts { get; set; }
        public int ActiveContacts { get; set; }
        public int InactiveContacts { get; set; }
        public int DeletedContacts { get; set; }
    }
}
