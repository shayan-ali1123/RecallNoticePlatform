namespace RecallNoticePlatform.Models
{
    // Records that a finding has been shared with a customer.
    public class Share
    {
        public int Id { get; set; }

        public int FindingId { get; set; }
        public Finding Finding { get; set; } = null!;

        // Id of the customer who can see the finding
        public string CustomerId { get; set; } = string.Empty;

        public DateTime SharedAt { get; set; } = DateTime.UtcNow;
    }
}