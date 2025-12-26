using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StrakhovOnlineStore.Data;
using StrakhovOnlineStore.Models;

namespace StrakhovOnlineStore.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Product> Products { get; set; } = new List<Product>();
        public string SearchQuery { get; set; } = string.Empty;

        public async Task OnGetAsync(string? search)
        {
            SearchQuery = search ?? string.Empty;
            
            var query = _context.Products
                .Include(p => p.Category)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => p.Name.Contains(search) || p.Description.Contains(search));
            }

            Products = await query.Take(8).ToListAsync();
        }
    }
}
