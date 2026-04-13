using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using text.Data;
using text.Models;

namespace text.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        // KHAI BÁO DATABASE CONTEXT 
        private readonly ApplicationDbContext _context;

        // Constructor gộp chung tất cả các dịch vụ cần thiết
        public HomeController(
            ILogger<HomeController> logger,
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            ApplicationDbContext context)
        {
            _logger = logger;
            _userManager = userManager;
            _signInManager = signInManager;
            _context = context;
        }

        // ================= TRANG CHỦ & THÔNG TIN =================
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Contact(ContactMessage model)
        {
            if (ModelState.IsValid)
            {
                model.CreatedAt = DateTime.Now;

                _context.ContactMessages.Add(model);
                await _context.SaveChangesAsync();

                TempData["ThongBao"] = "Xin cảm ơn đã gửi yêu cầu, chúng tôi sẽ trả lời bạn bằng Email một cách nhanh nhất!";

                return RedirectToAction("Contact");
            }

            return View(model);
        }

        // ================= DANH SÁCH XE FERRARI =================
        public IActionResult CarDetail(string name, string img)
        {
            ViewBag.CarName = name;
            ViewBag.CarImg = img;
            return View();
        }

        public IActionResult Search(string keyword)
        {
            var cars = new List<dynamic>()
            {
                new {Name="Ferrari 488", Img="A1.jpg"},
                new {Name="Ferrari F8", Img="A5.jpg"},
                new {Name="Ferrari SF90", Img="A3.jpg"},
                new {Name="Ferrari LaFerrari", Img="A6.jpg"},
                new {Name="Ferrari F12berlinetta", Img="A13.jpg"},
                new {Name="Ferrari GTC4Lusso", Img="A9.jpg"},
                new {Name="Ferrari 812 Superfast", Img="A14.jpg"},
                new {Name="Ferrari Portofino", Img="A15.jpg"},
                new {Name="Ferrari Roma", Img="A16.jpg"},
                new {Name="Ferrari F8 Tributo", Img="A5.jpg"},
                new {Name="Ferrari SF90 Spider", Img="A17.jpg"},
                new {Name="Ferrari 458 Italia", Img="A7.jpg" },
                new {Name="Ferrari SF90 XX Stradale", Img="A12.jpg"},
                new {Name="Ferrari F2004",Img="A18.jpg"},
                new {Name="Ferrari SF23",Img="A19.jpg"},
            };

            if (string.IsNullOrEmpty(keyword))
            {
                ViewBag.Keyword = "";
                return View(cars);
            }

            var result = cars
                .Where(c => c.Name.ToLower().Contains(keyword.ToLower()))
                .ToList();

            ViewBag.Keyword = keyword;
            return View(result);
        }

        public IActionResult Road() => View();
        public IActionResult Hybrid() => View();
        public IActionResult F1() => View();

        // ================= LOGIN & REGISTER =================
        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string Email, string Password)
        {
            if (string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(Password))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ Email và Mật khẩu";
                return View();
            }

            var result = await _signInManager.PasswordSignInAsync(Email, Password, false, false);

            if (result.Succeeded)
            {
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Sai tài khoản hoặc mật khẩu";
            return View();
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(string Name, string Email, string Password, string ConfirmPassword)
        {
            if (Password != ConfirmPassword)
            {
                ViewBag.Error = "Mật khẩu không khớp";
                return View();
            }

            var user = new IdentityUser { UserName = Email, Email = Email };
            var result = await _userManager.CreateAsync(user, Password);

            if (result.Succeeded)
            {
                await _signInManager.SignInAsync(user, false);
                // Đăng ký thành công -> Đăng nhập luôn và chuyển về trang chủ
                return RedirectToAction("Index", "Home");
            }
            ViewBag.Error = result.Errors.FirstOrDefault()?.Description;
            return View();
        }

        // ================= CHANGE PASSWORD =================
        [HttpGet]
        public IActionResult ChangePassword() => View();

        [HttpPost]
        public async Task<IActionResult> ChangePassword(string Email, string OldPassword, string NewPassword, string ConfirmPassword)
        {
            if (NewPassword != ConfirmPassword)
            {
                ViewBag.Error = "Mật khẩu mới không khớp";
                return View();
            }

            var user = await _userManager.FindByEmailAsync(Email);
            if (user == null)
            {
                ViewBag.Error = "Email không tồn tại";
                return View();
            }

            var result = await _userManager.ChangePasswordAsync(user, OldPassword, NewPassword);
            if (result.Succeeded)
            {
                ViewBag.Success = "Đổi mật khẩu thành công";
                return RedirectToAction("Login");
            }

            ViewBag.Error = result.Errors.FirstOrDefault()?.Description;
            return View();
        }

        // ================= FORGOT PASSWORD =================
        [HttpGet]
        public IActionResult ForgotPassword() => View("Email");

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                ViewBag.Error = "Vui lòng nhập địa chỉ email.";
                return View("Email");
            }

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                ViewBag.Message = "Nếu email hợp lệ, một đường dẫn đổi mật khẩu đã được gửi đến hộp thư của bạn.";
                return View("Email");
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var resetLink = Url.Action("ResetPassword", "Home", new { email = email, token = token }, Request.Scheme);

            string subject = "Yêu cầu đặt lại mật khẩu";
            string body = $@"
                <div style='font-family: Arial, sans-serif;'>
                    <h3 style='color: #ff3333;'>Xin chào,</h3>
                    <p>Bạn vừa yêu cầu đặt lại mật khẩu cho tài khoản của mình.</p>
                    <a href='{resetLink}' style='background: #ff3333; color: white; padding: 10px; text-decoration: none; border-radius: 5px;'>ĐẶT LẠI MẬT KHẨU</a>
                </div>";

            string errorMessage = SendEmail(email, subject, body);

            if (errorMessage == null)
            {
                ViewBag.Message = "Đường dẫn đổi mật khẩu đã được gửi. Vui lòng kiểm tra hộp thư (cả mục Spam).";
            }
            else
            {
                ViewBag.Error = "Lỗi hệ thống: " + errorMessage;
            }

            return View("Email");
        }

        // ================= CẤU HÌNH GỬI EMAIL GMAIL =================
        private string SendEmail(string toEmail, string subject, string body)
        {
            try
            {
                var smtpClient = new SmtpClient("smtp.gmail.com", 587);
                smtpClient.Credentials = new NetworkCredential("tanloc270103@gmail.com", "apfaguxmfipvgnix");
                smtpClient.EnableSsl = true;

                var mail = new MailMessage("tanloc270103@gmail.com", toEmail);
                mail.Subject = subject;
                mail.Body = body;
                mail.IsBodyHtml = true;

                smtpClient.Send(mail);
                return null;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}