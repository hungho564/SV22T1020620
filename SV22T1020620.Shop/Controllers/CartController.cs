using Microsoft.AspNetCore.Mvc;
using SV22T1020620.BusinessLayers;
using SV22T1020620.Models.ShopFix;
using SV22T1020620.Shop.AppCodes;
using System.Security.Claims;

namespace SV22T1020620.Shop.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var cart = CartService.GetCart(HttpContext);
            return View(cart);
        }


public async Task<IActionResult> Add(int id, int quantity = 1)
{
    var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

    if (string.IsNullOrEmpty(userId))
    {
        return RedirectToAction("Login", "Account", new
        {
            returnUrl = $"/Cart/Add?id={id}&quantity={quantity}"
        });
    }

    var product = await CatalogDataService.GetProductAsync(id);

    if (product == null)
        return RedirectToAction("Index", "Product");

    CartService.Add(HttpContext, new CartItem
    {
        ProductID = product.ProductID,
        ProductName = product.ProductName,
        Photo = product.Photo,
        Price = product.Price,
        Quantity = quantity
    });

    // 👉 sau khi thêm → về trang giỏ hàng
    return RedirectToAction("Index", "Cart");
}

        // Tăng số lượng
        [HttpGet]
        public IActionResult Increase(int id)
        {
            CartService.Increase(HttpContext, id);
            return RedirectToAction("Index");
        }

        // Giảm số lượng
        [HttpGet]
        public IActionResult Decrease(int id)
        {
            CartService.Decrease(HttpContext, id);
            return RedirectToAction("Index");
        }

        // Xóa sản phẩm
        [HttpGet]
        public IActionResult Remove(int id)
        {
            CartService.Remove(HttpContext, id);
            return RedirectToAction("Index");
        }


        [HttpGet]
        public IActionResult Clear()
        {
            CartService.Clear(HttpContext);
            return RedirectToAction("Index");
        }
    }
}
