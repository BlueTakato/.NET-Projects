using InventoryApp.Data;
using InventoryApp.Data.InventoryApp.Data;
using InventoryApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryApp.Areas.Identity.Pages.Products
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
        public Product? Product { get; set; }
        public IEnumerable<SelectListItem> CategoriesSelectList { get; set; }
        public List<Category> Categories { get; set; }

        public async Task<IActionResult> OnGet(int id)
        {
            Product = await _context.Products.FindAsync(id);
            Categories = _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToList();
            CategoriesSelectList = Categories
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToList();
            if (Product == null)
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
            _context.Attach(Product).State = EntityState.Modified;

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
