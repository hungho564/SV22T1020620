using Microsoft.AspNetCore.Mvc;
using SV22T1020620.BusinessLayers;
using SV22T1020620.Models.Sales;
using SV22T1020620.Models.ShopFix;
using SV22T1020620.Shop.AppCodes;
using System.Security.Claims;

namespace SV22T1020620.Shop.Controllers
{
    public class OrderController : Controller
    {
        // FORM
        public IActionResult Create()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var cart = CartService.GetCart(HttpContext);

            if (!cart.Any())
                return RedirectToAction("Index", "Cart");

            ViewBag.Cart = cart; // 🔥 QUAN TRỌNG

            return View();
        }

        // SUBMIT
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrderInput model)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var cart = CartService.GetCart(HttpContext);

            if (!cart.Any())
            {
                ModelState.AddModelError("", "Giỏ hàng trống");
                return View(model);
            }

            if (!ModelState.IsValid)
                return View(model);

            int customerId = int.Parse(userId);

            // ✅ TẠO ORDER
            var order = new Order()
            {
                CustomerID = customerId,
                DeliveryProvince = model.DeliveryProvince,
                DeliveryAddress = model.DeliveryAddress
            };

            int orderId = await SalesDataService.AddOrderAsync(order);

            // ✅ THÊM CHI TIẾT
            foreach (var item in cart)
            {
                var detail = new OrderDetail()
                {
                    OrderID = orderId,
                    ProductID = item.ProductID,
                    Quantity = item.Quantity,
                    SalePrice = item.Price
                };

                await SalesDataService.AddDetailAsync(detail);
            }

            // ✅ XÓA GIỎ
            CartService.Clear(HttpContext);

            return RedirectToAction("Success", new { id = orderId });
        }

        public IActionResult Success(int id)
        {
            ViewBag.OrderID = id;
            return View();
        }


        public async Task<IActionResult> History(int? status)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var input = new OrderSearchInput()
            {
                CustomerID = int.Parse(userId),
                Page = 1,
                PageSize = 20
            };

            var data = await SalesDataService.ListOrdersAsync(input);

            return View(data);
        }


        public async Task<IActionResult> Status()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            var input = new OrderSearchInput()
            {
                CustomerID = int.Parse(userId),
                Page = 1,
                PageSize = 20
            };

            var data = await SalesDataService.ListOrdersAsync(input);

            return View(data);
        }
    }
}