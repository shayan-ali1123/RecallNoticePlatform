using System.ComponentModel.DataAnnotations;

namespace RecallNoticePlatform.Models
{
    // An FDA medical device recall notice imported from the provided dataset.
    public class Notice
    {
        public int Id { get; set; }

        [Required, StringLength(10)]
        public string ProductCode { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string ProductCodeName { get; set; } = string.Empty;

        [StringLength(20)]
        public string? RegulationNumber { get; set; }

        // Not unique: one recall can cover more than one product code
        [Required, StringLength(30)]
        public string RecallNumber { get; set; } = string.Empty;

        public string ProductDescription { get; set; } = string.Empty;

        [StringLength(300)]
        public string? TradeName { get; set; }

        // 1 = most serious, 3 = least serious
        public int RecallClass { get; set; }

        public DateTime? ClassificationDate { get; set; }

        public DateTime? PostedDate { get; set; }

        // Empty while the recall is still open
        public DateTime? TerminationDate { get; set; }

        [StringLength(20)]
        public string? FeiNumber { get; set; }

        [Required, StringLength(200)]
        public string FirmName { get; set; } = string.Empty;

        public string RecallReason { get; set; } = string.Empty;

        public ICollection<FindingNotice> FindingNotices { get; set; } = new List<FindingNotice>();
    }
}
