using MvcOnlineTicariOtomasyon.Models.Sınıflar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace MvcOnlineTicariOtomasyon.Controllers
{
    [Authorize] // Kullanıcı doğrulaması gerektirir
    public class KargoController : Controller
    {
        // Veritabanı bağlantısını temsil eden context nesnesi
        Context c = new Context();

        // Kargo detayları ana sayfası
        public ActionResult Index(string p)
        {
            // Tüm kargo detaylarını al
            var k = from x in c.KargoDetays select x;

            // Eğer arama parametresi varsa, filtrele
            if (!string.IsNullOrEmpty(p))
            {
                k = k.Where(y => y.takipKodu.Contains(p));
            }

            return View(k.ToList()); // Sonuçları döner
        }

        // Yeni kargo ekleme sayfası için GET isteği
        [HttpGet]
        public ActionResult YeniKargo()
        {
            // ModelState geçerli değilse, Index sayfasına dön
            if (!ModelState.IsValid)
            {
                return View("Index");
            }

            // Rastgele takip kodu oluştur
            Random rnd = new Random();
            string[] karakterler = { "A", "B", "C", "D", "E", "F", "G", "H", "K" };
            int k1 = rnd.Next(0, karakterler.Length);
            int k2 = rnd.Next(0, karakterler.Length);
            int k3 = rnd.Next(0, karakterler.Length);
            int s1 = rnd.Next(100, 1000);
            int s2 = rnd.Next(10, 99);
            int s3 = rnd.Next(10, 99);

            string kod = s1 + karakterler[k1] + s2 + karakterler[k2] + s3 + karakterler[k3];
            ViewBag.takipKod = kod; // Oluşturulan kodu ViewBag'e ata

            // Personel listesini al
            List<SelectListItem> deger1 = (from x in c.Personels.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.ad,
                                               Value = x.id.ToString()
                                           }).ToList();

            ViewBag.deger1 = deger1; // Personel listesini ViewBag'e ata

            return View(); // Yeni kargo ekleme sayfasını döner
        }

        // Yeni kargo ekleme işlemi için POST isteği
        [HttpPost]
        public ActionResult YeniKargo(KargoDetay d)
        {
            c.KargoDetays.Add(d); // Yeni kargo detayını ekle
            c.SaveChanges(); // Değişiklikleri kaydet
            return RedirectToAction("Index"); // Ana sayfaya yönlendir
        }

        // Kargo takibi sayfası
        public ActionResult KargoTakip(string id)
        {
            var degerler = c.KargoTakips.Where(x => x.takipKodu == id).ToList(); // Takip koduna göre kargo takibi al
            var kargoDetayId = c.KargoDetays.Where(x => x.takipKodu == id).Select(x => x.kargoDetayId).FirstOrDefault(); // Kargo detay ID'sini al
            var tarihZaman = c.KargoDetays.Where(x => x.takipKodu == id).Select(x => x.tarih).FirstOrDefault(); // Tarih bilgisini al
            ViewBag.id = kargoDetayId; // ID'yi ViewBag'e ata
            ViewBag.tarihZaman = tarihZaman; // Tarih bilgisini ViewBag'e ata
            return View(degerler); // Kargo takip sayfasını döner
        }

        // Kargo detay girişi için GET isteği
        [HttpGet]
        public ActionResult KargoDetayGir(int id, DateTime tarihZaman)
        {
            ViewBag.tarihZaman = tarihZaman; // Tarih bilgisini ViewBag'e ata
            ViewBag.id = id; // ID'yi ViewBag'e ata
            return View(); // Kargo detay giriş sayfasını döner
        }

        // Kargo detay girişi için POST isteği
        [HttpPost]
        public ActionResult KargoDetayGir(KargoTakip k)
        {
            c.KargoTakips.Add(k); // Kargo takip bilgilerini ekle
            c.SaveChanges(); // Değişiklikleri kaydet
            return RedirectToAction("Index"); // Ana sayfaya yönlendir
        }
    }
}
