using System.ComponentModel.DataAnnotations;

namespace RecallNoticePlatform.Models
{
    // A saved risk review made by an employee, grouping the relevant notices.
    public class Finding
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Id of the employee who owns this finding
        public string OwnerId { get; set; } = string.Empty;

        public ICollection<FindingNotice> FindingNotices { get; set; } = new List<FindingNotice>();

        public ICollection<Share> Shares { get; set; } = new List<Share>();
    }
}
