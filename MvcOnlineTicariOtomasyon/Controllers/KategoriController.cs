using MvcOnlineTicariOtomasyon.Models.Sınıflar; // Model sınıflarını içe aktar
using System.Linq; // LINQ sorgulamaları için kütüphane
using System.Web.Mvc; // MVC yapısı için kütüphane

namespace MvcOnlineTicariOtomasyon.Controllers
{
    [Authorize] // Kullanıcı doğrulaması gerektirir
    public class KategoriController : Controller
    {
        // Veritabanı bağlantısını temsil eden context nesnesi
        Context c = new Context();

        // Kategorilerin listesini döner
        public ActionResult Index()
        {
            // Aktif kategorileri al
            var degerler = c.Kategoris.Where(x => x.durum == true).ToList();
            return View(degerler); // Görünümü döner
        }

        // Yeni kategori ekleme sayfası için GET isteği
        [HttpGet]
        public ActionResult KategoriEkle()
        {
            return View(); // Kategori ekleme formunu döner
        }

        // Yeni kategori ekleme işlemi için POST isteği
        [HttpPost]
        public ActionResult KategoriEkle(Kategori k)
        {
            // Model geçersizse
            if (!ModelState.IsValid)
            {
                return RedirectToAction("KategoriEkle"); // Formu tekrar göster
            }

            // Model geçerliyse, kategoriyi ekle
            k.durum = true; // Kategori durumu aktif
            c.Kategoris.Add(k); // Kategoriyi ekle
            c.SaveChanges(); // Değişiklikleri kaydet

            // Başarı mesajı ekle
            TempData["SuccessMessage"] = "Kategori başarıyla eklendi";

            // Index sayfasına yönlendir
            return RedirectToAction("Index");
        }

        // Kategori silme işlemi
        public ActionResult KategoriSil(int id)
        {
            // Kategoriyi bul
            var katgr = c.Kategoris.Find(id);
            katgr.durum = false; // Kategoriyi pasif yap
            c.SaveChanges(); // Değişiklikleri kaydet
            return RedirectToAction("Index"); // Index sayfasına yönlendir
        }

        // Kategori bilgilerini görüntüleme
        public ActionResult KategoriGetir(int id)
        {
            // Kategoriyi bul
            var ktgr = c.Kategoris.Find(id);
            return View(ktgr); // Kategori detaylarını döner
        }

        // Kategori güncelleme işlemi için POST isteği
        [HttpPost]
        public ActionResult KategoriGuncelle(Kategori k, int ktgrId)
        {
            // Model geçersizse
            if (!ModelState.IsValid)
            {
                return RedirectToAction("KategoriGetir", new { id = ktgrId }); // Kategori düzenleme formunu tekrar göster
            }

            // Başarı mesajı ekle
            TempData["SuccessMessage"] = "Kategori başarıyla güncellendi";

            // Kategoriyi bul
            var ktgr = c.Kategoris.Find(ktgrId);
            ktgr.ad = k.ad; // Kategori adını güncelle
            c.SaveChanges(); // Değişiklikleri kaydet
            return RedirectToAction("Index"); // Index sayfasına yönlendir
        }

        // Deneme sayfası
        public ActionResult Deneme()
        {
            // Yeni bir Class3 nesnesi oluştur
            Class3 cs = new Class3();
            // Kategori listesini al
            cs.Kategoriler = new SelectList(c.Kategoris, "kategoriID", "KategoriAd");
            // Ürün listesini al
            cs.Urunler = new SelectList(c.Uruns, "urunId", "urunAd");
            return View(cs); // Deneme sayfasını döner
        }
    }
}
