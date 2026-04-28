using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
// Thêm thư viện Models của bạn vào đây (Ví dụ: using WebBanCafe.Models;)

namespace WebBanCafe.Controllers
{
	public class AccountController : Controller
	{
		// Khởi tạo Database Context (Thay 'QuanCafeEntities' bằng tên Context của bạn)
		// QuanCafeEntities db = new QuanCafeEntities();

		// ==========================================
		// 1. XỬ LÝ ĐĂNG NHẬP
		// ==========================================

		// GET: Hiển thị form đăng nhập
		[HttpGet]
		public ActionResult Login()
		{
			return View();
		}

		// POST: Nhận dữ liệu từ form đăng nhập
		[HttpPost]
		public ActionResult Login(string email, string password)
		{
			// Kiểm tra dữ liệu đầu vào
			if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
			{
				ViewBag.Error = "Vui lòng nhập đầy đủ email và mật khẩu!";
				return View();
			}

			// TODO: Mở comment đoạn dưới nếu đã kết nối Entity Framework
			/*
            var user = db.TaiKhoan.SingleOrDefault(x => x.Email == email && x.MatKhau == password);
            if (user != null)
            {
                // Lưu session khi đăng nhập thành công
                Session["UserEmail"] = user.Email;
                Session["UserName"] = user.HoTen;
                
                // Chuyển hướng về trang chủ
                return RedirectToAction("Index", "Home");
            }
            else
            {
                ViewBag.Error = "Email hoặc mật khẩu không chính xác!";
                return View();
            }
            */

			// Code test tạm thời khi chưa kết nối DB
			if (email == "admin@abc.com" && password == "123456")
			{
				Session["UserName"] = "Admin ABC";
				return RedirectToAction("Index", "Home");
			}

			ViewBag.Error = "Email hoặc mật khẩu không chính xác (Test: admin@abc.com / 123456)";
			return View();
		}

		// ==========================================
		// 2. XỬ LÝ ĐĂNG KÝ
		// ==========================================

		// GET: Hiển thị form đăng ký
		[HttpGet]
		public ActionResult Register()
		{
			return View();
		}

		// POST: Nhận dữ liệu từ form đăng ký
		[HttpPost]
		public ActionResult Register(string fullname, string email, string password, string confirm_password)
		{
			// Kiểm tra mật khẩu xác nhận
			if (password != confirm_password)
			{
				ViewBag.Error = "Mật khẩu xác nhận không trùng khớp!";
				return View();
			}

			// TODO: Mở comment đoạn dưới nếu đã kết nối Entity Framework
			/*
            // Kiểm tra xem email đã tồn tại chưa
            var checkEmail = db.TaiKhoan.SingleOrDefault(x => x.Email == email);
            if (checkEmail != null)
            {
                ViewBag.Error = "Email này đã được sử dụng!";
                return View();
            }

            // Tạo tài khoản mới
            TaiKhoan tk = new TaiKhoan();
            tk.HoTen = fullname;
            tk.Email = email;
            tk.MatKhau = password; // Nên mã hóa trước khi lưu
            tk.Quyen = 0; // Mặc định là khách hàng

            db.TaiKhoan.Add(tk);
            db.SaveChanges();

            // Đăng ký thành công, chuyển tới trang đăng nhập
            return RedirectToAction("Login", "Account");
            */

			// Nếu chưa có DB, tạm thời trả về trang đăng nhập luôn
			return RedirectToAction("Login", "Account");
		}

		// ==========================================
		// 3. XỬ LÝ ĐĂNG XUẤT
		// ==========================================
		public ActionResult Logout()
		{
			// Xóa session
			Session.Clear();
			return RedirectToAction("Index", "Home");
		}
	}
}