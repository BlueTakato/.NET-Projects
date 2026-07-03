using InventoryApp.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using InventoryApp.Models;
using Microsoft.EntityFrameworkCore;
using InventoryApp.Data.InventoryApp.Data;

namespace InventoryApp.Areas.Identity.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Category> Categories { get; set; }
        public async Task OnGet()
        {
            Categories = await _context.Categories.ToListAsync();
        }
    }
}
