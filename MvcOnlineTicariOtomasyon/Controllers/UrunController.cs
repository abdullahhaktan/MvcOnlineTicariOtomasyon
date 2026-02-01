using MvcOnlineTicariOtomasyon.Models.Sınıflar; // Model sınıflarını içe aktar
using System; // Temel sistem kütüphaneleri
using System.Collections.Generic; // Koleksiyonlar için kütüphane
using System.Linq; // LINQ sorgulamaları için kütüphane
using System.Web.Mvc; // MVC için kütüphane

namespace MvcOnlineTicariOtomasyon.Controllers
{
    [Authorize] // Bu controller için kullanıcı kimlik doğrulaması gerektirir
    public class UrunController : Controller
    {
        // Kategori listesini döndüren fonksiyon
        List<SelectListItem> kategoriFunk()
        {
            // Aktif kategorileri listele
            List<SelectListItem> deger1 = (from x in c.Kategoris.Where(x => x.durum == true).ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.ad, // Kategori adı
                                               Value = x.id.ToString() // Kategori ID'si
                                           }).ToList();
            return deger1; // Kategori listesini döndür
        }

        // Veritabanı bağlamını temsil eden context nesnesi
        Context c = new Context();

        // Ürün listesini döndüren ana sayfa
        public ActionResult Index(string p)
        {
            // Aktif ürünleri sorgula
            var urunler = from x in c.Uruns.Where(x => x.durum == true) select x;

            // Filtreleme işlemi
            if (!string.IsNullOrEmpty(p))
            {
                urunler = urunler.Where(y => y.ad.Contains(p)); // Ürün adı içerenleri filtrele
            }

            // Ürünleri sıralayıp listele
            var siraliUrunler = urunler.OrderBy(x => x.id).ToList();

            return View(siraliUrunler); // Ürün listesini görünüme döndür
        }

        // Yeni ürün ekleme sayfasını döndüren GET metodu
        [HttpGet]
        public ActionResult YeniUrun()
        {
            ViewBag.dgr1 = kategoriFunk(); // Kategori listesini ViewBag'e ata
            return View(); // Yeni ürün ekleme sayfasını döndür
        }

        // Yeni ürün ekleme işlemi
        [HttpPost]
        public ActionResult YeniUrun(Urun p)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.dgr1 = kategoriFunk(); // Hata durumunda kategori listesini yeniden ata
                return View("YeniUrun"); // Formu tekrar göster
            }

            // Ürün geçerli ise ekle
            p.durum = true; // Ürün durumunu aktif yap
            c.Uruns.Add(p); // Ürünü ekle
            c.SaveChanges(); // Değişiklikleri kaydet

            // Başarı mesajını TempData'ya ekle
            TempData["SuccessMessage"] = "Ürün başarıyla eklendi";

            // Index sayfasına yönlendir
            return RedirectToAction("Index");
        }

        // Ürün silme işlemi
        public ActionResult UrunSil(int id)
        {
            var deger = c.Uruns.Find(id); // Ürünü bul
            deger.durum = false; // Ürün durumunu pasif yap
            c.SaveChanges(); // Değişiklikleri kaydet
            return RedirectToAction("Index"); // Index sayfasına yönlendir
        }

        // Ürün detayını getiren sayfa
        public ActionResult UrunGetir(int id)
        {
            ViewBag.dgr1 = kategoriFunk(); // Kategori listesini ata

            var urunDeger = c.Uruns.Find(id); // Ürünü bul
            return View("UrunGetir", urunDeger); // Ürün detay sayfasını döndür
        }

        // Ürün güncelleme işlemi
        [HttpPost]
        public ActionResult UrunGuncelle(Urun p, int urunId)
        {
            if (!ModelState.IsValid)
            {
                return View("UrunGetir", urunId); // Hata varsa ürün detay sayfasını döndür
            }

            TempData["SuccessMessage"] = "Urun basariyla guncellendi"; // Başarı mesajı

            var deger = c.Uruns.Find(urunId); // Güncellenecek ürünü bul
            // Ürün bilgilerini güncelle
            deger.ad = p.ad;
            deger.stok = p.stok;
            deger.alisFiyat = p.alisFiyat;
            deger.satisFiyat = p.satisFiyat;
            deger.gorsel = p.gorsel;
            deger.marka = p.marka;
            deger.kategoriid = p.kategoriid;

            c.SaveChanges(); // Değişiklikleri kaydet
            return RedirectToAction("Index"); // Index sayfasına yönlendir
        }

        // Tüm ürünlerin listesini döndüren metot
        public ActionResult UrunListesi()
        {
            var degerler = c.Uruns.ToList(); // Tüm ürünleri al
            return View(degerler); // Ürün listesini döndür
        }

        // Satış yapma sayfasını döndüren GET metodu
        [HttpGet]
        public ActionResult SatisYap(int id)
        {
            // Personel listesini ata
            List<SelectListItem> deger3 = (from x in c.Personels.ToList()
                                           select new SelectListItem
                                           {
                                               Text = x.ad + " " + x.soyad, // Personel adı ve soyadı
                                               Value = x.id.ToString() // Personel ID'si
                                           }).ToList();
            ViewBag.dgr3 = deger3; // Personel listesini ViewBag'e ata

            var deger1 = c.Uruns.Find(id); // Ürünü bul
            ViewBag.dgr1 = deger1.id; // Ürün ID'sini ata
            ViewBag.dgr2 = deger1.satisFiyat; // Ürün satış fiyatını ata

            return View(); // Satış yapma sayfasını döndür
        }

        // Satış yapma işlemi
        [HttpPost]
        public ActionResult SatisYap(SatisHareket p)
        {
            p.tarih = DateTime.Parse(DateTime.Now.ToShortDateString()); // Satış tarihini ata
            c.SatisHarekets.Add(p); // Satış hareketini ekle
            c.SaveChanges(); // Değişiklikleri kaydet
            return RedirectToAction("Index", "Satis"); // Satış sayfasına yönlendir
        }
    }
}
