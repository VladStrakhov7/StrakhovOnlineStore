using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using StrakhovOnlineStore.Data;
using StrakhovOnlineStore.Models;

namespace StrakhovOnlineStore.Pages.Cart
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public IndexModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public List<CartItem> CartItems { get; set; } = new List<CartItem>();
        public decimal TotalPrice { get; set; }

        public async Task OnGetAsync()
        {
            await LoadCartItemsAsync();
            CalculateTotal();
        }

        public async Task<IActionResult> OnPostAddToCartAsync(int productId)
        {
            HttpContext.Session.SetString("Cart", "active"); // Инициализация сессии
            var sessionId = HttpContext.Session.Id;
            var userId = User.Identity?.IsAuthenticated == true ? _userManager.GetUserId(User) : null;

            var existingItem = await _context.CartItems
                .FirstOrDefaultAsync(c => c.ProductId == productId && 
                    (c.SessionId == sessionId || (userId != null && c.UserId == userId)));

            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                var cartItem = new CartItem
                {
                    ProductId = productId,
                    Quantity = 1,
                    SessionId = sessionId,
                    UserId = userId
                };
                _context.CartItems.Add(cartItem);
            }

            await _context.SaveChangesAsync();
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostUpdateQuantityAsync(int cartItemId, int quantity)
        {
            var cartItem = await _context.CartItems
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.Id == cartItemId);

            if (cartItem != null)
            {
                if (quantity <= 0)
                {
                    _context.CartItems.Remove(cartItem);
                }
                else
                {
                    cartItem.Quantity = quantity;
                }
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostRemoveAsync(int cartItemId)
        {
            var cartItem = await _context.CartItems.FindAsync(cartItemId);
            if (cartItem != null)
            {
                _context.CartItems.Remove(cartItem);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }

        private async Task LoadCartItemsAsync()
        {
            HttpContext.Session.SetString("Cart", "active"); // Инициализация сессии
            var sessionId = HttpContext.Session.Id;
            var userId = User.Identity?.IsAuthenticated == true ? _userManager.GetUserId(User) : null;

            CartItems = await _context.CartItems
                .Include(c => c.Product)
                    .ThenInclude(p => p!.Category)
                .Where(c => c.SessionId == sessionId || (userId != null && c.UserId == userId))
                .ToListAsync();
        }

        private void CalculateTotal()
        {
            TotalPrice = CartItems.Sum(c => c.Product != null ? c.Product.Price * c.Quantity : 0);
        }
    }
}

