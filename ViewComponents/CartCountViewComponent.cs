using Microsoft.AspNetCore.Mvc;
using ShoppingCartApp.Models;
using Microsoft.EntityFrameworkCore;

namespace ShoppingCartApp.ViewComponents
{
    public class CartCountViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CartCountViewComponent(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var sessionId = _httpContextAccessor.HttpContext.Session.GetString("SessionId");
            if (string.IsNullOrEmpty(sessionId))
            {
                return View(model: 0);
            }

            var count = await _context.CartItems
                .Where(ci => ci.SessionId == sessionId)
                .SumAsync(ci => ci.Quantity);

            return View(model: count);
        }
    }
}