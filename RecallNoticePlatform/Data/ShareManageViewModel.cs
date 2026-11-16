using Microsoft.AspNetCore.Mvc.Rendering;

namespace RecallNoticePlatform.Models
{
    // Data for the page where an employee shares a finding with customers.
    public class ShareManageViewModel
    {
        public Finding Finding { get; set; } = null!;

        public List<SharedCustomer> SharedWith { get; set; } = new List<SharedCustomer>();

        public List<SelectListItem> AvailableCustomers { get; set; } = new List<SelectListItem>();
    }

    // One customer a finding is already shared with.
    public class SharedCustomer
    {
        public int ShareId { get; set; }

        public string Email { get; set; } = string.Empty;

        public DateTime SharedAt { get; set; }
    }
}
