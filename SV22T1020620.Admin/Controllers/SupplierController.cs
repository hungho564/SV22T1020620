using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020620.BusinessLayers;
using SV22T1020620.Models.Common;
using SV22T1020620.Models.Partner;

namespace SV22T1020620.Admin.Controllers
{
    /// <summary>
    /// Các chức năng liên quan đến nhà cung cấp
    /// </summary>
    [Authorize]
    public class SupplierController : Controller
    {
        /// <summary>
        /// tên biến lưu điều kiện tìm kiếm trong session
        /// </summary>
        private const string SUPPLIER_SEARCH = "SupplierSearchInput";

        // ================== DANH SÁCH ==================
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(SUPPLIER_SEARCH);

            if (input == null)
                input = new PaginationSearchInput()
                {
                    Page = 1,
                    PageSize = ApplicationContext.PageSize,
                    SearchValue = ""
                };

            return View(input);
        }

        public async Task<IActionResult> Search(PaginationSearchInput input)
        {
            var result = await PartnerDataService.ListSuppliersAsync(input);
            ApplicationContext.SetSessionData(SUPPLIER_SEARCH, input);
            return View(result);
        }

        // ================== CREATE ==================
        public IActionResult Create()
        {
            ViewBag.Title = "Bổ sung nhà cung cấp";

            var model = new Supplier()
            {
                SupplierID = 0
            };

            return View("Edit", model);
        }

        // ================== EDIT ==================
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin nhà cung cấp";

            var model = await PartnerDataService.GetSupplierAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            return View(model);
        }

        // ================== SAVE ==================
        [HttpPost]
        public async Task<IActionResult> SaveData(Supplier data)
        {
            try
            {
                ViewBag.Title = data.SupplierID == 0
                    ? "Bổ sung nhà cung cấp"
                    : "Cập nhật thông tin nhà cung cấp";

                // ===== VALIDATE =====
                if (string.IsNullOrWhiteSpace(data.SupplierName))
                    ModelState.AddModelError(nameof(data.SupplierName), "Vui lòng nhập tên nhà cung cấp");

                if (string.IsNullOrWhiteSpace(data.Email))
                    ModelState.AddModelError(nameof(data.Email), "Email không được để trống");
                //else if (!await PartnerDataService.ValidateSupplierEmailAsync(data.Email, data.SupplierID))
                //    ModelState.AddModelError(nameof(data.Email), "Email đã được sử dụng");

                if (string.IsNullOrEmpty(data.Province))
                    ModelState.AddModelError(nameof(data.Province), "Vui lòng chọn tỉnh/thành");

                if (!ModelState.IsValid)
                    return View("Edit", data);

                // ===== CHUẨN HÓA =====
                if (string.IsNullOrWhiteSpace(data.ContactName))
                    data.ContactName = data.SupplierName;

                if (string.IsNullOrEmpty(data.Phone))
                    data.Phone = "";

                if (string.IsNullOrEmpty(data.Address))
                    data.Address = "";

                // ===== SAVE =====
                if (data.SupplierID == 0)
                {
                    await PartnerDataService.AddSupplierAsync(data);
                }
                else
                {
                    await PartnerDataService.UpdateSupplierAsync(data);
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
                bool result = await PartnerDataService.DeleteSupplierAsync(id);

                if (!result)
                {
                    ModelState.AddModelError("", "Không thể xóa nhà cung cấp vì đang được sử dụng");

                    var model = await PartnerDataService.GetSupplierAsync(id);
                    ViewBag.CanDelete = false;
                    return View(model);
                }

                return RedirectToAction("Index");
            }

            // GET
            var supplier = await PartnerDataService.GetSupplierAsync(id);
            if (supplier == null)
                return RedirectToAction("Index");

            ViewBag.CanDelete = !await PartnerDataService.IsUsedSupplierAsync(id);

            return View(supplier);
        }
    }
}