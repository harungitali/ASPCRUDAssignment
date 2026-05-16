using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ASPCRUDAssignment.Data;
using ASPCRUDAssignment.Models;

namespace ASPCRUDAssignment.Pages.Orders
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Order Order { get; set; } = new Order();

        // GET: /Orders/Create
        public IActionResult OnGet()
        {
            Order.OrderDate = DateTime.Today;
            return Page();
        }

        // POST: /Orders/Create
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();  // Return form with validation errors
            }

            _context.Orders.Add(Order);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Order for '{Order.CustomerName}' was created successfully!";
            return RedirectToPage("Index");
        }
    }
}
