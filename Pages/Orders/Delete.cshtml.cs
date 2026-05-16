using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ASPCRUDAssignment.Data;
using ASPCRUDAssignment.Models;

namespace ASPCRUDAssignment.Pages.Orders
{
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Order Order { get; set; } = new Order();

        // GET: /Orders/Delete/{id}
        public async Task<IActionResult> OnGetAsync(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            Order = order;
            return Page();
        }

        // POST: /Orders/Delete/{id}
        public async Task<IActionResult> OnPostAsync()
        {
            var order = await _context.Orders.FindAsync(Order.Id);

            if (order != null)
            {
                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Order #{order.Id} for '{order.CustomerName}' was deleted.";
            }

            return RedirectToPage("Index");
        }
    }
}
