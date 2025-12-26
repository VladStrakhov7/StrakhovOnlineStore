using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StrakhovOnlineStore.Data;
using StrakhovOnlineStore.Models;

namespace StrakhovOnlineStore.Pages.Catalog
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Product> Products { get; set; } = new List<Product>();
        public IList<Category> Categories { get; set; } = new List<Category>();
        public int? SelectedCategoryId { get; set; }

        public async Task OnGetAsync(int? categoryId)
        {
            SelectedCategoryId = categoryId;
            Categories = await _context.Categories.ToListAsync();

            var query = _context.Products
                .Include(p => p.Category)
                .AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            Products = await query.ToListAsync();
        }
    }
}

