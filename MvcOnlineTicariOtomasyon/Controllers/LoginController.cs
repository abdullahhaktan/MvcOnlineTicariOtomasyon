using MvcOnlineTicariOtomasyon.Models.Sınıflar;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    [AllowAnonymous] // Bu kontrolere herkesin erişmesine izin ver
    public class LoginController : Controller
    {
        // Veritabanı bağlantısını temsil eden context nesnesi
        Context c = new Context();

        // Giriş sayfası
        public ActionResult Index(string message)
        {
            // Mesaj parametresi boş değilse
            if (!string.IsNullOrEmpty(message))
            {
                // Yetkisiz erişim durumu için hata mesajı ayarla
                if (message == "notauthorized")
                {
                    ViewBag.ErrorMessage = "Lütfen giriş yapınız - yetkiniz olmayan bir işlem gerçekleştirdiniz...";
                }
            }
            return View(); // Giriş görünümünü döner
        }

        // Cari kaydı için GET isteği
        [HttpGet]
        public PartialViewResult Partial1()
        {
            return PartialView(); // Cari kayıt formunu döner
        }

        // Cari kaydı için POST isteği
        [HttpPost]
        public PartialViewResult Partial1(Cariler p)
        {
            c.Carilers.Add(p); // Cari kaydını veritabanına ekle
            c.SaveChanges(); // Değişiklikleri kaydet
            return PartialView(); // Formu döner
        }

        // Şifre değiştirme formu için GET isteği
        [HttpGet]
        public PartialViewResult Partial2()
        {
            return PartialView(); // Şifre değiştirme formunu döner
        }

        // Şifre değiştirme işlemi için POST isteği
        [HttpPost]
        public PartialViewResult Partial2(string eskiSifre, string yeniSifre, string yeniSifre1)
        {
            // Yeni şifreler eşleşiyorsa
            if (yeniSifre == yeniSifre1)
            {
                // Eski şifreyi kontrol et
                var cari = c.Carilers.FirstOrDefault(x => x.sifre == eskiSifre);
                if (cari != null) // Eski şifre doğruysa
                {
                    cari.sifre = yeniSifre; // Yeni şifreyi güncelle
                    c.SaveChanges(); // Değişiklikleri kaydet

                    // Başarı mesajı
                    TempData["SessionMessage"] = "Şifreniz başarıyla değiştirildi...";
                }
                else
                {
                    // Hata mesajı
                    TempData["SessionMessage"] = "Eski şifreniz hatalı...";
                }
                return PartialView("Partial2"); // Formu döner
            }
            else
            {
                // Hata mesajı
                TempData["SessionMessage"] = "Yeni şifreler uyuşmuyor...";
                return PartialView("Partial2"); // Formu döner
            }
        }

        // Cari giriş sayfası için GET isteği
        [HttpGet]
        public ActionResult CariLogin1()
        {
            return View(); // Cari giriş formunu döner
        }

        // Cari giriş işlemi için POST isteği
        [HttpPost]
        public ActionResult CariLogin1(Cariler p)
        {
            // Giriş bilgilerini kontrol et
            var bilgiler = c.Carilers.FirstOrDefault(x => x.mail == p.mail && x.sifre == p.sifre);
            if (bilgiler != null) // Bilgiler doğruysa
            {
                FormsAuthentication.SetAuthCookie(bilgiler.mail, false); // Oturum aç
                Session["CariMail"] = bilgiler.mail.ToString(); // Oturum bilgilerini sakla
                return RedirectToAction("Index", "CariPanel"); // Cari panel sayfasına yönlendir
            }
            else
            {
                // Yanlışsa, giriş sayfasına yönlendir
                return RedirectToAction("Index", "Login");
            }
        }

        // Admin giriş sayfası için GET isteği
        [HttpGet]
        public ActionResult AdminLogin()
        {
            return View(); // Admin giriş formunu döner
        }

        // Admin giriş işlemi için POST isteği
        [HttpPost]
        public ActionResult AdminLogin(Admin p)
        {
            // Giriş bilgilerini kontrol et
            var bilgiler = c.Admins.FirstOrDefault(x => x.kullaniciAd == p.kullaniciAd && x.sifre == p.sifre);
            if (bilgiler != null) // Bilgiler doğruysa
            {
                FormsAuthentication.SetAuthCookie(bilgiler.kullaniciAd, false); // Oturum aç
                Session["KulaniciAd"] = bilgiler.kullaniciAd.ToString(); // Oturum bilgilerini sakla
                return RedirectToAction("Index", "Kategori"); // Kategori sayfasına yönlendir
            }
            else
            {
                // Yanlışsa, giriş sayfasına yönlendir
                return RedirectToAction("Index", "Login");
            }
        }
    }
}
