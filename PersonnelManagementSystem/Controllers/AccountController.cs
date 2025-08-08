using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonnelManagementSystem.Data;
using PersonnelManagementSystem.Models;
using PersonnelManagementSystem.Services;
using System.Security.Claims;

namespace PersonnelManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ReCaptchaValidator _reCaptchaValidator;

        public AccountController(AppDbContext context, ReCaptchaValidator reCaptchaValidator)
        {
            _context = context;
            _reCaptchaValidator = reCaptchaValidator;
        }

        // ------------------- KAYIT OL (GET) -------------------
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View();
        }

        // ------------------- KAYIT OL (POST) -------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(Kullanici model)
        {
            // Tekrar şifre alanını formdan al
            string sifreTekrar = Request.Form["SifreTekrar"];

            // Zorunlu alan kontrolü
            if (string.IsNullOrWhiteSpace(model.KullaniciAdi) || string.IsNullOrWhiteSpace(model.Sifre))
            {
                ViewBag.Hata = "Kullanıcı adı ve şifre zorunludur.";
                return View();
            }

            // Şifreler eşleşiyor mu?
            if (model.Sifre != sifreTekrar)
            {
                ViewBag.Hata = "Şifreler uyuşmuyor.";
                return View();
            }

            // Aynı kullanıcı adı var mı?
            var kullaniciVarMi = _context.Kullanicilar
                                .AsEnumerable() // AsEnumarable ne iş yapar, ToList'ten ne farkı vardır.
                                .Any(k => k.KullaniciAdi == model.KullaniciAdi); // Neden Where değilde Any kullandım


            // Yeni kullanıcı oluştur
            var yeniKullanici = new Kullanici
            {
                KullaniciAdi = model.KullaniciAdi,
                Sifre = model.Sifre,
                Yetki = "kullanici"
            };

            _context.Kullanicilar.Add(yeniKullanici);
            _context.SaveChanges();

            return RedirectToAction("Login", "Account");
        }

        // ------------------- GİRİŞ (GET) -------------------
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View();
        }

        // ------------------- GİRİŞ (POST) -------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(Kullanici model)
        {
            // reCAPTCHA kontrolü
            var recaptchaToken = Request.Form["g-recaptcha-response"];
            var isCaptchaValid = await _reCaptchaValidator.IsCaptchaPassedAsync(recaptchaToken);

            if (!isCaptchaValid)
            {
                ViewBag.Hata = "Lütfen robot olmadığınızı doğrulayın (reCAPTCHA).";
                return View();
            }

            // Kullanıcı kontrolü
            var user = _context.Kullanicilar.FirstOrDefault(u => u.KullaniciAdi == model.KullaniciAdi && u.Sifre == model.Sifre);

            if (user != null)
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.KullaniciAdi),
                    new Claim(ClaimTypes.Role, user.Yetki ?? "kullanici")
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Hata = "Hatalı kullanıcı adı veya şifre.";
            return View();
        }
        //ŞİFRE SIFIRLAMA KISMI
        // Şifre sıfırlama sayfası (GET)
        [HttpGet]
        [AllowAnonymous]
        public IActionResult ResetPassword()
        {
            return View();
        }

        // Şifre sıfırlama işlemi (POST)
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public IActionResult ResetPassword(string kullaniciAdi, string yeniSifre, string yeniSifreTekrar)
        {
            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(yeniSifre))
            {
                ViewBag.Mesaj = "Tüm alanlar zorunludur.";
                return View();
            }

            if (yeniSifre != yeniSifreTekrar)
            {
                ViewBag.Mesaj = "Şifreler uyuşmuyor.";
                return View();
            }

            var kullanici = _context.Kullanicilar.FirstOrDefault(k => k.KullaniciAdi == kullaniciAdi);

            if (kullanici == null)
            {
                ViewBag.Mesaj = "Kullanıcı bulunamadı.";
                return View();
            }

            kullanici.Sifre = yeniSifre;
            _context.SaveChanges();

            ViewBag.Mesaj = "Şifre başarıyla güncellendi. Giriş yapabilirsiniz.";
            return View();
        }



        // ------------------- ÇIKIŞ -------------------
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Account");
        }
    }
}
