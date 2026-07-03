using InventoryApp.Data;
using InventoryApp.Data.InventoryApp.Data;
using InventoryApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace InventoryApp.Areas.Identity.Pages.Products
{
    [Authorize]
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Product Product { get; set; }
        public async Task<IActionResult> OnGet(int id)
        {
            Product = await _context.Products.FirstOrDefaultAsync(c => c.Id == id);
            if (Product == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {

            var ProductDb = await _context.Products.FindAsync(Product.Id);

            if (ProductDb == null)
            {
                return NotFound();
            }

            _context.Products.Remove(ProductDb);

            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");

        }
    }
}
