using Microsoft.AspNetCore.Mvc;
using SV22T1020620.BusinessLayers;
using SV22T1020620.Models.Partner;
using SV22T1020620.Models.ShopFix;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace SV22T1020620.Shop.Controllers
{
    public class AccountController : Controller
    {
        private readonly CustomerService _customerService;

        // ✅ DI giống Admin
        public AccountController(CustomerService customerService)
        {
            _customerService = customerService;
        }

        // ================= REGISTER =================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(Customer model)
        {
            // 🔥 1. Check confirm password trước
            if (model.Password != model.ConfirmPassword)
            {
                ModelState.AddModelError("ConfirmPassword", "Mật khẩu xác nhận không khớp");
            }

            // 🔥 2. Validate model
            if (!ModelState.IsValid)
                return View(model);

            // 🔥 3. Gọi service đăng ký
            var result = _customerService.Register(model);

            // 🔥 4. Email đã tồn tại
            if (result == 0)
            {
                ModelState.AddModelError("Email", "Email đã tồn tại");
                return View(model);
            }

            // 🔥 5. Thành công
            return RedirectToAction("Login");
        }

        // ================= LOGIN =================
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginInput input, string returnUrl = "")
        {
            var user = _customerService.Authorize(input.Email, input.Password);

            if (user == null)
            {
                ViewBag.Error = "Sai tài khoản hoặc mật khẩu";
                return View(input);
            }

            // 🔥 CLAIM (giống Admin)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.CustomerID.ToString()),
                new Claim(ClaimTypes.Name, user.CustomerName),
                new Claim(ClaimTypes.Email, user.Email)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            // 🔥 GHI COOKIE
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            if (!string.IsNullOrEmpty(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        // ================= PROFILE =================
        public IActionResult Profile(bool isEdit = false, bool isChangePass = false)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login");

            var customer = _customerService.GetById(int.Parse(userId));

            ViewBag.IsEdit = isEdit;
            ViewBag.IsChangePass = isChangePass;

            return View(customer);
        }

        // ================= UPDATE PROFILE =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateProfile(Customer model)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login");

            model.CustomerID = int.Parse(userId);

            _customerService.Update(model);

            ViewBag.IsEdit = true;
            ViewBag.Message = "Cập nhật thành công";

            return View("Profile", model);
        }

        // ================= CHANGE PASSWORD =================
        [HttpPost]
        public IActionResult ChangePassword(ChangePasswordInput input)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login");

            var customer = _customerService.GetById(int.Parse(userId));

            // ❌ sai mật khẩu cũ
            var checkUser = _customerService.Authorize(customer.Email, input.OldPassword);
            if (checkUser == null)
            {
                ViewBag.Error = "Mật khẩu hiện tại không đúng";
                ViewBag.IsChangePass = true; // 🔥 QUAN TRỌNG
                return View("Profile", customer);
            }

            // ❌ confirm sai
            if (input.NewPassword != input.ConfirmPassword)
            {
                ViewBag.Error = "Xác nhận mật khẩu không khớp";
                ViewBag.IsChangePass = true; // 🔥 QUAN TRỌNG
                return View("Profile", customer);
            }

            // ✅ đổi mật khẩu
            _customerService.ChangePassword(int.Parse(userId), input.NewPassword);

            ViewBag.Message = "Đổi mật khẩu thành công";
            ViewBag.IsChangePass = true; // 🔥 giữ lại form

            return View("Profile", customer);
        }

        // ================= LOGOUT =================
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}