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
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Product Product { get; set; }

        public IEnumerable<SelectListItem> CategoriesSelectList { get; set; }
        public List<Category> Categories { get; set; }

        public IActionResult OnGet()
        {
            Categories = _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToList();
            CategoriesSelectList = Categories
                .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                .ToList();

            return Page();
        }

        //Handler for POST request to create a new category
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Categories = _context.Categories
                    .AsNoTracking()
                    .OrderBy(c => c.Name)
                    .ToList();
                CategoriesSelectList = Categories
                    .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
                    .ToList();

                return Page();
            }
            _context.Products.Add(Product);
            await _context.SaveChangesAsync();
            return RedirectToPage("./Index");

        }
    }
}
