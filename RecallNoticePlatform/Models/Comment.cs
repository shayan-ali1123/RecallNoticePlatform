using System.ComponentModel.DataAnnotations;

namespace RecallNoticePlatform.Models
{
    // A comment on a notice within a finding, written by an employee or a customer.
    public class Comment
    {
        public int Id { get; set; }

        [Required, StringLength(2000)]
        public string Text { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Id of the user who wrote the comment
        public string AuthorId { get; set; } = string.Empty;

        public int FindingNoticeId { get; set; }
        public FindingNotice FindingNotice { get; set; } = null!;
    }
}
