using Microsoft.AspNetCore.Mvc;
using SportsStoreApp.Models;

namespace SportsStoreApp.Components
{
    public class CartSummaryViewComponent : ViewComponent
    {
        private Cart cart;

        public CartSummaryViewComponent(Cart cartService)
        {
            cart = cartService;
        }

        public IViewComponentResult Invoke() => View(cart);
    }
}