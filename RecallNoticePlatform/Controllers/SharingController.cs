using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RecallNoticePlatform.Data;
using RecallNoticePlatform.Models;

namespace RecallNoticePlatform.Controllers
{
    // Lets employees share their findings with customers and stop sharing.
    [Authorize(Roles = AppRoles.Employee)]
    public class SharingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public SharingController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Page showing who a finding is shared with
        public async Task<IActionResult> Manage(int? id)
        {
            var finding = await GetOwnFindingAsync(id);
            if (finding == null)
            {
                return NotFound();
            }

            return View(await BuildViewModelAsync(finding));
        }

        // Shares the finding with the chosen customer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ShareWith(int findingId, string? customerId)
        {
            var finding = await GetOwnFindingAsync(findingId);
            if (finding == null)
            {
                return NotFound();
            }

            if (string.IsNullOrEmpty(customerId))
            {
                TempData["Error"] = "Choose a customer to share with.";
                return RedirectToAction(nameof(Manage), new { id = findingId });
            }

            var customer = await _userManager.FindByIdAsync(customerId);
            if (customer == null || !await _userManager.IsInRoleAsync(customer, AppRoles.Customer))
            {
                TempData["Error"] = "That customer could not be found.";
                return RedirectToAction(nameof(Manage), new { id = findingId });
            }

            if (finding.Shares.Any(s => s.CustomerId == customerId))
            {
                TempData["Error"] = "This finding is already shared with that customer.";
                return RedirectToAction(nameof(Manage), new { id = findingId });
            }

            try
            {
                _context.Shares.Add(new Share
                {
                    FindingId = findingId,
                    CustomerId = customerId,
                    SharedAt = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();
                TempData["Message"] = $"Finding shared with {customer.Email}.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "The finding could not be shared. Please try again.";
            }

            return RedirectToAction(nameof(Manage), new { id = findingId });
        }

        // Stops sharing the finding with one customer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> StopSharing(int findingId, int shareId)
        {
            var finding = await GetOwnFindingAsync(findingId);
            if (finding == null)
            {
                return NotFound();
            }

            var share = finding.Shares.FirstOrDefault(s => s.Id == shareId);
            if (share == null)
            {
                return NotFound();
            }

            _context.Shares.Remove(share);
            await _context.SaveChangesAsync();
            TempData["Message"] = "Sharing stopped.";

            return RedirectToAction(nameof(Manage), new { id = findingId });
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
                .Include(f => f.Shares)
                .FirstOrDefaultAsync(f => f.Id == id && f.OwnerId == userId);
        }

        // Builds the data for the sharing page
        private async Task<ShareManageViewModel> BuildViewModelAsync(Finding finding)
        {
            var customers = await _userManager.GetUsersInRoleAsync(AppRoles.Customer);
            var emailById = customers.ToDictionary(c => c.Id, c => c.Email ?? c.UserName ?? "Unknown");

            return new ShareManageViewModel
            {
                Finding = finding,
                SharedWith = finding.Shares
                    .Select(s => new SharedCustomer
                    {
                        ShareId = s.Id,
                        Email = emailById.ContainsKey(s.CustomerId) ? emailById[s.CustomerId] : "Unknown",
                        SharedAt = s.SharedAt
                    })
                    .OrderBy(s => s.Email)
                    .ToList(),
                AvailableCustomers = customers
                    .Where(c => finding.Shares.All(s => s.CustomerId != c.Id))
                    .OrderBy(c => c.Email)
                    .Select(c => new SelectListItem(c.Email ?? c.UserName ?? "Unknown", c.Id))
                    .ToList()
            };
        }
    }
}