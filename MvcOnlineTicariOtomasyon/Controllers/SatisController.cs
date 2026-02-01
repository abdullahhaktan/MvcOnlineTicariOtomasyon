using MvcOnlineTicariOtomasyon.Models.Sınıflar; // Model sınıfları için kütüphane
using System; // Temel sistem kütüphaneleri
using System.Collections.Generic; // Koleksiyonlar için kütüphane
using System.Linq; // LINQ sorgulamaları için kütüphane
using System.Web.Mvc; // MVC için kütüphane
using System.Web.UI.WebControls; // Web kontrolleri için kütüphane (şu an kullanılmıyor)

namespace MvcOnlineTicariOtomasyon.Controllers
{
    [Authorize] // Bu controller için kullanıcı kimlik doğrulaması gerektirir
    public class SatisController : Controller
    {
        // Veritabanı bağlantısı için context nesnesi
        Context c = new Context();

        // GET: Satış işlemlerini gösteren ana sayfa
        public ActionResult Index()
        {
            // Tüm satış hareketlerini al ve view'a gönder
            var degerler = c.SatisHarekets.ToList();
            return View(degerler);
        }

        // Yeni satış eklemek için GET isteği
        [HttpGet]
        public ActionResult YeniSatis()
        {
            // Ürünleri dropdown listesine eklemek için SelectListItem kullanılıyor
            List<SelectListItem> deger1 = (from x in c.Uruns.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.ad, // Ürün adı
                                               Value = x.id.ToString() // Ürün ID'si
                                           }).ToList();
            ViewBag.dgr1 = deger1; // Ürün dropdown listesi

            // Cari (müşteri) bilgilerini dropdown listesine ekle
            List<SelectListItem> deger2 = (from x in c.Carilers.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.ad + " " + x.soyad, // Cari adı ve soyadı
                                               Value = x.id.ToString() // Cari ID'si
                                           }).ToList();
            ViewBag.dgr2 = deger2; // Cari dropdown listesi

            // Personel bilgilerini dropdown listesine ekle
            List<SelectListItem> deger3 = (from x in c.Personels.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.ad + " " + x.soyad, // Personel adı ve soyadı
                                               Value = x.id.ToString() // Personel ID'si
                                           }).ToList();
            ViewBag.dgr3 = deger3; // Personel dropdown listesi

            return View(); // Yeni satış ekleme formunu göster
        }

        // Yeni satış eklemek için POST isteği
        [HttpPost]
        public ActionResult YeniSatis(SatisHareket s)
        {
            // Satış tarihini güncelle
            s.tarih = DateTime.Parse(DateTime.Now.ToShortDateString());
            // Satış hareketini veritabanına ekle
            c.SatisHarekets.Add(s);
            c.SaveChanges(); // Değişiklikleri kaydet

            return RedirectToAction("Index"); // Ana sayfaya yönlendir
        }

        // Belirli bir satış bilgisini getirmek için
        public ActionResult SatisGetir(int id)
        {
            // Belirli bir satış hareketini bul
            var deger = c.SatisHarekets.Find(id);

            // Ürünleri dropdown listesine ekle
            List<SelectListItem> deger1 = (from x in c.Uruns.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.ad, // Ürün adı
                                               Value = x.id.ToString() // Ürün ID'si
                                           }).ToList();
            ViewBag.dgr1 = deger1;

            // Cari bilgilerini dropdown listesine ekle
            List<SelectListItem> deger2 = (from x in c.Carilers.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.ad + " " + x.soyad, // Cari adı ve soyadı
                                               Value = x.id.ToString() // Cari ID'si
                                           }).ToList();
            ViewBag.dgr2 = deger2;

            // Personel bilgilerini dropdown listesine ekle
            List<SelectListItem> deger3 = (from x in c.Personels.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.ad + " " + x.soyad, // Personel adı ve soyadı
                                               Value = x.id.ToString() // Personel ID'si
                                           }).ToList();
            ViewBag.dgr3 = deger3;

            return View(deger); // Belirli bir satış bilgisini göster
        }

        // Satışı güncelleme işlemi
        public ActionResult SatisGuncelle(SatisHareket s)
        {
            if (!ModelState.IsValid) // Model doğrulaması
            {
                return View("SatisGetir"); // Hata varsa, SatisGetir sayfasına geri dön
            }
            // Satış hareketini bul
            var deger = c.SatisHarekets.Find(s.satisId);

            // Güncellenen değerleri ata
            deger.tarih = s.tarih;
            deger.adet = s.adet;
            deger.fiyat = s.fiyat;
            deger.toplamTutar = s.toplamTutar;
            deger.satisId = s.satisId;
            deger.cariId = s.cariId;
            deger.personelId = s.personelId;

            c.SaveChanges(); // Değişiklikleri kaydet

            return RedirectToAction("Index"); // Ana sayfaya yönlendir
        }

        // Belirli bir satışın detaylarını göster
        public ActionResult SatisDetay(int id)
        {
            // Belirli bir satış hareketinin detaylarını al
            var degerler = c.SatisHarekets.Where(x => x.satisId == id).ToList();
            return View(degerler); // Detayları göster
        }
    }
}
