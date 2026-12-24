
namespace ContactManagement.MVC.Models.ViewModels
{
    public class ContactStatisticsViewModel
    {
        public int TotalContacts { get; set; }

        public int ActiveContacts { get; set; }

        public int InactiveContacts { get; set; }

        public int DeletedContacts { get; set; }
    }
}
