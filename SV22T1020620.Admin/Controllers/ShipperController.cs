using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020620.BusinessLayers;
using SV22T1020620.Models.Common;
using SV22T1020620.Models.Partner;

namespace SV22T1020620.Admin.Controllers
{
    /// <summary>
    /// các chức năng liên quan đến người giao hàng
    /// </summary>
    [Authorize]
    public class ShipperController : Controller
    {
        private const string SHIPPER_SEARCH = "ShipperSearchInput";

        // ================== INDEX ==================
        public IActionResult Index()
        {
            var input = ApplicationContext.GetSessionData<PaginationSearchInput>(SHIPPER_SEARCH);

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
            var result = await PartnerDataService.ListShippersAsync(input);
            ApplicationContext.SetSessionData(SHIPPER_SEARCH, input);
            return View(result);
        }

        // ================== CREATE ==================
        public IActionResult Create()
        {
            ViewBag.Title = "Thêm người giao hàng";

            var model = new Shipper()
            {
                ShipperID = 0
            };

            return View("Edit", model);
        }

        // ================== EDIT ==================
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Title = "Cập nhật thông tin người giao hàng";

            var model = await PartnerDataService.GetShipperAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            return View(model);
        }

        // ================== SAVE ==================
        [HttpPost]
        public async Task<IActionResult> SaveData(Shipper data)
        {
            try
            {
                ViewBag.Title = data.ShipperID == 0
                    ? "Thêm người giao hàng"
                    : "Cập nhật thông tin người giao hàng";

                // ===== VALIDATE =====
                if (string.IsNullOrWhiteSpace(data.ShipperName))
                    ModelState.AddModelError(nameof(data.ShipperName), "Vui lòng nhập tên người giao hàng");

                if (string.IsNullOrWhiteSpace(data.Phone))
                    ModelState.AddModelError(nameof(data.Phone), "Vui lòng nhập số điện thoại");

                if (!ModelState.IsValid)
                    return View("Edit", data);

                // ===== SAVE =====
                if (data.ShipperID == 0)
                {
                    await PartnerDataService.AddShipperAsync(data);
                }
                else
                {
                    await PartnerDataService.UpdateShipperAsync(data);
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
                bool result = await PartnerDataService.DeleteShipperAsync(id);

                if (!result)
                {
                    ModelState.AddModelError("", "Không thể xóa người giao hàng vì đang được sử dụng");

                    var model = await PartnerDataService.GetShipperAsync(id);
                    ViewBag.CanDelete = false;
                    return View(model);
                }

                return RedirectToAction("Index");
            }

            // GET
            var shipper = await PartnerDataService.GetShipperAsync(id);
            if (shipper == null)
                return RedirectToAction("Index");

            ViewBag.CanDelete = !await PartnerDataService.IsUsedShipperAsync(id);

            return View(shipper);
        }
    }
}