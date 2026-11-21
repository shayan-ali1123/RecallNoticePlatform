using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecallNoticePlatform.Data;
using RecallNoticePlatform.Models;

namespace RecallNoticePlatform.Controllers
{
    // Lets customers read the findings shared with them and add their own comments.
    [Authorize(Roles = AppRoles.Customer)]
    public class SharedFindingsController : Controller
    {
        private const int MaxCommentLength = 2000;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public SharedFindingsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // List of the findings shared with the current customer
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var findings = await _context.Findings
                .AsNoTracking()
                .Include(f => f.FindingNotices)
                .Where(f => f.Shares.Any(s => s.CustomerId == userId))
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();

            return View(findings);
        }

        // One shared finding with its notices and all comments (read-only)
        public async Task<IActionResult> Details(int? id)
        {
            var finding = await GetSharedFindingAsync(id);
            if (finding == null)
            {
                return NotFound();
            }

            ViewBag.Authors = await GetAuthorNamesAsync(finding);
            return View(finding);
        }

        // Adds the customer's own comment to a notice in a finding shared with them
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int findingId, int findingNoticeId, string? text)
        {
            var finding = await GetSharedFindingAsync(findingId);
            if (finding == null)
            {
                return NotFound();
            }

            var item = finding.FindingNotices.FirstOrDefault(fn => fn.Id == findingNoticeId);
            if (item == null)
            {
                return NotFound();
            }

            text = (text ?? string.Empty).Trim();
            if (text.Length == 0 || text.Length > MaxCommentLength)
            {
                TempData["Error"] = $"A comment must be between 1 and {MaxCommentLength} characters.";
                return RedirectToAction(nameof(Details), new { id = findingId });
            }

            _context.Comments.Add(new Comment
            {
                FindingNoticeId = findingNoticeId,
                AuthorId = _userManager.GetUserId(User)!,
                Text = text,
                CreatedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
            TempData["Message"] = "Comment added.";

            return RedirectToAction(nameof(Details), new { id = findingId });
        }

        // Loads a finding only if it has been shared with the current customer
        private async Task<Finding?> GetSharedFindingAsync(int? id)
        {
            if (id == null)
            {
                return null;
            }

            var userId = _userManager.GetUserId(User);

            return await _context.Findings
                .Include(f => f.FindingNotices).ThenInclude(fn => fn.Notice)
                .Include(f => f.FindingNotices).ThenInclude(fn => fn.Comments)
                .FirstOrDefaultAsync(f => f.Id == id && f.Shares.Any(s => s.CustomerId == userId));
        }

        // Maps each comment author's id to their email, for display
        private async Task<Dictionary<string, string>> GetAuthorNamesAsync(Finding finding)
        {
            var authorIds = finding.FindingNotices
                .SelectMany(fn => fn.Comments)
                .Select(c => c.AuthorId)
                .Distinct()
                .ToList();

            return await _userManager.Users
                .Where(u => authorIds.Contains(u.Id))
                .ToDictionaryAsync(u => u.Id, u => u.Email ?? u.UserName ?? "Unknown");
        }
    }
}
