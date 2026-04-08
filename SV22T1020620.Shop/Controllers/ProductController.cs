using Microsoft.AspNetCore.Mvc;
using SV22T1020620.BusinessLayers;
using SV22T1020620.Models.Catalog;
using SV22T1020620.Models.Common;
using SV22T1020620.Models.ShopFix;
using SV22T1020620.Shop.AppCodes;
using System.Reflection;

namespace SV22T1020620.Shop.Controllers
{
    public class ProductController : Controller
    {
        /// <summary>
        /// Danh sách sản phẩm + tìm kiếm
        /// </summary>
        public async Task<IActionResult> Index(ProductSearchInput input)
        {
            // nếu chưa có thì set mặc định
            if (input.Page <= 0) input.Page = 1;
            if (input.PageSize <= 0 || input.PageSize > 20)
                input.PageSize = 10;

            var result = await CatalogDataService.ListProductsAsync(input);

            ViewBag.SearchInput = input;

            ViewBag.Categories = CatalogDataService.ListCategoriesAsync(input);


            return View(result);
        }

        /// <summary>
        /// Xem chi tiết sản phẩm
        /// </summary>
        public async Task<IActionResult> Detail(int id)
        {
            var product = await CatalogDataService.GetProductAsync(id);

            if (product == null)
                return NotFound();

            return View(product);
        }
    }
}