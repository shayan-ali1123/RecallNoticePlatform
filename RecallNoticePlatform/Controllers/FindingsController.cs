using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecallNoticePlatform.Data;
using RecallNoticePlatform.Models;

namespace RecallNoticePlatform.Controllers
{
    // Lets employees create and manage their own findings (saved risk reviews).
    [Authorize(Roles = AppRoles.Employee)]
    public class FindingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public FindingsController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // List of the current employee's findings
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var findings = await _context.Findings
                .AsNoTracking()
                .Include(f => f.FindingNotices)
                .Include(f => f.Shares)
                .Where(f => f.OwnerId == userId)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();

            return View(findings);
        }

        public IActionResult Create()
        {
            return View();
        }

        // Saves a new finding owned by the current employee
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title")] Finding finding)
        {
            if (!ModelState.IsValid)
            {
                return View(finding);
            }

            finding.OwnerId = _userManager.GetUserId(User)!;
            finding.CreatedAt = DateTime.UtcNow;

            _context.Findings.Add(finding);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = finding.Id });
        }

        // Shows one finding with its selected notices
        public async Task<IActionResult> Details(int? id)
        {
            var finding = await GetOwnFindingAsync(id);
            if (finding == null)
            {
                return NotFound();
            }

            return View(finding);
        }

        // Asks the employee to confirm before deleting
        public async Task<IActionResult> Delete(int? id)
        {
            var finding = await GetOwnFindingAsync(id);
            if (finding == null)
            {
                return NotFound();
            }

            return View(finding);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var finding = await GetOwnFindingAsync(id);
            if (finding == null)
            {
                return NotFound();
            }

            _context.Findings.Remove(finding);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Loads a finding only if it belongs to the current employee
        private async Task<Finding?> GetOwnFindingAsync(int? id)
        {
            if (id == null)
            {
                return null;
            }

            var userId = _userManager.GetUserId(User);

            return await _context.Findings
                .Include(f => f.FindingNotices)
                    .ThenInclude(fn => fn.Notice)
                .Include(f => f.Shares)
                .FirstOrDefaultAsync(f => f.Id == id && f.OwnerId == userId);
        }
    }
}