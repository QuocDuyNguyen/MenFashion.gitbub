using System;
using System.Linq;
using System.Web.Mvc;
using MaleFashion.Models;

namespace MaleFashion.Controllers
{
    public class AccountController : Controller
    {
        private malefashionEntities db = new malefashionEntities();

        // GET: Account/Login
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra database (Lưu ý: Thực tế nên mã hóa mật khẩu, ở đây so sánh trực tiếp để demo)
                var user = db.USERS.FirstOrDefault(u => u.EMAIL == model.Email && u.PASSWORD == model.Password);

                if (user != null)
                {
                    // Đăng nhập thành công -> Lưu vào Session
                    Session["User"] = user;
                    Session["UserId"] = user.USER_ID;
                    Session["UserName"] = user.FIRST_NAME + " " + user.LAST_NAME;

                    // Nếu có trang trước đó cần quay lại (ví dụ đang thanh toán dở)
                    if (!string.IsNullOrEmpty(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
                }
            }
            return View(model);
        }

        // GET: Account/Register
        public ActionResult Register()
        {
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var exists = db.USERS.Any(u => u.EMAIL == model.Email);
                if (exists)
                {
                    ModelState.AddModelError("", "Email này đã được sử dụng.");
                    return View(model);
                }

                var user = new USERS
                {
                    FIRST_NAME = model.FirstName,
                    LAST_NAME = model.LastName,
                    EMAIL = model.Email,
                    PHONE = model.Phone,
                    PASSWORD = model.Password, // Nên mã hóa MD5/SHA256 trước khi lưu
                    ROLE = "customer",
                    STATUS = "Active",
                    CREATED_AT = DateTime.Now
                };

                db.USERS.Add(user);
                db.SaveChanges();

                TempData["Message"] = "Đăng ký thành công! Vui lòng đăng nhập.";
                return RedirectToAction("Login");
            }
            return View(model);
        }

        // Đăng xuất
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}