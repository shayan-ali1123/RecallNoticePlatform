namespace RecallNoticePlatform.Models
{
    // Join table: links one finding to one selected notice (many-to-many).
    public class FindingNotice
    {
        public int Id { get; set; }

        public int FindingId { get; set; }
        public Finding Finding { get; set; } = null!;

        public int NoticeId { get; set; }
        public Notice Notice { get; set; } = null!;

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}