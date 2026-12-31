namespace FisioFlow_Web.Areas.Admin.Models
{
    public class PaginationViewModel<T>
    {
        public List<T> Data { get; set; } = new();

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int TotalItems { get; set; }

        public int TotalPages { get; set; }
    }
}