using Microsoft.AspNetCore.Mvc.Rendering;

namespace RecallNoticePlatform.Models
{
    // Holds the search form values and the results shown on the search page.
    public class NoticeSearchViewModel
    {
        public string? Keyword { get; set; }
        public int? RecallClass { get; set; }
        public string? ProductCode { get; set; }

        // "open" or "closed"; empty means both
        public string? Status { get; set; }

        public int Page { get; set; } = 1;
        public int TotalPages { get; set; }
        public int TotalResults { get; set; }

        public List<Notice> Results { get; set; } = new List<Notice>();
        public List<SelectListItem> ProductTypes { get; set; } = new List<SelectListItem>();
    }
}
