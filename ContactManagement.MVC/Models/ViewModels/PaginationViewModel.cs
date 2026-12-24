
namespace ContactManagement.MVC.Models.ViewModels
{
    public class PaginationViewModel<T>
    {
        public List<T> Data { get; set; } = new();

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int TotalRecords { get; set; }

        public int TotalPages { get; set; }

        public bool HasPreviousPage { get; set; }

        public bool HasNextPage { get; set; }

        public string? Search { get; set; }

        public string? City { get; set; }

        public bool? IsActive { get; set; }

        public string SortBy { get; set; } = "Id";

        public string SortOrder { get; set; } = "asc";
    }
}
