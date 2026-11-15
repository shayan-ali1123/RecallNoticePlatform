using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RecallNoticePlatform.Data;
using RecallNoticePlatform.Models;

namespace RecallNoticePlatform.Controllers
{
    // Lets employees search the recall notices and read their details.
    [Authorize(Roles = AppRoles.Employee)]
    public class NoticesController : Controller
    {
        private const int PageSize = 20;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public NoticesController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Search page: keyword, filters and paged results
        public async Task<IActionResult> Index(NoticeSearchViewModel search)
        {
            var query = _context.Notices.AsNoTracking().AsQueryable();

            // Every word typed must appear in at least one of the text fields
            if (!string.IsNullOrWhiteSpace(search.Keyword))
            {
                var words = search.Keyword.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                foreach (var word in words)
                {
                    var term = word;
                    query = query.Where(n =>
                        (n.TradeName != null && n.TradeName.Contains(term)) ||
                        n.ProductDescription.Contains(term) ||
                        n.RecallReason.Contains(term) ||
                        n.FirmName.Contains(term) ||
                        n.RecallNumber.Contains(term));
                }
            }

            if (search.RecallClass.HasValue)
            {
                query = query.Where(n => n.RecallClass == search.RecallClass.Value);
            }

            if (!string.IsNullOrEmpty(search.ProductCode))
            {
                query = query.Where(n => n.ProductCode == search.ProductCode);
            }

            // A recall with no termination date is still open
            if (search.Status == "open")
            {
                query = query.Where(n => n.TerminationDate == null);
            }
            else if (search.Status == "closed")
            {
                query = query.Where(n => n.TerminationDate != null);
            }

            // Work out the paging
            search.TotalResults = await query.CountAsync();
            search.TotalPages = (int)Math.Ceiling(search.TotalResults / (double)PageSize);
            if (search.Page < 1)
            {
                search.Page = 1;
            }

            search.Results = await query
                .OrderByDescending(n => n.ClassificationDate)
                .ThenBy(n => n.Id)
                .Skip((search.Page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            // Fill the product type drop-down
            var types = await _context.Notices
                .Select(n => new { n.ProductCode, n.ProductCodeName })
                .Distinct()
                .OrderBy(p => p.ProductCodeName)
                .ToListAsync();
            search.ProductTypes = types
                .Select(p => new SelectListItem(p.ProductCodeName, p.ProductCode))
                .ToList();

            return View(search);
        }

        // Full details of one notice, with a drop-down to add it to a finding
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var notice = await _context.Notices
                .AsNoTracking()
                .FirstOrDefaultAsync(n => n.Id == id);

            if (notice == null)
            {
                return NotFound();
            }

            // The current employee's own findings, for the "add to finding" list
            var userId = _userManager.GetUserId(User);
            ViewBag.Findings = await _context.Findings
                .AsNoTracking()
                .Where(f => f.OwnerId == userId)
                .OrderBy(f => f.Title)
                .Select(f => new SelectListItem(f.Title, f.Id.ToString()))
                .ToListAsync();

            return View(notice);
        }
    }
}