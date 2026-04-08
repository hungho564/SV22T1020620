using Newtonsoft.Json;
using SV22T1020620.Models.ShopFix;
using System.Security.Claims;

namespace SV22T1020620.Shop.AppCodes
{
    public static class CartService
    {
        private const string CART_KEY = "CART";


        private static string GetCartKey(HttpContext context)
        {
            var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return "CART_GUEST";

            return $"CART_{userId}";
        }

        public static List<CartItem> GetCart(HttpContext context)
        {
            var key = GetCartKey(context);

            var data = context.Session.GetString(key);

            if (string.IsNullOrEmpty(data))
                return new List<CartItem>();

            return JsonConvert.DeserializeObject<List<CartItem>>(data);
        }

        public static void SaveCart(HttpContext context, List<CartItem> cart)
        {
            var key = GetCartKey(context);

            context.Session.SetString(key, JsonConvert.SerializeObject(cart));
        }

        public static void Add(HttpContext context, CartItem item)
        {
            var cart = GetCart(context);

            var exist = cart.FirstOrDefault(x => x.ProductID == item.ProductID);
            if (exist != null)
            {
                exist.Quantity += item.Quantity;
            }
            else
            {
                cart.Add(item);
            }

            SaveCart(context, cart);
        }




        public static void Increase(HttpContext context, int productId)
        {
            var cart = GetCart(context);
            var item = cart.FirstOrDefault(x => x.ProductID == productId);
            if (item != null)
                item.Quantity++;

            SaveCart(context, cart);
        }

        public static void Decrease(HttpContext context, int productId)
        {
            var cart = GetCart(context);
            var item = cart.FirstOrDefault(x => x.ProductID == productId);
            if (item != null)
            {
                item.Quantity--;
                if (item.Quantity <= 0)
                    cart.Remove(item);
            }

            SaveCart(context, cart);
        }

        public static void Remove(HttpContext context, int productId)
        {
            var cart = GetCart(context);
            var item = cart.FirstOrDefault(x => x.ProductID == productId);
            if (item != null)
                cart.Remove(item);

            SaveCart(context, cart);
        }


        public static void Clear(HttpContext context)
        {
            var key = GetCartKey(context);
            context.Session.Remove(key);
        }

    }
}
