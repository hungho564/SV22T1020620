using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SV22T1020620.Admin;
using SV22T1020620.DataLayers.Interfaces;
using System.Threading.Tasks;

namespace SV22T1020620.Admin.Controllers
{
    //các chức năng liên quan đến tài khoản
    [Authorize]
    public class AccountController : Controller
    {

        private readonly IUserAccountRepository _userAccountRepository;


        public AccountController(IUserAccountRepository userAccountRepository)
        {
            _userAccountRepository = userAccountRepository;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(string username, string password)
        {
            ViewBag.UserName = username;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                ModelState.AddModelError("Error", "Nhập tên và mật khẩu");
                return View();
            }

            string hashedPassword = CryptHelper.HashMD5(password);

            //TODO: Lấy thông tin tài khoản dựa vào tên đăng nhập và mật khẩu, ví dụ:
            var userAccount = await _userAccountRepository.AuthorizeAsync(username, hashedPassword);

            // THÊM CHECK NULL (tránh crash)
            if (userAccount == null)
            {
                ModelState.AddModelError("Error", "Sai tài khoản hoặc mật khẩu");
                return View();
            }

            //Thông tin đăng nhập hợp lệ:

            //Chuẩn bị thông tin mà sẽ ghi lên "giấy chứng nhận"
            var userData = new WebUserData()
            {
                UserId = userAccount.UserId,
                UserName = userAccount.UserName,
                DisplayName = userAccount.DisplayName,
                Email = userAccount.Email,
                Photo = userAccount.Photo,
                Roles = userAccount.RoleNames.Split(',').ToList()
            };

            //Tạo ra giất chứng nhận (ClaimPrincipal)
            var principal = userData.CreatePrincipal();

            //trao giấy chứng nhận cho phía client
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

            return RedirectToAction("Index", "Home");
        }

        /// <summary>
        /// Đăng xuất
        /// </summary>
        /// <returns></returns>
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync();
            return RedirectToAction("Login");
        }

        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(string oldPassword, string newPassword, string confirmPassword)
        {
            // lấy username đang login
            var userName = User.FindFirst("Email")?.Value;

            // validate
            if (string.IsNullOrWhiteSpace(oldPassword))
                ModelState.AddModelError("oldPassword", "Chưa nhập mật khẩu cũ");

            if (string.IsNullOrWhiteSpace(newPassword))
                ModelState.AddModelError("newPassword", "Chưa nhập mật khẩu mới");

            if (newPassword != confirmPassword)
                ModelState.AddModelError("confirmPassword", "Mật khẩu xác nhận không đúng");

            if (!ModelState.IsValid)
                return View();

            // hash mật khẩu
            string oldHash = CryptHelper.HashMD5(oldPassword);
            string newHash = CryptHelper.HashMD5(newPassword);

            // kiểm tra mật khẩu cũ đúng không
            var user = await _userAccountRepository.AuthorizeAsync(userName, oldHash);

            if (user == null)
            {
                ModelState.AddModelError("oldPassword", "Mật khẩu cũ không đúng");
                return View();
            }

            // đổi mật khẩu
            var result = await _userAccountRepository.ChangePasswordAsync(userName, newHash);

            if (!result)
            {
                ModelState.AddModelError("", "Đổi mật khẩu thất bại");
                return View();
            }

            // thành công
            TempData["Success"] = "Đổi mật khẩu thành công!";
            return RedirectToAction("ChangePassword");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}