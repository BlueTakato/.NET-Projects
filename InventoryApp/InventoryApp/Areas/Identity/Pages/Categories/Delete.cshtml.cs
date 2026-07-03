using InventoryApp.Data;
using InventoryApp.Data.InventoryApp.Data;
using InventoryApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace InventoryApp.Areas.Identity.Pages.Categories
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
        public Category Category { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (Category == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {

            var CategoryDB = await _context.Categories.FindAsync(Category.Id);

            if (CategoryDB == null)
            {
                return NotFound();
            }

            _context.Categories.Remove(CategoryDB);

            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");

        }
    }
}
