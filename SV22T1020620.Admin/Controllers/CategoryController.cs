using Microsoft.AspNetCore.Mvc;
using SV22T1020620.BusinessLayers;
using SV22T1020620.Models.Common;
using SV22T1020620.Models.Catalog;
using Microsoft.AspNetCore.Authorization;

namespace SV22T1020620.Admin.Controllers
{
    /// <summary>
    /// Các chức năng liên quan đến loại hàng
    /// </summary>
    [Authorize]   
   
    public class CategoryController : Controller
    {
        private const string CATEGORY_SEARCH = "CategorySearchInput";

        // ================== INDEX ==================
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(CATEGORY_SEARCH);

            if (input == null)
                input = new PaginationSearchInput()
                {
                    Page = 1,
                    PageSize = ApplicationContext.PageSize,
                    SearchValue = ""
                };

            return View(input);
        }

        // ================== SEARCH ==================
        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
            var result = await CatalogDataService.ListCategoriesAsync(input);
            ApplicationContext.SetSessionData(CATEGORY_SEARCH, input);
            return View(result);
        }

        // ================== CREATE ==================
        public IActionResult Create()
        {
            ViewBag.Title = "Thêm loại hàng";

            var model = new Category()
            {
                CategoryID = 0
            };

            return View("Edit", model);
        }

        // ================== EDIT ==================
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin loại hàng";

            var model = await CatalogDataService.GetCategoryAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            return View(model);
        }

        // ================== SAVE ==================
        [HttpPost]
        public async Task<IActionResult> SaveData(Category data)
        {
            try
            {
                ViewBag.Title = data.CategoryID == 0
                    ? "Thêm loại hàng"
                    : "Cập nhật thông tin loại hàng";

                // ===== VALIDATE =====
                if (string.IsNullOrWhiteSpace(data.CategoryName))
                    ModelState.AddModelError(nameof(data.CategoryName), "Vui lòng nhập tên loại hàng");

                if (!ModelState.IsValid)
                    return View("Edit", data);

                // ===== SAVE =====
                if (data.CategoryID == 0)
                {
                    await CatalogDataService.AddCategoryAsync(data);
                }
                else
                {
                    await CatalogDataService.UpdateCategoryAsync(data);
                }

                return RedirectToAction("Index");
            }
            catch
            {
                ModelState.AddModelError("", "Hệ thống đang bận, vui lòng thử lại sau");
                return View("Edit", data);
            }
        }

        // ================== DELETE ==================
        public async Task<IActionResult> Delete(int id)
        {
            if (Request.Method == "POST")
            {
                bool result = await CatalogDataService.DeleteCategoryAsync(id);

                if (!result)
                {
                    ModelState.AddModelError("", "Không thể xóa loại hàng vì đang được sử dụng");

                    var model = await CatalogDataService.GetCategoryAsync(id);
                    ViewBag.CanDelete = false;
                    return View(model);
                }

                return RedirectToAction("Index");
            }

            // GET
            var category = await CatalogDataService.GetCategoryAsync(id);
            if (category == null)
                return RedirectToAction("Index");

            ViewBag.CanDelete = !await CatalogDataService.IsUsedCategoryAsync(id);

            return View(category);
        }
    }
}