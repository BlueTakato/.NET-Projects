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
    public class EditModel : PageModel
    {

        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Category? Category { get; set; }

        public async Task<IActionResult> OnGet(int id)
        {
            Category = await _context.Categories.FindAsync(id);
            if (Category == null)
            {
                return NotFound();
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            //Marcamos el objeto como modificado para que EF Core sepa que debe actualizarlo en la base de datos
            _context.Attach(Category).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return NotFound();
            }

            return RedirectToPage("./Index");

        }
    }
}
