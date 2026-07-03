using InventoryApp.Data;
using InventoryApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace InventoryApp.Areas.Identity.Pages.Products
{
    using InventoryApp.Data.InventoryApp.Data;
    using Microsoft.AspNetCore.Authorization;

    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Product> Products { get; set; }
        public SelectList CategoryList { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SearchName { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? SearchCategory { get; set; }

        public int LowStockProducts { get; set; }

        public async Task OnGet()
        {
            var categories = await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();

            CategoryList = new SelectList(categories, "Id", "Name");

            //Consulta eager loading para incluir la categoría relacionada con cada producto
            IQueryable<Product> query = _context.Products
                .Include(p => p.Category);

            if (!string.IsNullOrEmpty(SearchName))
            {
                query = query.Where(p => p.Name.Contains(SearchName));
            }

            //Filtro por categoria solo si se ha seleccionado una categoría válida
            if(SearchCategory.HasValue && SearchCategory.Value > 0)
            {
                query = query.Where(p => p.CategoryId == SearchCategory);
            }

            //Contar productos con stock bajo (menos de 5 unidades)
            LowStockProducts = await query.CountAsync(p => p.Stock < 5);

            //Consulta final con filtros aplicados
            Products = await query
                .ToListAsync();
        }
    }
}
