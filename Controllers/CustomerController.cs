using AbbyVorsterCustomerTracker.Data;
using AbbyVorsterCustomerTracker.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace AbbyVorsterCustomerTracker.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 10;

        public CustomerController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? nameFilter, string? vatFilter, string sortField = "Name", bool sortDesc = false, int page = 1)
        {
            var query = _context.Customers.AsQueryable();

            if (!string.IsNullOrWhiteSpace(nameFilter))
            {
                query = query.Where(c => c.Name.Contains(nameFilter));
            }

            if (!string.IsNullOrWhiteSpace(vatFilter))
            {
                query = query.Where(c => c.VatNumber != null && c.VatNumber.Contains(vatFilter));
            }

            query = sortField switch
            {
                "Address" => sortDesc ? query.OrderByDescending(c => c.Address) : query.OrderBy(c => c.Address),
                "TelephoneNumber" => sortDesc ? query.OrderByDescending(c => c.TelephoneNumber) : query.OrderBy(c => c.TelephoneNumber),
                "ContactPersonName" => sortDesc ? query.OrderByDescending(c => c.ContactPersonName) : query.OrderBy(c => c.ContactPersonName),
                "ContactPersonEmail" => sortDesc ? query.OrderByDescending(c => c.ContactPersonEmail) : query.OrderBy(c => c.ContactPersonEmail),
                "VatNumber" => sortDesc ? query.OrderByDescending(c => c.VatNumber) : query.OrderBy(c => c.VatNumber),
                _ => sortDesc ? query.OrderByDescending(c => c.Name) : query.OrderBy(c => c.Name),
            };

            var totalCount = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCount / (double)PageSize);
            page = Math.Clamp(page, 1, Math.Max(totalPages, 1));

            var customers = await query
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            var model = new CustomerListViewModel
            {
                Customers = customers,
                NameFilter = nameFilter,
                VatNumberFilter = vatFilter,
                PageIndex = page,
                TotalPages = totalPages,
                SortField = sortField,
                SortDescending = sortDesc
            };

            return View(model);
        }

        public async Task<IActionResult> Create()
        {
            return View("Edit", new Customer());
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers.FindAsync(id.Value);
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(Customer customer)
        {
            if (!string.IsNullOrWhiteSpace(customer.ContactPersonEmail) && !new EmailAddressAttribute().IsValid(customer.ContactPersonEmail))
            {
                ModelState.AddModelError(nameof(customer.ContactPersonEmail), "Contact person email must be a valid email address.");
            }

            if (!ModelState.IsValid)
            {
                return View("Edit", customer);
            }

            if (customer.Id == 0)
            {
                _context.Customers.Add(customer);
            }
            else
            {
                _context.Customers.Update(customer);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
