using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RecallNoticePlatform.Models;

namespace RecallNoticePlatform.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Notice> Notices { get; set; }
        public DbSet<Finding> Findings { get; set; }
        public DbSet<FindingNotice> FindingNotices { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Share> Shares { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // A notice can only be added once to the same finding
            builder.Entity<FindingNotice>()
                .HasIndex(fn => new { fn.FindingId, fn.NoticeId })
                .IsUnique();

            // A finding can only be shared once with the same customer
            builder.Entity<Share>()
                .HasIndex(s => new { s.FindingId, s.CustomerId })
                .IsUnique();

            // Speeds up searching by recall number
            builder.Entity<Notice>()
                .HasIndex(n => n.RecallNumber);
        }
    }
}
